using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.BlogEndpoints
{
     [RequirePermission("CreateBlogEndpoint", "blogs", PermissionType.Create,
                  Description = "Crear blogs")]
    public class CreateBlogEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
        Endpoint<CreateBlogRequest, Results<Ok<CreateBlogResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/blog/create");
            Description(x => x
                .WithName("CreateBlog")
                .Produces<CreateBlogResponse>(StatusCodes.Status200OK)
                .Produces<string>(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<CreateBlogResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(CreateBlogRequest request, CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateBlogEndpoint");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var images = new List<string>();

            var presignedImageUrl = "";

            if (string.IsNullOrEmpty(request.LanguageCode) || request.LanguageCode.Length != 2)
            {
                TypedResults.Problem("Language code must be a 2-letter code (e.g., 'es', 'en').", statusCode: 400);
            }
            
            var language = await dbContext.Languages
                .FirstOrDefaultAsync(l => l.Code == request.LanguageCode, ct);
            if (language == null)
            {
                 TypedResults.NotFound($"Language with code '{request.LanguageCode}' not found.");
            }
            
            //search blog
            var blog = await dbContext.Blogs
                .Include(a => a.BlogTranslates)
                    .ThenInclude(bt => bt.Language)
                .FirstOrDefaultAsync(a => a.PrincipalName.Equals(request.PrincipalName), cancellationToken: ct);
            
            //validate dont exist this translate atraction
            if (blog is not null)
            {
                if (!blog.BlogTranslates.IsNullOrEmpty())
                {
                    var blogTranslate = blog?.BlogTranslates?
                        .Where(bt => bt.Language != null)
                        .FirstOrDefault(bt => bt.Language.Code.Equals(request.LanguageCode) && bt.Name.Equals(request.Name));
                    if (blogTranslate is not null)
                        return TypedResults.Conflict($"A service with name '{request.Name}' already exists in language '{request.LanguageCode}'.");
                }

                var blogExistTranslate = new BlogTranslate
                {
                    Name = request.Name,
                    HTMlContent = request.HTMlContent,
                    LanguageId = language!.Id,
                    IdBlog = blog!.Id
                };
                
                blog.BlogTranslates?.Add(blogExistTranslate);
            }
            else
            {
                string objectPath = "";
                try
                {
                    objectPath = await blobServices.UploadBlob(request.PrincipalImage, null, ct);
                }
                catch (Exception ex)
                {
                    TypedResults.Problem($"Error al subir la imagen: {ex.Message}", statusCode: 500);
                }


                if (request.Images?.Any() == true)
                {
                    var uploadTasks = request.Images.Select(image =>
                        blobServices.UploadBlob(image, null, ct)
                            .ContinueWith(t => t.Result ?? string.Empty, ct));

                    var uploadedPaths = (await Task.WhenAll(uploadTasks))
                        .Where(url => !string.IsNullOrEmpty(url))
                        .ToList();
                    
                    // Convert uploaded paths to presigned URLs
                    var presignedImageTasks = uploadedPaths.Select(async path =>
                        await blobServices.PresignedGetUrl(path, ct));
                    
                    images = (await Task.WhenAll(presignedImageTasks))
                        .Where(url => !string.IsNullOrEmpty(url))
                        .ToList();
                }
                presignedImageUrl = await blobServices.PresignedGetUrl(objectPath, ct);

                var blogTranslate = new BlogTranslate
                {
                    Name = request.Name,
                    HTMlContent = request.HTMlContent,
                    LanguageId = language!.Id
                };
                
                blog = new Blog
                {
                    PrincipalName = request.PrincipalName,
                    PrincipalImage = presignedImageUrl,
                    Images = images,
                    BlogTranslates = new List<BlogTranslate> { blogTranslate },
                    IsActive = true,
                    blogType = request.BlogType,
                    Top = request.Top
                };
                
                dbContext.Blogs.Add(blog);
            }
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new CreateBlogResponse
            {
                IdBlog = blog.Id,
                PrincipalName = blog.PrincipalName,
                PrincipalImage = blog.PrincipalImage,
                IdTranslate = blog.BlogTranslates?
                        .Where(bt => bt.Language != null)
                            .FirstOrDefault(bt => bt.Language.Code.Equals(request.LanguageCode) && bt.Name.Equals(request.Name))?.Id ?? 0,
                Name = request.Name,
                HTMlContent = request.HTMlContent,
                LanguageCode = request.LanguageCode,
                Images = images,
                BlogType = blog.blogType,
                Top = blog.Top
            });


        }
    }
}
