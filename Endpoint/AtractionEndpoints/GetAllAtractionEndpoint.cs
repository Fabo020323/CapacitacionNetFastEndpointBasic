using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

using Suntravel.Data;
using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;
using Suntravel.Endpoint.AtractionEndpoints.AtractionResponse;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Extensions;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.AtractionEndpoints
{
    [RequirePermission("ViewAttractionPermission", "attractions", PermissionType.ViewAll, 
                  Description = "Ver todas las atracciones")]
    public class GetAllAtractionEndpoint (SuntravelDbContext dbContext, PermissionChecker permissionChecker):
        Endpoint<GetAllAtractionRequest,Results<Ok<PaginatedResponse<GetAllAtractionResponse>>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/atraction/all_atractions"); // O usa Get() si prefieres GET /blog (ver nota abajo)
            Description(x => x
                .WithName("GetAllAtractions")
                .Produces<PaginatedResponse<GetAllAtractionResponse>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<PaginatedResponse<GetAllAtractionResponse>>, ProblemDetails, UnauthorizedHttpResult>> ExecuteAsync(
            GetAllAtractionRequest request,
            CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewAttractionPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Consulta base con Include y sin tracking
            var atractionsQuery = dbContext.Atractions
                .Include(a => a.AtractionTranslates)
                    .ThenInclude(at => at.Language)
                .AsNoTracking();

            // Filtro: búsqueda por Name o HTMlContent
            if (!string.IsNullOrEmpty(request.Search))
            {
                var search = request.Search.ToLower();
                atractionsQuery = atractionsQuery
                    .Where(b => b.AtractionTranslates != null && 
                                b.AtractionTranslates
                                    .Any(bt => bt.Name.ToLower() == search));
            }

            // Filtro: por idioma (si existe traducción en ese idioma)
            if (!string.IsNullOrEmpty(request.Language))
            {
                var language = request.Language.ToLower();
                atractionsQuery = atractionsQuery.Where(a => a.AtractionTranslates.Any(at => at.Language.Code.ToLower() == language));
            }

            // Ejecutar y convertir a lista
            var atractionsList = (await atractionsQuery.ToListAsync(ct)).AsEnumerable();

            // Aplicar ordenamiento y paginación
            var totalCount = atractionsList.Count();
            var page = request.Page ?? 1;
            var pageSize = request.PageSize ?? 10;

            atractionsList = atractionsList
                .OrderByProperty(request.SortBy!, request.IsDescending ?? false)
                .PaginatePage(page, pageSize);

            // Mapeo a respuesta
            var responseData = atractionsList.Select(a=> new GetAllAtractionResponse
            {
                PrincipalName = a.PrincipalName,
                Id = a.Id,
                IsActive = a.IsActive,
                Image = a.Image,
                Images = a.Images,
                AtractionTranslates = a.AtractionTranslates?.Select(at => new AtractionTranslateResponse
                {
                    Id = at.Id,
                    IdAtraction = at.IdAtraction,
                    LanguageCode = at.Language.Code,
                    Name = at.Name,
                    Description = at.Description,
                    IncludedAtractions = at.IncludedAtractions
                }).ToList() ?? new List<AtractionTranslateResponse>()

            });

            return TypedResults.Ok(new PaginatedResponse<GetAllAtractionResponse>
            {
                Data = responseData,
                Page = page,
                PageSize = pageSize,       
                TotalCount = totalCount
            });
        }
    }
}
