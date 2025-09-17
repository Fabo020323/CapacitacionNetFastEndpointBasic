using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;
namespace Suntravel.Endpoint.DestinationEndpoints
{
    [RequirePermission("CreateDestinationPermission", "destinations", PermissionType.Create, 
                  Description = "Crear nuevos destinos")]
    public class CreateDestinationEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker): 
        Endpoint<CreateDestinationRequest,Results<Ok<CreateDestinationResponse>, Conflict<string>, BadRequest<string>,NotFound<string>, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/destination/create");
            Description(x => x
                .WithName("CreateDestination")
                .Produces<CreateDestinationResponse>(StatusCodes.Status200OK)
                .Produces<string>(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
            AllowFileUploads();
        }
        public override async Task<Results<Ok<CreateDestinationResponse>, Conflict<string>, BadRequest<string>, NotFound<string>, UnauthorizedHttpResult>>
            ExecuteAsync(CreateDestinationRequest request, CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateDestinationPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            DestinationTranslate destinationTranslate;
            var images = new List<string>();

            if (string.IsNullOrEmpty(request.LanguageCode) || request.LanguageCode.Length != 2)
            {
                return TypedResults.BadRequest("Language code must be a 2-letter code (e.g., 'es', 'en').");
            }
            var language = await dbContext.Languages
                .FirstOrDefaultAsync(l => l.Code == request.LanguageCode, ct);
            if (language == null)
            {
                return TypedResults.NotFound($"Language with code '{request.LanguageCode}' not found.");
            }

            var destination = await dbContext.Destinations
            .Include(d => d.DestinationTranslates)
            .ThenInclude(dt => dt.Language)
                .FirstOrDefaultAsync(d => d.PrincipalName == request.PrincipalName);
            
            if (destination is not null)
            {
                   var existingTranslate = destination.DestinationTranslates?
                     .Where(dt => dt.Language != null)
                    .FirstOrDefault(dt => dt.Name == request.Name && dt.Language.Code == request.LanguageCode);

                if (existingTranslate is not null)
                    return TypedResults.Conflict($"A service with name '{request.Name}' already exists in language '{request.LanguageCode}'.");

                destinationTranslate = new DestinationTranslate
                {
                    Name = request.Name,
                    Description = request.Description,
                    LanguageId = language!.Id,
                    Language = language,
                    IdDestination = destination.Id,
                    Curiosities = request.Curiosities
                };
                destination.DestinationTranslates?.Add(destinationTranslate);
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
                    return TypedResults.BadRequest($"Error al subir la imagen: {ex.Message}");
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
                var presignedImageUrl = await blobServices.PresignedGetUrl(objectPath, ct);

                destination = new Destination
                {
                    PrincipalName = request.PrincipalName,
                    PrincipalImage = presignedImageUrl,
                    Images = images,
                    DestinationTranslates = new List<DestinationTranslate>(),
                    IsActive = true
                };

                destinationTranslate = new DestinationTranslate
                {
                    Name = request.Name,
                    Description = request.Description,
                    LanguageId = language!.Id,
                    Language = language,
                    IdDestination = destination.Id,
                    Curiosities = request.Curiosities

                };
                destination.DestinationTranslates.Add(destinationTranslate);
                dbContext.Destinations.Add(destination);
            }
            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new CreateDestinationResponse
            {
                IdDestination = destination.Id,
                PrincipalName = destination.PrincipalName,
                PrincipalImage = destination.PrincipalImage,
                Name = request.Name,
                IdTranslate = destinationTranslate!.Id,
                Description = request.Description,
                LanguageCode = request.LanguageCode,
                Images = destination.Images,
                IsActive = destination.IsActive,
                Curiosities = request.Curiosities
            });


        }
    }
}
