
using System.Reflection.Metadata;
using Suntravel.Data;
using Suntravel.Services.MinioService;
using FastEndpoints;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Microsoft.AspNetCore.Http.HttpResults;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Data.Models;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
namespace Suntravel.Endpoint.BlogEndpoints
{
     [RequirePermission("AddBlogDestinationPermission", "blogs", PermissionType.Other, 
                  Description = "Crear destinos en blogs")]
    public class AddBlogDestinationEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker)
    : Endpoint<AddBlogDestinationRequest, Results<Ok<AddBlogDestinationResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/blog/destination/add");
            Description(x => x
                .WithTags("Blog")
                .WithSummary("Add a destination to a blog")
                .Produces<BlogResponse.AddBlogDestinationResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest));
        }

        public override async Task<Results<Ok<AddBlogDestinationResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(AddBlogDestinationRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "AddBlogDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var blog = await dbContext.Blogs
            .Include(b => b.BlogDestinations)
            .FirstOrDefaultAsync(b => b.Id == request.BlogId, ct);
            if (blog == null)
            {
                return TypedResults.NotFound($"Blog with ID {request.BlogId} not found.");
            }

            var destination = await dbContext.Destinations.FindAsync(request.DestinationId);
            if (destination == null)
            {
                return TypedResults.NotFound($"Destination with ID {request.DestinationId} not found.");
            }

            var existDestinationInBlog = blog.BlogDestinations?.Any(d => d.IdDestination == destination.Id);
            if (existDestinationInBlog == true)
            {
                ThrowError($"Destination with ID {request.DestinationId} already exists in the blog.");
            }

            string? url = string.IsNullOrEmpty(destination.PrincipalImage)
                ? destination.PrincipalImage
                : destination.PrincipalImage.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    ? destination.PrincipalImage
                    : await blobServices.PresignedGetUrl(destination.PrincipalImage, ct);

            var newBlogDestination = new BlogDestinations
            {
                IdBlog = blog.Id,
                IdDestination = destination.Id,

            };

            dbContext.BlogDestinations.Add(newBlogDestination);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new AddBlogDestinationResponse
            {
                BlogId = blog.Id,
                DestinationId = destination.Id,
                Destination = new AddBlogDestinationResponseDestination
                {
                    PrincipalImage = url,
                    PrincipalName = destination.PrincipalName,
                }
            });
        }
    }
}