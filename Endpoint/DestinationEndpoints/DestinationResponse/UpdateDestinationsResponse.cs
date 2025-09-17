using Suntravel.Data.Models;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationResponse
{
    public record UpdateDestinationsResponse(
        int Id,
        string PrincipalName,
        string PrincipalImage,
        bool IsActive,
        List<DestinationTranslateResponse> DestinationsTranslateResponses);

    public record DestinationTranslateResponse(
        int Id,
        string? LanguageCode,
        string? Name,
        string? Description,
        List<string>? Curiosities);
}
