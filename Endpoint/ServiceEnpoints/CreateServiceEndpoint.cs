using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Data;
using Suntravel.Data.Models;
using Suntravel.Endpoint.ServiceEnpoints.ServiceRequest;
using Suntravel.Endpoint.ServiceEnpoints.ServiceResponse;
using Suntravel.Services.MinioService;
using Suntravel.Utils.Authorization;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.ServiceEnpoints
{
    [RequirePermission("CreateServicePermission", "services", PermissionType.Create, 
                  Description = "Crear nuevos servicios")]
    public class CreateServiceEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker): 

        Endpoint<CreateServiceRequest, Results<Ok<CreateServiceResponse>,Conflict<string>,ProblemDetails,UnauthorizedHttpResult>>
    { 
        public override void Configure()
        {
            Post("/service/create");
            Description(x => x
                .WithName("CreateService")
                .Produces<CreateServiceResponse>(StatusCodes.Status200OK)
                .Produces<string>(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError)
                .Produces<UnauthorizedHttpResult>(StatusCodes.Status401Unauthorized));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<CreateServiceResponse>, Conflict<string>, ProblemDetails, UnauthorizedHttpResult>>
            ExecuteAsync(CreateServiceRequest request, CancellationToken ct)
        {
            // Autorización
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "CreateServicePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }

            var images = new List<string>();

            // Validate required fields
            if (string.IsNullOrEmpty(request.PrincipalName))
            {
                AddError("PrincipalName is required.");
            }

            if (string.IsNullOrEmpty(request.Name))
            {
                AddError("Name is required.");
            }

            if (string.IsNullOrEmpty(request.Description))
            {
                AddError("Description is required.");
            }

            if (request.PrincipalImage == null)
            {
                AddError("PrincipalImage is required.");
            }

            if (string.IsNullOrEmpty(request.LanguageCode) || request.LanguageCode.Length != 2)
            {
                AddError("Language code must be a 2-letter code (e.g., 'es', 'en').");
            }

            if (ValidationFailures.Any())
            {
                ThrowError(string.Join("; ", ValidationFailures.Select(x => x.ErrorMessage)), statusCode: 400);
            }
            var language = await dbContext.Languages.FirstOrDefaultAsync(l => l.Code == request.LanguageCode, ct);
            if (language == null)
            {
                ThrowError($"Language with code '{request.LanguageCode}' not found.", statusCode: 404);
            }
            
            var service = await dbContext.Services.Include(s => s.ServiceTranslates)
                .FirstOrDefaultAsync(s => s.PrincipalName == request.PrincipalName,ct);

            var serviceTranslate = await dbContext.ServiceTranslates
                .Include(st => st.Language)
                .FirstOrDefaultAsync(st => st.Name == request.Name && st.Language.Code == request.LanguageCode, ct);

            if (serviceTranslate is not null)
                return TypedResults.Conflict($"A service with name '{request.Name}' already exists in language '{request.LanguageCode}'.");

            if (service is not null)
            {
                var serviceExistTranslate = new ServiceTranslate
                {
                    Name = request.Name,
                    Description = request.Description,
                    LanguageId = language.Id,
                    Language = language,
                    IdService = service.Id,
                    IncludedServices = request.IncludedServices ?? new List<string>()
                };
                service.ServiceTranslates?.Add(serviceExistTranslate);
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
                    ThrowError($"Error al subir la imagen: {ex.Message}", statusCode: 500);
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
                service = new Data.Models.Service
                {
                    PrincipalName = request.PrincipalName,
                    PrincipalImage = presignedImageUrl,
                    Images = images,
                    ServiceTranslates = new List<ServiceTranslate>(),
                    IsActive = true
                };
                serviceTranslate = new ServiceTranslate 
                { 
                    Service = service,
                    LanguageId = language.Id,
                    Language = language,
                    Name = request.Name,
                    Description = request.Description,
                    IncludedServices = request.IncludedServices ?? new List<string>()
                };
                service.ServiceTranslates.Add(serviceTranslate);
                dbContext.Services.Add(service);
            }

            await dbContext.SaveChangesAsync(ct);

            return TypedResults.Ok(new CreateServiceResponse
            {
                ServiceId = service.Id,
                PrincipalImage = service.PrincipalImage,
                Name = request.Name,
                IdTranslate = serviceTranslate!.Id,
                PrincipalName = service.PrincipalName,
                Description = request.Description,
                LanguageCode = request.LanguageCode,
                Images = images,
                IncludedServices = request.IncludedServices
            });


        }


    }
}
