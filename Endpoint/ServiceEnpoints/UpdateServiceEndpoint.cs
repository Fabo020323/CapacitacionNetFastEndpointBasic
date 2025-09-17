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
    [RequirePermission("UpdateServicePermission", "services", PermissionType.Edit,
                  Description = "Actualizar servicio")]
    public class UpdateServiceEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
        Endpoint<UpdateServiceRequest, Results<Ok<UpdateServiceResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/service/{IdServicesUpdate}/update");
            Description(x => x
                .WithName("UpdateService")
                .Produces<UpdateServiceResponse>()
                .ProducesProblem(404)
                .ProducesProblem(500));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<UpdateServiceResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(
            UpdateServiceRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            if (userId == null)
            {
                return TypedResults.Unauthorized();
            }

            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "UpdateServicePermission");
            if (!hasPermission)
            {
                return TypedResults.Unauthorized();
            }
            //Search
            var service = await dbContext.Services
                .Include(s => s.ServiceTranslates)
                    .ThenInclude(st => st.Language)
                .FirstOrDefaultAsync(s => s.Id == req.IdServicesUpdate, ct);
            if (service == null)
            {
                return TypedResults.NotFound($"Service with ID {req.IdServicesUpdate} not found.");
            }

            if (string.IsNullOrEmpty(req.LanguageCodeUpdateSearch))
            {
                req.LanguageCodeUpdateSearch = "es"; // Default language code
            }

            // Validate PrincipalName
            if (string.IsNullOrEmpty(req.PrincipalName))
            {
                return new ProblemDetails
                {
                    Status = 400,
                    Detail = "PrincipalName is required."
                };
            }
            var serviceTranslate = service.ServiceTranslates?
                .FirstOrDefault(x => x.Language != null && x.Language.Code == req.LanguageCodeUpdateSearch);
            if (serviceTranslate == null)
            {
                return TypedResults.NotFound($"Service translation for language code {req.LanguageCodeUpdateSearch} not found.");
            }
            //Update
            bool needsLanguageCodeChange = !string.IsNullOrEmpty(req.LanguageCodeUpdateUpdate)
                && req.LanguageCodeUpdateUpdate != serviceTranslate.Language?.Code;

            if (needsLanguageCodeChange)
            {
                var LanguageCodeUpdateUpdate = await dbContext.Languages
                    .FirstOrDefaultAsync(l => l.Code == req.LanguageCodeUpdateUpdate, ct);
                // Si necesitas cambiar LanguageCode, crear un nuevo registro
                if (LanguageCodeUpdateUpdate == null)
                {
                    return TypedResults.NotFound($"Language with code '{req.LanguageCodeUpdateUpdate}' not found.");
                }
                // Verificar si ya existe una traducción para el nuevo idioma
                var existingTranslation = service.ServiceTranslates?
                    .FirstOrDefault(st => st.Language != null && st.Language.Code == req.LanguageCodeUpdateUpdate);
                
                if (existingTranslation != null)
                {
                    // Si ya existe, actualizar esa traducción
                    existingTranslation.Name = !string.IsNullOrEmpty(req.Name) ? req.Name : existingTranslation.Name;
                    existingTranslation.Description = !string.IsNullOrEmpty(req.Description) ? req.Description : existingTranslation.Description;
                    existingTranslation.IncludedServices = req.IncludedServices ?? existingTranslation.IncludedServices;
                    serviceTranslate = existingTranslation;
                }
                else
                {
                    // Si no existe, crear una nueva traducción
                    var newServiceTranslate = new ServiceTranslate
                    {
                        LanguageId = LanguageCodeUpdateUpdate.Id,
                        Language = LanguageCodeUpdateUpdate,
                        Name = !string.IsNullOrEmpty(req.Name) ? req.Name : serviceTranslate.Name,
                        Description = !string.IsNullOrEmpty(req.Description) ? req.Description : serviceTranslate.Description,
                        IdService = serviceTranslate.IdService,
                        IncludedServices = req.IncludedServices ?? serviceTranslate.IncludedServices ?? new List<string>()
                    };

                    dbContext.ServiceTranslates.Add(newServiceTranslate);
                    serviceTranslate = newServiceTranslate;
                }
            }
            else
            {
                // Si no cambias LanguageCode, actualizar normalmente
                if (!string.IsNullOrEmpty(req.Name))
                {
                    serviceTranslate.Name = req.Name;
                }
                if (!string.IsNullOrEmpty(req.Description))
                {
                    serviceTranslate.Description = req.Description;
                }
                if (req.IncludedServices != null)
                {
                    serviceTranslate.IncludedServices = req.IncludedServices;
                }
                else
                {
                    serviceTranslate.IncludedServices = serviceTranslate.IncludedServices ?? new List<string>();
                }
            }
            if (req.PrincipalImage is not null)
            {
                // Try to delete the old image, but don't fail if MinIO is not available
                try
                {
                    if (!string.IsNullOrEmpty(service.PrincipalImage))
                    {
                        await blobServices.DeleteBlob(service.PrincipalImage, ct);
                    }
                }
                catch (Exception ex)
                {
                    // Log the error but continue with the update
                    Console.WriteLine($"Warning: Could not delete old image from MinIO: {ex.Message}");
                }

                string objectPath = "";
                try
                {
                    objectPath = await blobServices.UploadBlob(req.PrincipalImage, null, ct);
                    // Generate presigned URL and save it to database like CreateServiceEndpoint does
                    var presignedImageUrl = await blobServices.PresignedGetUrl(objectPath, ct);
                    service.PrincipalImage = presignedImageUrl;
                }
                catch (Exception ex)
                {
                    return new ProblemDetails
                    {
                        Status = 500,
                        Detail = $"Error uploading image: {ex.Message}"
                    };
                }
            }
            // Update PrincipalName
            service.PrincipalName = req.PrincipalName;

            // Update Images array
            if (req.AdditionalImages?.Any() == true)
            {
                // Upload new additional images
                var uploadedImages = new List<string>();
                foreach (var image in req.AdditionalImages)
                {
                    try
                    {
                        var imagePath = await blobServices.UploadBlob(image, null, ct);
                        // Generate presigned URL like CreateServiceEndpoint does
                        var presignedImageUrl = await blobServices.PresignedGetUrl(imagePath, ct);
                        uploadedImages.Add(presignedImageUrl);
                    }
                    catch (Exception ex)
                    {
                        return new ProblemDetails
                        {
                            Status = 500,
                            Detail = $"Error uploading additional image: {ex.Message}"
                        };
                    }
                }
                
                // If Images array is also provided, combine with new uploads
                if (req.Images != null && req.Images.Any())
                {
                    var presignedImages = new List<string>();
                    foreach (var imagePath in req.Images)
                    {
                        if (!string.IsNullOrEmpty(imagePath) && !imagePath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        {
                            // Generate presigned URL for each existing image path
                            var presignedUrl = await blobServices.PresignedGetUrl(imagePath, ct);
                            presignedImages.Add(presignedUrl);
                        }
                        else
                        {
                            // Already a presigned URL or empty, use as is
                            presignedImages.Add(imagePath);
                        }
                    }
                    // Combine existing images with new uploads
                    service.Images = presignedImages.Concat(uploadedImages).ToList();
                }
                else
                {
                    // Only new uploads, combine with existing images in database
                    var existingImages = service.Images ?? new List<string>();
                    service.Images = existingImages.Concat(uploadedImages).ToList();
                }
            }
            else if (req.Images != null && req.Images.Any())
            {
                // If Images array is provided (paths), convert to presigned URLs like CreateServiceEndpoint does
                var presignedImages = new List<string>();
                foreach (var imagePath in req.Images)
                {
                    if (!string.IsNullOrEmpty(imagePath) && !imagePath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        // Generate presigned URL for each image path
                        var presignedUrl = await blobServices.PresignedGetUrl(imagePath, ct);
                        presignedImages.Add(presignedUrl);
                    }
                    else
                    {
                        // Already a presigned URL or empty, use as is
                        presignedImages.Add(imagePath);
                    }
                }
                service.Images = presignedImages;
            }
            else
            {
                // If no Images provided, keep existing images
                service.Images = service.Images ?? new List<string>();
            }

            if (req.IsActive.HasValue)
            {
                service.IsActive = req.IsActive.Value;
            }
            await dbContext.SaveChangesAsync(ct);
            return TypedResults.Ok(new UpdateServiceResponse
            {
                TranslateId = serviceTranslate.Id,
                ServiceId = service.Id,
                PrincipalName = service.PrincipalName,
                LanguageCode = serviceTranslate.Language?.Code ?? "unknown",
                Name = serviceTranslate.Name,
                Description = serviceTranslate.Description,
                PrincipalImage = service.PrincipalImage,
                Images = service.Images,
                IsActive = service.IsActive,
                IncludedServices = serviceTranslate.IncludedServices
            });
        }
    }
}
