using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Endpoint.BlogEndpoints.BlogRequest;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Models.Users;
using Suntravel.Data.Attributes;
namespace Suntravel.Endpoint.BlogEndpoints
{
     [RequirePermission("UpdateBlogPermission", "blogs", PermissionType.Edit, 
                  Description = "Actualizar un blog")]
    public class UpdateBlogEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
        Endpoint<UpdateBlogRequest, Results<Ok<UpdateBlogResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/blog/{IdBlogUpdate}/update");
            Description(x => x
                .WithName("UpdateBlog")
                .Produces<UpdateBlogResponse>()
                .ProducesProblem(404)
                .ProducesProblem(500));
            AllowFileUploads();

        }

        public override async Task<Results<Ok<UpdateBlogResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(UpdateBlogRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateBlogPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var blog = await dbContext.Blogs
                .Include(b => b.BlogTranslates)
                    .ThenInclude(bt => bt.Language)
                .Include(b => b.BlogDestinations)
                    .ThenInclude(bd => bd.Destination)
                .Include(b => b.BlogServices)
                    .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == req.IdBlogUpdate, ct);
            

            if (blog == null)
            {
                return TypedResults.NotFound($"Blog with ID {req.IdBlogUpdate} not found.");
            }

            var languageCodeSearch = req.LanguageCodeUpdateSearch ?? "es";

            var blogTranslate = blog.BlogTranslates?
                .FirstOrDefault(bt => 
                    bt.Language.Code.Equals(languageCodeSearch, StringComparison.OrdinalIgnoreCase));

            if (blogTranslate == null)
            {
                return TypedResults.NotFound($"Translation for language '{languageCodeSearch}' not found for this blog.");
            }

            if (!string.IsNullOrEmpty(req.LanguageCodeUpdateUpdate))
            {
                req.LanguageCodeUpdateUpdate = req.LanguageCodeUpdateUpdate.Trim();

                if (blog.BlogTranslates!.Any(bt => bt.Language.Code.Equals(req.LanguageCodeUpdateUpdate,
                    StringComparison.OrdinalIgnoreCase) && bt.Id != blogTranslate.Id))
                {
                    ThrowError($"A translation for language '{req.LanguageCodeUpdateUpdate}' already exists.");
                }
                
                var language = await dbContext.Languages.FirstOrDefaultAsync(l => l.Code == req.LanguageCodeUpdateUpdate, ct);
                
                if (language == null)
                {
                    TypedResults.Problem($"Language with code '{req.LanguageCodeUpdateUpdate}' not found.", statusCode: 400);
                }
                // Si necesitas cambiar LanguageCode, crear un nuevo registro
                var newBlogTranslate = new Data.Models.BlogTranslate
                {
                    Id = blogTranslate.Id,
                    LanguageId = language!.Id,
                    Name = !string.IsNullOrEmpty(req.Name) ? req.Name.Trim() : blogTranslate.Name,
                    HTMlContent = !string.IsNullOrEmpty(req.HTMlContent) ? req.HTMlContent : blogTranslate.HTMlContent,
                    IdBlog = blogTranslate.IdBlog,
                };

                // Eliminar el registro anterior y agregar el nuevo
                dbContext.BlogTranslates.Remove(blogTranslate);
                dbContext.BlogTranslates.Add(newBlogTranslate);
                blogTranslate = newBlogTranslate; // Actualizar referencia
            }
            else
            {
                // Si no cambias LanguageCode, actualizar normalmente
                if (!string.IsNullOrEmpty(req.Name))
                {
                    blogTranslate.Name = req.Name.Trim();
                }

                if (!string.IsNullOrEmpty(req.HTMlContent))
                {
                    blogTranslate.HTMlContent = req.HTMlContent;
                }
            }

            // 5. Manejar nueva imagen principal
            if (req.PrincipalImage is not null)
            {
                // Eliminar imagen anterior del blob storage
                if (!string.IsNullOrEmpty(blog.PrincipalImage))
                {
                    await blobServices.DeleteBlob(blog.PrincipalImage, ct);
                }

                string objectPath = string.Empty;
                try
                {
                    objectPath = await blobServices.UploadBlob(req.PrincipalImage, null, ct);
                }
                catch (Exception ex)
                {
                    ThrowError($"Error uploading new image: {ex.Message}");


                }

                blog.PrincipalImage = objectPath;
            }

            if (req.IsActive.HasValue)
            {
                blog.IsActive = req.IsActive.Value;
            }

            if (req.BlogType.HasValue)
            {
                blog.blogType = req.BlogType.Value;
            }

            if (req.Top.HasValue)
            {
                blog.Top = req.Top.Value;
            }

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                ThrowError($"Database error while saving changes: {ex.Message}");
            }

            var response = new UpdateBlogResponse
            {
                Id = blog.Id,
                PrincipalName = blog.PrincipalName,
                PrincipalImage = blog.PrincipalImage,
                IsActive = blog.IsActive,
                BlogType = blog.blogType,
                Top = blog.Top,
                BlogTranslateResponses = blog.BlogTranslates?
                    .Select(bt => new BlogTranslateUpdateResponse
                    {
                        BlogTranslateId = bt.Id,
                        LanguageCode = bt.Language.Code,
                        Name = bt.Name,
                        HTMlContent = bt.HTMlContent
                    })
                    .ToList() ?? new List<BlogTranslateUpdateResponse>(),
                DestinationIds = blog.BlogDestinations?
                    .Where(bd => bd.Destination != null)
                    .Select(bd => bd.IdDestination)
                    .ToList() ?? new List<int>(),
                ServiceIds = blog.BlogServices?
                    .Where(bs => bs.Service != null)
                    .Select(bs => bs.IdService)
                    .ToList() ?? new List<int>()
            };

            return TypedResults.Ok(response);
        }
    }
}
