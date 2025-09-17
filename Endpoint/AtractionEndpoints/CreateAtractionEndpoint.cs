using FastEndpoints;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;
using Suntravel.Endpoint.AtractionEndpoints.AtractionResponse;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.AtractionEndpoints
{
    [RequirePermission("CreateAttractionPermission", "attractions", PermissionType.Create, 
                  Description = "Crear nuevas atracciones")]
    public class CreateAtractionEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker)
        :Endpoint<CreateAtractionRequest, Results<Ok<CreateAtractionResponse>,Conflict<string>,BadRequest<string>,UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Post("/atraction/create");
            Description(x => x
                .WithName("CreateAtraction")
                .Produces<CreateAtractionResponse>(StatusCodes.Status200OK)
                .Produces<string>(StatusCodes.Status409Conflict)
                .Produces<string>(StatusCodes.Status400BadRequest) 
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<CreateAtractionResponse>, Conflict<string>, BadRequest<string>, UnauthorizedHttpResult>>
           ExecuteAsync(CreateAtractionRequest request, CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateAttractionPermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var images = new List<string>();
            
            if (string.IsNullOrEmpty(request.LanguageCode) || request.LanguageCode.Length != 2)
            {
                return TypedResults.BadRequest("Language code must be a 2-letter code (e.g., 'es', 'en').");
            }
            
            var language = await dbContext.Languages
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Code == request.LanguageCode.ToLower(), ct);
            
            if (language == null)
            {
                return TypedResults.BadRequest($"Language with code '{request.LanguageCode}' not found.");
            }

            //search atraction
            var atraction = await dbContext.Atractions
                .Include(a => a.AtractionTranslates)
                    .ThenInclude(a => a.Language)
                .FirstOrDefaultAsync(a => a.PrincipalName.ToLower() == request.PrincipalName.ToLower(), cancellationToken: ct);
            
            //validate dont exist this translate atraction
            var atractionTranslate = await dbContext.AtractionTranslates
                .FirstOrDefaultAsync(st => st.Name.ToLower() == request.Name.ToLower() && st.Language.Code.ToLower() == request.LanguageCode.ToLower(), ct);

            if (atraction is not null)
            {
                var existLanguage = atraction
                    .AtractionTranslates != null && atraction
                    .AtractionTranslates.Any(at => at.Language.Code.ToLower() == request.LanguageCode.ToLower());
                
                if (existLanguage)
                    return TypedResults.Conflict($"Language with code '{request.LanguageCode}' already exists.");
                
                if (atractionTranslate is null)
                {
                    var atractionTranslateNew = new AtractionTranslate
                    {
                        Name = request.Name,
                        LanguageId = language.Id,
                        Description = request.Description,
                        Duration = request.Duration,
                        MinPrice = request.MinPrice,
                        IncludedAtractions = request.IncludedAtractions,
                        IdAtraction = atraction.Id
                    };
                    atraction.AtractionTranslates?.Add(atractionTranslateNew);
                }
            }
            else
            {
                string objectPath = "";
                try
                {
                    objectPath = await blobServices.UploadBlob(request.Image, null, ct);
                }
                catch (Exception ex)
                {
                    ThrowError($"Error al subir la imagen: {ex.Message}", statusCode: 500);
                }
            
                if (request.Images.Any())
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

                atractionTranslate = new AtractionTranslate
                {
                    Name = request.Name,
                    Description = request.Description,
                    LanguageId = language!.Id,
                    Duration = request.Duration,
                    MinPrice = request.MinPrice,
                    IncludedAtractions = request.IncludedAtractions
                };
                
                atraction = new Atraction
                {
                    PrincipalName = request.PrincipalName,
                    Image = presignedImageUrl,
                    IsActive = true,
                    Images = images,
                    AtractionTranslates = new List<AtractionTranslate>{atractionTranslate}
                };
                
                dbContext.Atractions.Add(atraction);
            }
            
            await dbContext.SaveChangesAsync(ct);
            
            var finalTranslate = await dbContext.AtractionTranslates
                .FirstOrDefaultAsync(t => t.IdAtraction == atraction.Id 
                                          && t.LanguageId == language.Id, ct);

            return TypedResults.Ok(new CreateAtractionResponse
            {
                PrincipalName = atraction.PrincipalName,
                Description = request.Description,
                IdAtraction = atraction.Id,
                IdTranslate = finalTranslate!.Id,
                Image = atraction.Image,
                LanguageCode = request.LanguageCode,
                Name = request.Name,
                Duration = request.Duration,
                MinPrice = request.MinPrice,
                IncludedAtractions = request.IncludedAtractions,
                IsActive = atraction.IsActive,
                Images = images
            });
        }
    }
}
