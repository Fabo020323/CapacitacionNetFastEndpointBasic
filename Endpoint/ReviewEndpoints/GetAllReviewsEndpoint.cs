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
    [RequirePermission("GetAllReviewsPermission", "reviews", PermissionType.ViewAll,
                      Description = "Obtener todas las reseñas")]
    public class GetAllReviewsEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<GetAllReviewsRequest, Results<Ok<GetAllReviewsResponse>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Get("reviews");
            Description(x => x
                .WithName("GetAllReviews")
                .Produces<GetAllReviewsResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status401Unauthorized));
        }

        public override async Task<Results<Ok<GetAllReviewsResponse>, UnauthorizedHttpResult>>
            ExecuteAsync(GetAllReviewsRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "GetAllReviewsPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            // Aplicar valores por defecto y validar rangos
            var page = req.Page ?? 1;
            var pageSize = req.PageSize ?? 10;
            var onlyApproved = req.OnlyApproved ?? false;
            var onlyPublic = req.OnlyPublic ?? true;
            
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;
            
            if (req.MinRating.HasValue && (req.MinRating < 1 || req.MinRating > 5))
                req.MinRating = null;
            if (req.MaxRating.HasValue && (req.MaxRating < 1 || req.MaxRating > 5))
                req.MaxRating = null;

            var query = dbContext.Reviews
                .Include(r => r.Service)
                .Include(r => r.User)
                .AsQueryable();

            // Aplicar filtros
            if (onlyApproved)
            {
                query = query.Where(r => r.IsApproved);
            }

            if (onlyPublic)
            {
                query = query.Where(r => r.IsPublic);
            }

            if (req.ServiceId.HasValue)
            {
                query = query.Where(r => r.ServiceId == req.ServiceId.Value);
            }

            if (req.UserId.HasValue)
            {
                query = query.Where(r => r.UserId == req.UserId.Value);
            }

            if (req.MinRating.HasValue)
            {
                query = query.Where(r => r.Rating >= req.MinRating.Value);
            }

            if (req.MaxRating.HasValue)
            {
                query = query.Where(r => r.Rating <= req.MaxRating.Value);
            }

            // Obtener total de registros
            var totalCount = await query.CountAsync(ct);

            // Aplicar paginación
            var reviews = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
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

            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            return TypedResults.Ok(new GetAllReviewsResponse
            {
                Reviews = reviews,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            });
        }
    }
}
