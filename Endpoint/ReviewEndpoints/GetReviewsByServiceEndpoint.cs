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
    [RequirePermission("GetReviewsByServicePermission", "reviews", PermissionType.ViewAll,
                      Description = "Obtener reseñas por servicio")]
    public class GetReviewsByServiceEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetReviewsByServiceRequest, Results<Ok<GetAllReviewsResponse>, NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("services/{serviceId}/reviews");
            Summary(s =>
            {
                s.Summary = "Obtener reseñas por servicio";
                s.Description = "Obtiene todas las reseñas de un servicio específico con paginación";
                s.Response<Ok<GetAllReviewsResponse>>(200, "Reseñas del servicio obtenidas exitosamente");
                s.Response<NotFound<string>>(404, "Servicio no encontrado");
                s.Response<UnauthorizedHttpResult>(401, "No autorizado");
            });
        }

        public override async Task<Results<Ok<GetAllReviewsResponse>, NotFound<string>, UnauthorizedHttpResult>>
            ExecuteAsync(GetReviewsByServiceRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "GetReviewsByServicePermission");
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

            var query = dbContext.Reviews
                .Include(r => r.Service)
                .Include(r => r.User)
                .Where(r => r.ServiceId == req.ServiceId);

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
