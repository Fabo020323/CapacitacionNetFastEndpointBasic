using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

using Suntravel.Data;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Commons;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
namespace Suntravel.Endpoint.BlogEndpoints
{
    [RequirePermission("DeleteBlogEndpoint", "blogs", PermissionType.Delete,
                    Description = "Eliminar blogs")]
    public class DeleteBlogEndpoint(SuntravelDbContext dbContext, PermissionChecker permissionChecker) :
        Endpoint<DeleteBlogRequest, Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Delete("/blog/{IdDeleteBlog}/delete");
            Description(x => x
                .WithName("DeleteBlog")
                .WithSummary("Deletes a blog by ID (soft delete)")
                .Produces<StringResponse>()
                .ProducesProblemDetails()
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(DeleteBlogRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "DeleteBlogEndpoint");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var blog = await dbContext.Blogs
                .SingleOrDefaultAsync(s => s.Id == request.IdDeleteBlog, ct);
            
            if (blog == null)
            {
                return TypedResults.NotFound($"Blog with ID {request.IdDeleteBlog} not found.");
            }

            dbContext.Blogs.Remove(blog);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse { Response = $"Blog with id {blog.Id} deleted successfully." });
        }
    }
    }

