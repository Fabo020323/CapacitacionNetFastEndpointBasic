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
    [RequirePermission("GetReviewByIdPermission", "reviews", PermissionType.ViewDetails,
                      Description = "Obtener reseña por ID")]
    public class GetReviewByIdEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetReviewByIdRequest, Results<Ok<GetReviewByIdResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("reviews/{id}");
            Summary(s =>
            {
                s.Summary = "Obtener reseña por ID";
                s.Description = "Obtiene los detalles de una reseña específica por su ID";
                s.Response<Ok<GetReviewByIdResponse>>(200, "Reseña encontrada");
                s.Response<NotFound<string>>(404, "Reseña no encontrada");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<GetReviewByIdResponse>, NotFound<string>, UnauthorizedHttpResult>>
            ExecuteAsync(GetReviewByIdRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "GetReviewByIdPermission");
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

            // Verificar que la reseña sea pública o que el usuario sea el propietario
            if (!review.IsPublic && review.UserId != userId.Value)
            {
                return TypedResults.NotFound("Reseña no encontrada");
            }

            return TypedResults.Ok(new GetReviewByIdResponse
            {
                Id = review.Id,
                ServiceId = review.ServiceId,
                UserId = review.UserId,
                ServiceName = review.Service.PrincipalName,
                UserName = review.User.FullName,
                Rating = review.Rating,
                Comment = review.Comment,
                QualityRating = review.QualityRating,
                ValueForMoneyRating = review.ValueForMoneyRating,
                ServiceRating = review.ServiceRating,
                LocationRating = review.LocationRating,
                AverageRating = review.AverageRating,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt,
                IsPublic = review.IsPublic,
                IsApproved = review.IsApproved,
                Title = review.Title,
                IsVerifiedPurchase = review.IsVerifiedPurchase
            });
        }
    }
}
