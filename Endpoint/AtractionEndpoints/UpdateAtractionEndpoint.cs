using FastEndpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Suntravel.Utils.Authorization;
using Suntravel.Data;
using Suntravel.Endpoint.AtractionEndpoints.AtractionRequest;
using Suntravel.Endpoint.AtractionEndpoints.AtractionResponse;
using Suntravel.Services.MinioService;
using Suntravel.Data.Attributes;
using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.AtractionEndpoints
{
    [RequirePermission("EditAttractionPermission", "attractions", PermissionType.Edit, 
                  Description = "Editar atracciones")]
    public class UpdateAtractionEndpoint(SuntravelDbContext dbContext, IBlobServices blobServices, PermissionChecker permissionChecker) :
        Endpoint<UpdateAtractionRequest, Results<Ok<UpdateAtractionResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
    {
        public override void Configure()
        {
            Put("/atraction/{IdAtractionUpdate}/update");
            Description(x => x
                .WithName("UpdateAtraction")
                .Produces<UpdateAtractionResponse>()
                .ProducesProblem(404)
                .ProducesProblem(500));
            AllowFileUploads();
        }

        public override async Task<Results<Ok<UpdateAtractionResponse>, NotFound<string>, ProblemDetails, UnauthorizedHttpResult>>
        ExecuteAsync(
            UpdateAtractionRequest req, CancellationToken ct)
        {
            var userId = permissionChecker.GetUserIdFromContext(HttpContext);
            
            if (userId == null)
                return TypedResults.Unauthorized();
            
            var hasPermission = await permissionChecker.UserHasPermission(userId.Value, "ViewDetailsAttractionPermission");
            
            if (!hasPermission)
                return TypedResults.Unauthorized();
            
            var atraction = await dbContext.Atractions
                .Include(a => a.AtractionTranslates)
                    .ThenInclude(a => a.Language)
                .FirstOrDefaultAsync(a => a.Id == req.IdAtractionUpdate, ct);

            if (atraction == null)
                return TypedResults.NotFound($"Atraction with ID {req.IdAtractionUpdate} not found.");
            
            var languageCodeSearch = "";
            
            if (string.IsNullOrEmpty(req.LanguageCodeUpdateSearch?.Trim()))
                languageCodeSearch = "es";
            else
                languageCodeSearch = req.LanguageCodeUpdateSearch.Trim();
            
            var atractionTranslate = atraction.AtractionTranslates?
                .FirstOrDefault(at => at.Language.Code.Equals(languageCodeSearch, StringComparison.OrdinalIgnoreCase));

            if (atractionTranslate == null)
                return TypedResults.NotFound($"Translation for language '{languageCodeSearch}' not found for this attraction.");
            

            bool needsLanguageCodeChange = !string.IsNullOrEmpty(req.LanguageCodeUpdateUpdate)
                && req.LanguageCodeUpdateUpdate.Trim() != atractionTranslate.Language.Code;

            if (needsLanguageCodeChange)
            {
                var languageCodeUpdate = req.LanguageCodeUpdateUpdate!.Trim();
                
                var language = await dbContext.Languages
                    .FirstOrDefaultAsync(l => l.Code == languageCodeUpdate, ct);
                
                if(language is null)
                    return TypedResults.NotFound($"Language '{req.LanguageCodeUpdateUpdate}' not found.");
                
                //Validamos si existe otro AtractionTranslate ya con ese mismo code
                if (atraction.AtractionTranslates!
                    .Any(at => at.Language.Code.Equals(req.LanguageCodeUpdateUpdate, StringComparison.OrdinalIgnoreCase) && 
                               at.Id != atractionTranslate.Id))
                    ThrowError($"A translation for language '{languageCodeUpdate}' already exists.");

                // Si necesitas cambiar LanguageCode, crear un nuevo registro
                var newAtractionTranslate = new Data.Models.AtractionTranslate
                {
                    Id = atractionTranslate.Id,
                    LanguageId = language!.Id,
                    Language = language,
                    Name = !string.IsNullOrEmpty(req.Name) ? req.Name.Trim() : atractionTranslate.Name,
                    Description = !string.IsNullOrEmpty(req.Description) ? req.Description.Trim() : atractionTranslate.Description,
                    IdAtraction = atractionTranslate.IdAtraction,
                    Duration = !string.IsNullOrEmpty(req.Duration) ? req.Duration : atractionTranslate.Duration,
                    MinPrice = req.MinPrice > 0 ? req.MinPrice : atractionTranslate.MinPrice,
                    IncludedAtractions = req.IncludedAtractions ?? atractionTranslate.IncludedAtractions

                };

                // Eliminar el registro anterior y agregar el nuevo
                dbContext.AtractionTranslates.Remove(atractionTranslate);
                dbContext.AtractionTranslates.Add(newAtractionTranslate);
            }
            else
            {
                // Si no cambias LanguageCode, actualizar normalmente
                if (!string.IsNullOrEmpty(req.Name))
                {
                    atractionTranslate.Name = req.Name.Trim();
                }

                if (!string.IsNullOrEmpty(req.Description))
                {
                    atractionTranslate.Description = req.Description.Trim();
                }
                if (!string.IsNullOrEmpty(req.Duration))
                {
                    atractionTranslate.Duration = req.Duration.Trim();
                }
                if (req.IncludedAtractions != null && req.IncludedAtractions.Any())
                {
                    atractionTranslate.IncludedAtractions = req.IncludedAtractions;
                }
                
                if(req.MinPrice > 0)
                    atractionTranslate.MinPrice = req.MinPrice;
            }

            if (req.Image is not null)
            {
                if (!string.IsNullOrEmpty(atraction.Image))
                {
                    await blobServices.DeleteBlob(atraction.Image, ct);
                }

                string objectPath = string.Empty;
                try
                {
                    objectPath = await blobServices.UploadBlob(req.Image, null, ct);
                }
                catch (Exception ex)
                {
                    ThrowError($"Error uploading new image: {ex.Message}");
                }

                atraction.Image = objectPath;
            }

            if (req.IsActive.HasValue)
            {
                atraction.IsActive = req.IsActive.Value;
            }

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                ThrowError($"Database error while saving changes: {ex.Message}");
            }

            var response = new UpdateAtractionResponse
            {
                PrincipalName = atraction.PrincipalName,
                Id = atraction.Id,
                Image = atraction.Image,
                IsActive = atraction.IsActive,
                AtractionTranslates = atraction.AtractionTranslates?
                    .Select(at => new AtractionTranslateUpdateResponse
                    {
                        Id = at.Id,
                        LanguageCode = at.Language.Code,
                        Name = at.Name,
                        Description = at.Description,
                        Duration = at.Duration,
                        MinPrice = at.MinPrice,
                        IncludedAtractions = at.IncludedAtractions
                    })
                    .ToList() ?? new List<AtractionTranslateUpdateResponse>()
            };

            return TypedResults.Ok(response);
        }
    }
}
