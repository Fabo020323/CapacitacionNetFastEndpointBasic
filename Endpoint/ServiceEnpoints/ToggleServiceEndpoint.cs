using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.ServiceEnpoints.ServiceRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.ServiceEnpoints
{
    [RequirePermission("ToggleServicePermission", "services", PermissionType.Other, 
                      Description = "Activar/desactivar servicios")]
    public class ToggleServiceEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<ToggleServiceRequest, Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("service/toggle");
            Summary(s =>
            {
                s.Summary = "Toggle estado de servicio";
                s.Description = "Cambia el estado de un servicio (activa si está inactivo, desactiva si está activo)";
                s.Response<Ok<StringResponse>>(200, "El estado del servicio fue cambiado exitosamente");
                s.Response<NotFound<string>>(404, "El servicio no fue encontrado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>> 
            ExecuteAsync(ToggleServiceRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ToggleServicePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Buscar el servicio por ID
            var service = await dbContext.Services
                .FirstOrDefaultAsync(s => s.Id == req.ServiceId, ct);
                
            if (service == null)
            {
                return TypedResults.NotFound("Servicio no encontrado");
            }

            // Toggle del estado
            service.IsActive = !service.IsActive;
            var newStatus = service.IsActive ? "activado" : "desactivado";

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"El servicio ha sido {newStatus} exitosamente"
            });
        }
    }
}
