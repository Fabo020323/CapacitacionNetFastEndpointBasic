using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.BlogEndpoints
{
    [RequirePermission("ToggleBlogPermission", "blogs", PermissionType.Other, 
                      Description = "Activar/desactivar blogs")]
    public class ToggleBlogEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
     Endpoint<ToggleBlogRequest, Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("blog/toggle");
            Summary(s =>
            {
                s.Summary = "Toggle estado de blog";
                s.Description = "Cambia el estado de un blog (activa si está inactivo, desactiva si está activo)";
                s.Response<Ok<StringResponse>>(200, "El estado del blog fue cambiado exitosamente");
                s.Response<NotFound<string>>(404, "El blog no fue encontrado");
            });
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, UnauthorizedHttpResult>> 
            ExecuteAsync(ToggleBlogRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ToggleBlogPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Buscar el blog por ID
            var blog = await dbContext.Blogs
                .FirstOrDefaultAsync(b => b.Id == req.BlogId, ct);
                
            if (blog == null)
            {
                return TypedResults.NotFound("Blog no encontrado");
            }

            // Toggle del estado
            blog.IsActive = !blog.IsActive;
            var newStatus = blog.IsActive ? "activado" : "desactivado";

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = $"El blog ha sido {newStatus} exitosamente"
            });
        }
    }
}
