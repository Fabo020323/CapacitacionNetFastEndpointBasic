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
    [RequirePermission("RemoveAtractionFromDestinationPermission", "destinations", PermissionType.Other, 
                      Description = "Eliminar atracción de destino")]
    public class RemoveAtractionFromDestinationEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<RemoveAtractionFromDestinationRequest, Results<Ok<RemoveAtractionFromDestinationResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("destination/{destinationId}/atractions/{atractionId}");
            Summary(s =>
            {
                s.Summary = "Eliminar atracción de destino";
                s.Description = "Elimina la asociación entre una atracción y un destino específico";
                s.Response<Ok<RemoveAtractionFromDestinationResponse>>(200, "La atracción fue eliminada del destino exitosamente");
                s.Response<NotFound<string>>(404, "El destino, la atracción o la relación no fueron encontrados");
                s.Response<BadRequest<string>>(400, "Datos inválidos o error en la operación");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<RemoveAtractionFromDestinationResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(RemoveAtractionFromDestinationRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "RemoveAtractionFromDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Verificar que el destino existe
            var destination = await dbContext.Destinations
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

            // Buscar la relación en la tabla intermedia
            var destinationAtraction = await dbContext.DestinationAtractions
                .FirstOrDefaultAsync(da => da.IdDestination == req.DestinationId && da.IdAtraction == req.AtractionId, ct);

            if (destinationAtraction == null)
            {
                return TypedResults.NotFound("La atracción no está asociada a este destino");
            }

            // Eliminar la relación
            dbContext.DestinationAtractions.Remove(destinationAtraction);
            await dbContext.SaveChangesAsync(ct);

            // Obtener los nombres para la respuesta
            var destinationName = destination.PrincipalName;
            var atractionName = atraction.PrincipalName;

            return TypedResults.Ok(new RemoveAtractionFromDestinationResponse
            {
                Success = true,
                Message = $"La atracción '{atractionName}' fue eliminada exitosamente del destino '{destinationName}'",
                DestinationId = req.DestinationId,
                AtractionId = req.AtractionId,
                DestinationName = destinationName,
                AtractionName = atractionName
            });
        }
    }
}
