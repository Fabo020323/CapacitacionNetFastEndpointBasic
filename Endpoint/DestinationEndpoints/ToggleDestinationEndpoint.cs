using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.DestinationEndpoints
{
    [RequirePermission("ToggleDestinationPermission", "destinations", PermissionType.Other, 
                      Description = "Activar/desactivar destinos")]
    public class ToggleDestinationEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<ToggleDestinationRequest, Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("destination/toggle");
            Summary(s =>
            {
                s.Summary = "Toggle estado de destino";
                s.Description = "Cambia el estado de un destino (activa si está inactivo, desactiva si está activo)";
                s.Response<Ok<StringResponse>>(200, "El estado del destino fue cambiado exitosamente");
                s.Response<NotFound<string>>(404, "El destino no fue encontrado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>> 
            ExecuteAsync(ToggleDestinationRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ToggleDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Buscar el destino por ID
            var destination = await dbContext.Destinations
                .FirstOrDefaultAsync(d => d.Id == req.DestinationId, ct);
                
            if (destination == null)
            {
                return TypedResults.NotFound("Destino no encontrado");
            }

            // Toggle del estado
            destination.IsActive = !destination.IsActive;
            var newStatus = destination.IsActive ? "activado" : "desactivado";

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"El destino ha sido {newStatus} exitosamente"
            });
        }
    }
}
