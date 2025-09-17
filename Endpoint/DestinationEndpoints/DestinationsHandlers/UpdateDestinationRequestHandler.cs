using Microsoft.EntityFrameworkCore;
using Suntravel.Abstractions;
using Suntravel.Data;
using Suntravel.Endpoint.DestinationEndpoints.DestinationRequest;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;
using Suntravel.Services.MinioService;
using Suntravel.Utils;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationsHandlers;

public class UpdateDestinationRequestHandler (SuntravelDbContext _ctx, ILogger<UpdateDestinationRequestHandler> _logger, IBlobServices blobServices)
    : IRequestHandler<UpdateDestinationRequest,UpdateDestinationsResponse>
{
    
    bool needsLanguageCodeChange(string newLanguage, string oldLanguage) => !string.IsNullOrEmpty(newLanguage) && newLanguage != oldLanguage;
    public async Task<Result<UpdateDestinationsResponse>> HandleAsync(UpdateDestinationRequest request, CancellationToken cancellationToken = default)
    {
         
        var destination = await _ctx
            .Destinations
            .Include(d => d.DestinationTranslates)!
                    .ThenInclude(dt => dt.Language)
            .FirstOrDefaultAsync(d => d.Id == request.IdDestinationUpdate, cancellationToken);
            
        _logger.LogInformation("Updating destination with id: {Id}", destination?.Id);
        _logger.LogInformation("DestinationTranslates count is: {Count}", destination?.DestinationTranslates?.Count);
           
        if (destination == null)
            return Result<UpdateDestinationsResponse>.FromFailure("Destination not found", 404);
            
        var languageCodeSearch = request.LanguageCodeUpdateSearch;
        
        var destinationTranslate = destination!
            .DestinationTranslates?
            .FirstOrDefault(dt => dt.Language.Code == languageCodeSearch)!;

        if (destinationTranslate == null)
            return Result<UpdateDestinationsResponse>.FromFailure("Destination Translate not found", 404);

        if (needsLanguageCodeChange(request.LanguageCodeUpdateUpdate, destinationTranslate.Language.Code))
        {
            var language = await _ctx.Languages
                .SingleOrDefaultAsync(l => l.Code == request.LanguageCodeUpdateUpdate, cancellationToken);
    
            if (language == null)
            { 
                return Result<UpdateDestinationsResponse>.FromFailure($"Language with code {request.LanguageCodeUpdateUpdate} not found", 404);
            }
    
            _logger.LogInformation("Updating language code for destination with language id: {Id}", language.Id);
            
            destinationTranslate.LanguageId = language.Id;
            destinationTranslate.Language = language;
        }
        
        if (!string.IsNullOrEmpty(request.Name))
        {
            destinationTranslate.Name = request.Name;
        }

        if (!string.IsNullOrEmpty(request.Description))
        {
            destinationTranslate.Description = request.Description;
        }
        
        if (request.Curiosities != null)
        { 
            destinationTranslate.Curiosities = request.Curiosities;
        }
            
        if (request.PrincipalImage is not null)
        {

            if (!string.IsNullOrEmpty(destination.PrincipalImage))
            {
                await blobServices.DeleteBlob(destination.PrincipalImage, cancellationToken);
            }
            string objectPath = string.Empty;
            
            try
            {
                objectPath = await blobServices.UploadBlob(request.PrincipalImage, null, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error uploading new principal image {ex.Message}");
            }

            destination.PrincipalImage = objectPath;
        }

        if (request.IsActive.HasValue)
        {
            destination.IsActive = request.IsActive.Value;
        }
            
        if (!string.IsNullOrEmpty(request.PrincipalName))
        {
            destination.PrincipalName = request.PrincipalName;
        }

        var response = new UpdateDestinationsResponse(
            destination.Id,
            destination.PrincipalName,
            destination.PrincipalImage,
            destination.IsActive,
            destination!
                .DestinationTranslates!
                .Where(dt => dt.IdDestination == destination.Id)
                .Select(dt =>
                    new DestinationTranslateResponse(
                        dt.Id,
                        dt.Language.Code,
                        dt.Name,
                        dt.Description,
                        dt.Curiosities))
                .ToList());

        return Result<UpdateDestinationsResponse>.FromData(response);
    }
}