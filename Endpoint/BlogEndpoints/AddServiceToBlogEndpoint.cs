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
     [RequirePermission("AddServiceToBlogPermission", "blogs", PermissionType.Other, 
                  Description = "Crear servicios en blogs")]
    public class AddServiceToBlogEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
    Endpoint<AddServiceToBlogRequest, Results<Ok<AddServiceToBlogResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/blog/{IdBlog}/add_service");
            Description(x => x
                .WithName("AddServiceToBlog")
                .WithSummary("Adds a service to a blog")
                .Produces<AddServiceToBlogResponse>()
                .ProducesProblem(404)
                .Produces<string>(StatusCodes.Status404NotFound));
        }

        public override async Task<Results<Ok<AddServiceToBlogResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
         ExecuteAsync(AddServiceToBlogRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "AddServiceToBlogPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            var blog = await dbContext.Blogs
                .Include(b => b.BlogServices)
                .FirstOrDefaultAsync(b => b.Id == req.IdBlog, ct);
            if (blog == null)
            {
                return TypedResults.NotFound($"Blog with ID {req.IdBlog} not found.");
            }

            var service = await dbContext.Services.FindAsync(req.IdService);
            if (service == null)
            {
                return TypedResults.NotFound($"Service with ID {req.IdService} not found.");
            }

            // Verificar si la relación ya existe
            var serviceExistInBlog = blog.BlogServices?.Any(s => s.IdService == service.Id) ?? false;
            if (serviceExistInBlog)
            {
                ThrowError($"Service with ID {req.IdService} already exists in blog with ID {req.IdBlog}.");
            }
            string? url = string.IsNullOrEmpty(service.PrincipalImage)
                ? service.PrincipalImage
                : service.PrincipalImage.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    ? service.PrincipalImage
                    : await blobServices.PresignedGetUrl(service.PrincipalImage, ct);

            var newBlogService = new BlogServices
            {
                IdBlog = blog.Id,
                IdService = service.Id,
                // No necesitas asignar Service y Blog cuando ya tienes los IDs
            };

            // Agregar directamente al DbContext, no a la colección
            dbContext.BlogServices.Add(newBlogService);
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new AddServiceToBlogResponse
            {
                IdBlog = blog.Id,
                IdService = service.Id,
                ServiceResponse = new AddServiceToBlogServiceResponse
                {
                    Id = service.Id,
                    PrincipalName = service.PrincipalName,
                    PrincipalImage = url,
                }
            });
        }
    }
}