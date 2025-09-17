using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.AtractionEndpoints
{
    [RequirePermission("ToggleAtractionPermission", "attractions", PermissionType.Other, 
                      Description = "Activar/desactivar atracciones")]
    public class ToggleAtractionEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<ToggleAtractionRequest, Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("atraction/toggle");
            Summary(s =>
            {
                s.Summary = "Toggle estado de atracción";
                s.Description = "Cambia el estado de una atracción (activa si está inactiva, desactiva si está activa)";
                s.Response<Ok<StringResponse>>(200, "El estado de la atracción fue cambiado exitosamente");
                s.Response<NotFound<string>>(404, "La atracción no fue encontrada");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>> 
            ExecuteAsync(ToggleAtractionRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ToggleAtractionPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Buscar la atracción por ID
            var atraction = await dbContext.Atractions
                .FirstOrDefaultAsync(a => a.Id == req.AtractionId, ct);
                
            if (atraction == null)
            {
                return TypedResults.NotFound("Atracción no encontrada");
            }

            // Toggle del estado
            atraction.IsActive = !atraction.IsActive;
            var newStatus = atraction.IsActive ? "activada" : "desactivada";

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"La atracción ha sido {newStatus} exitosamente"
            });
        }
    }
}
