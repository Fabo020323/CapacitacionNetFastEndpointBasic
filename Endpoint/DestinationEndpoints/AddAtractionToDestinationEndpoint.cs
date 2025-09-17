using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.DestinationEndpoints
{
    [RequirePermission("AddAtractionToDestinationPermission", "destinations", PermissionType.Other, 
                      Description = "Agregar atracción a destino")]
    public class AddAtractionToDestinationEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<AddAtractionToDestinationRequest, Results<Ok<AddAtractionToDestinationResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("destination/{destinationId}/atractions/add");
            Summary(s =>
            {
                s.Summary = "Agregar atracción a destino";
                s.Description = "Asocia una atracción existente a un destino específico";
                s.Response<Ok<AddAtractionToDestinationResponse>>(200, "La atracción fue agregada al destino exitosamente");
                s.Response<NotFound<string>>(404, "El destino o la atracción no fueron encontrados");
                s.Response<BadRequest<string>>(400, "La atracción ya está asociada al destino o datos inválidos");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<AddAtractionToDestinationResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(AddAtractionToDestinationRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "AddAtractionToDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Verificar que el destino existe
            var destination = await dbContext.Destinations
                .Include(d => d.DestinationAtractions)
                .FirstOrDefaultAsync(d => d.Id == req.DestinationId, ct);

            if (destination == null)
            {
                return TypedResults.NotFound("Destino no encontrado");
            }

            // Verificar que la atracción existe
            var atraction = await dbContext.Atractions
                .FirstOrDefaultAsync(a => a.Id == req.AtractionId, ct);

            if (atraction == null)
            {
                return TypedResults.NotFound("Atracción no encontrada");
            }

            // Verificar que la atracción no esté ya asociada al destino
            var existingRelation = await dbContext.DestinationAtractions
                .FirstOrDefaultAsync(da => da.IdDestination == req.DestinationId && da.IdAtraction == req.AtractionId, ct);

            if (existingRelation != null)
            {
                return TypedResults.BadRequest("La atracción ya está asociada a este destino");
            }

            // Crear la nueva relación
            var destinationAtraction = new Suntravel.Data.Models.DestinationAtraction
            {
                IdDestination = req.DestinationId,
                IdAtraction = req.AtractionId
            };

            dbContext.DestinationAtractions.Add(destinationAtraction);
            await dbContext.SaveChangesAsync(ct);

            // Obtener los nombres para la respuesta
            var destinationName = destination.PrincipalName;
            var atractionName = atraction.PrincipalName;

            return TypedResults.Ok(new AddAtractionToDestinationResponse
            {
                Success = true,
                Message = $"La atracción '{atractionName}' fue agregada exitosamente al destino '{destinationName}'",
                DestinationId = req.DestinationId,
                AtractionId = req.AtractionId,
                DestinationName = destinationName,
                AtractionName = atractionName
            });
        }
    }
}
