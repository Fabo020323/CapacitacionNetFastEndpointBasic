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
     [RequirePermission("AddImageToBlogPermission", "blogs", PermissionType.Other, 
                  Description = "Crear imágenes en blogs")]
    public class AddImageToBlogEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
    Endpoint<AddImageToBlogRequest, Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/blog/add-image");
            Options(x => x.WithTags("Blog"));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<StringResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
         ExecuteAsync(AddImageToBlogRequest request, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "AddImageToBlogPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            string objectPath = "";

            var blog = await dbContext.Blogs
                .FirstOrDefaultAsync(b => b.Id == request.IdBlog, ct);

            if (blog == null)
            {
                return TypedResults.NotFound($"Blog with ID {request.IdBlog} not found.");
            }

            if (request.Image is null)
            {
                return TypedResults.NotFound("Image is required.");
            }
            else
            {
                try
                {
                    objectPath = await blobServices.UploadBlob(request.Image, null, ct);
                }
                catch (Exception ex)
                {
                    ThrowError($"Error uploading image: {ex.Message}", statusCode: 500);
                }

            }
            blog.Images?.Add(objectPath);
            dbContext.Blogs.Update(blog);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new StringResponse
            {
                Response = "Image added successfully."
            });
        }
    }
}