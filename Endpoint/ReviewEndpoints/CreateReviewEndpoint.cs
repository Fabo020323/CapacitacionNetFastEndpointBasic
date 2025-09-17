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
    [RequirePermission("CreateReviewPermission", "reviews", PermissionType.Create,
                      Description = "Crear reseña de servicio")]
    public class CreateReviewEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<CreateReviewRequest, Results<Ok<CreateReviewResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("reviews");
            Summary(s =>
            {
                s.Summary = "Crear reseña de servicio";
                s.Description = "Permite a un usuario Cliente crear una reseña sobre un servicio específico";
                s.Response<Ok<CreateReviewResponse>>(200, "Reseña creada exitosamente");
                s.Response<NotFound<string>>(404, "Servicio no encontrado");
                s.Response<BadRequest<string>>(400, "Datos inválidos o usuario ya tiene reseña para este servicio");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<CreateReviewResponse>, NotFound<string>, BadRequest<string>, UnauthorizedHttpResult>>
            ExecuteAsync(CreateReviewRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateReviewPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Verificar que el servicio existe
            var service = await dbContext.Services
                .FirstOrDefaultAsync(s => s.Id == req.ServiceId, ct);

            if (service == null)
            {
                return TypedResults.NotFound("Servicio no encontrado");
            }

            // Verificar que el usuario no tenga ya una reseña para este servicio
            var existingReview = await dbContext.Reviews
                .FirstOrDefaultAsync(r => r.ServiceId == req.ServiceId && r.UserId == userId.Value, ct);

            if (existingReview != null)
            {
                return TypedResults.BadRequest("Ya tienes una reseña para este servicio. Puedes actualizarla en lugar de crear una nueva.");
            }

            // Crear la nueva reseña
            var review = new Data.Models.Review
            {
                ServiceId = req.ServiceId,
                UserId = userId.Value,
                Rating = req.Rating,
                Comment = req.Comment,
                QualityRating = req.QualityRating,
                ValueForMoneyRating = req.ValueForMoneyRating,
                ServiceRating = req.ServiceRating,
                LocationRating = req.LocationRating,
                IsPublic = req.IsPublic,
                Title = req.Title,
                IsVerifiedPurchase = req.IsVerifiedPurchase,
                CreatedAt = DateTime.UtcNow,
                IsApproved = false // Las reseñas requieren aprobación por defecto
            };

            dbContext.Reviews.Add(review);
            await dbContext.SaveChangesAsync(ct);

            // Obtener información del usuario para la respuesta
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId.Value, ct);

            return TypedResults.Ok(new CreateReviewResponse
            {
                Success = true,
                Message = "Reseña creada exitosamente. Está pendiente de aprobación.",
                ReviewId = review.Id,
                ServiceId = review.ServiceId,
                UserId = review.UserId,
                ServiceName = service.PrincipalName,
                UserName = user?.FullName ?? "Usuario",
                Rating = review.Rating,
                AverageRating = review.AverageRating,
                CreatedAt = review.CreatedAt
            });
        }
    }
}
