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
    [RequirePermission("UpdateReviewPermission", "reviews", PermissionType.Edit,
                      Description = "Actualizar reseña")]
    public class UpdateReviewEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<UpdateReviewRequest, Results<Ok<UpdateReviewResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("reviews");
            Summary(s =>
            {
                s.Summary = "Actualizar reseña";
                s.Description = "Permite a un usuario actualizar su propia reseña";
                s.Response<Ok<UpdateReviewResponse>>(200, "Reseña actualizada exitosamente");
                s.Response<NotFound<string>>(404, "Reseña no encontrada");
                s.Response<BadRequest<string>>(400, "No tienes permisos para actualizar esta reseña");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<UpdateReviewResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(UpdateReviewRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateReviewPermission");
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
                return TypedResults.BadRequest("No tienes permisos para actualizar esta reseña");
            }

            // Actualizar los campos
            review.Rating = req.Rating;
            review.Comment = req.Comment;
            review.QualityRating = req.QualityRating;
            review.ValueForMoneyRating = req.ValueForMoneyRating;
            review.ServiceRating = req.ServiceRating;
            review.LocationRating = req.LocationRating;
            review.IsPublic = req.IsPublic;
            review.Title = req.Title;
            review.UpdatedAt = DateTime.UtcNow;

            // Marcar como no aprobada nuevamente si se actualiza
            review.IsApproved = false;

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new UpdateReviewResponse
            {
                Success = true,
                Message = "Reseña actualizada exitosamente. Está pendiente de aprobación nuevamente.",
                ReviewId = review.Id,
                ServiceId = review.ServiceId,
                UserId = review.UserId,
                ServiceName = review.Service.PrincipalName,
                UserName = review.User.FullName,
                Rating = review.Rating,
                AverageRating = review.AverageRating,
                UpdatedAt = review.UpdatedAt.Value
            });
        }
    }
}
