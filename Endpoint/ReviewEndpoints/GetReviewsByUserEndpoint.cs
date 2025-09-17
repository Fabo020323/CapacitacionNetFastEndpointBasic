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
    [RequirePermission("GetReviewsByUserPermission", "reviews", PermissionType.ViewAll,
                      Description = "Obtener reseñas por usuario")]
    public class GetReviewsByUserEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetReviewsByUserRequest, Results<Ok<GetAllReviewsResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("users/{userId}/reviews");
            Summary(s =>
            {
                s.Summary = "Obtener reseñas por usuario";
                s.Description = "Obtiene todas las reseñas de un usuario específico con paginación";
                s.Response<Ok<GetAllReviewsResponse>>(200, "Reseñas del usuario obtenidas exitosamente");
                s.Response<NotFound<string>>(404, "Usuario no encontrado");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<GetAllReviewsResponse>, NotFound<string>, UnauthorizedHttpResult>>
            ExecuteAsync(GetReviewsByUserRequest req, CancellationToken ct)
        {
            var currentUserId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (currentUserId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(currentUserId.Value, "GetReviewsByUserPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Verificar que el usuario existe
            var user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == req.UserId, ct);

            if (user == null)
            {
                return TypedResults.NotFound("Usuario no encontrado");
            }

            var query = dbContext.Reviews
                .Include(r => r.Service)
                .Include(r => r.User)
                .Where(r => r.UserId == req.UserId);

            // Aplicar filtros
            if (req.OnlyApproved)
            {
                query = query.Where(r => r.IsApproved);
            }

            if (req.OnlyPublic)
            {
                query = query.Where(r => r.IsPublic);
            }

            // Obtener total de registros
            var totalCount = await query.CountAsync(ct);

            // Aplicar paginación
            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((req.Page - 1) * req.PageSize)
                .Take(req.PageSize)
                .Select(r => new ReviewSummary
                {
                    Id = r.Id,
                    ServiceId = r.ServiceId,
                    UserId = r.UserId,
                    ServiceName = r.Service.PrincipalName,
                    UserName = r.User.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    QualityRating = r.QualityRating,
                    ValueForMoneyRating = r.ValueForMoneyRating,
                    ServiceRating = r.ServiceRating,
                    LocationRating = r.LocationRating,
                    AverageRating = r.AverageRating,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt,
                    IsPublic = r.IsPublic,
                    IsApproved = r.IsApproved,
                    Title = r.Title,
                    IsVerifiedPurchase = r.IsVerifiedPurchase
                })
                .ToListAsync(ct);

            var totalPages = (int)Math.Ceiling((double)totalCount / req.PageSize);

            return TypedResults.Ok(new GetAllReviewsResponse
            {
                Reviews = reviews,
                TotalCount = totalCount,
                Page = req.Page,
                PageSize = req.PageSize,
                TotalPages = totalPages
            });
        }
    }
}
