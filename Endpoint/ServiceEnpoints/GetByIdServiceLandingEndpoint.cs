using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.ServiceEnpoints.ServiceRequest;
using Suntravel.Endpoint.ServiceEnpoints.ServiceResponse;
using Suntravel.Services.MinioService;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
using Suntravel.Utils.Authorization;

namespace Suntravel.Endpoint.ServiceEnpoints
{
    
    public class GetByIdServiceLandingEndpoint(SuntravelDbContext dbContext, IBlobServices blobService,PermissionChecker permissionChecker) :
        Endpoint<GetByIdServiceRequest, Results<Ok<GetByIdServiceResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("/service/{idServices}/get_by_id_landing");
            AllowAnonymous();
            Description(x => x
                .WithName("GetByIdServiceLanding")
                .Produces<GetByIdServiceResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError));
            
        }
        public override async Task<Results<Ok<GetByIdServiceResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(GetByIdServiceRequest request, CancellationToken ct)
        {
            
            var service = await dbContext.Services
                .Include(s => s.ServiceTranslates)
                    .ThenInclude(st => st.Language)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.IdServices && s.IsActive, ct);

            if (service == null)
                return TypedResults.NotFound($"Service with ID {request.IdServices} not found.");


            IEnumerable<ServiceTranslate> translationsToMap;

            if (!string.IsNullOrEmpty(request.LanguageCode))
            {
                translationsToMap = service.ServiceTranslates?
                    .Where(st => st.Language != null && st.Language.Code.Equals(request.LanguageCode, StringComparison.OrdinalIgnoreCase))
                    ?? Enumerable.Empty<ServiceTranslate>();
            }
            else
            {
                translationsToMap = service.ServiceTranslates ?? Enumerable.Empty<ServiceTranslate>();
            }

            if (!translationsToMap.Any())
            {
                return TypedResults.NotFound($"No translations found for language '{request.LanguageCode}' in service {request.IdServices}.");
            }

            // Images are already stored as presigned URLs in the database like CreateServiceEndpoint
            var images = service.Images;
            var principalImage = service.PrincipalImage;

            return TypedResults.Ok(new GetByIdServiceResponse
            {
                IdService = service.Id,
                PrincipalName = service.PrincipalName,
                PrincipalImage = principalImage,
                Images = images?.ToList(),
                IsActive = service.IsActive,
                IncludedServices = service.IncludedServices,
                ServiceTranslates = translationsToMap.Select(st => new GetByIdServiceTranslateResponse
                {
                    Id = st.Id,
                    LanguageCode = st.Language?.Code ?? "unknown",
                    Name = st.Name,
                    Description = st.Description,
                    IncludedServices = st.IncludedServices
                }).ToList()
            });
        }
    }
}