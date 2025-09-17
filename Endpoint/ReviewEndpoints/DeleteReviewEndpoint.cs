using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.ReviewEndpoints.ReviewRequest;
using Suntravel.Endpoint.ReviewEndpoints.ReviewResponse;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.ReviewEndpoints
{
    [RequirePermission("DeleteReviewPermission", "reviews", PermissionType.Delete,
                      Description = "Eliminar reseña")]
    public class DeleteReviewEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<DeleteReviewRequest, Results<Ok<DeleteReviewResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("reviews/{id}");
            Summary(s =>
            {
                s.Summary = "Eliminar reseña";
                s.Description = "Permite a un usuario eliminar su propia reseña";
                s.Response<Ok<DeleteReviewResponse>>(200, "Reseña eliminada exitosamente");
                s.Response<NotFound<string>>(404, "Reseña no encontrada");
                s.Response<BadRequest<string>>(400, "No tienes permisos para eliminar esta reseña");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<DeleteReviewResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteReviewRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteReviewPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var review = await dbContext.Reviews
                .Include(r => r.Service)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == req.Id, ct);

            if (review == null)
            {
                return TypedResults.NotFound("Reseña no encontrada");
            }

            // Verificar que el usuario sea el propietario de la reseña
            if (review.UserId != userId.Value)
            {
                return TypedResults.BadRequest("No tienes permisos para eliminar esta reseña");
            }

            var serviceName = review.Service.PrincipalName;
            var userName = review.User.FullName;
            var serviceId = review.ServiceId;

            dbContext.Reviews.Remove(review);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new DeleteReviewResponse
            {
                Success = true,
                Message = "Reseña eliminada exitosamente",
                ReviewId = req.Id,
                ServiceId = serviceId,
                UserId = userId.Value,
                ServiceName = serviceName,
                UserName = userName
            });
        }
    }
}
