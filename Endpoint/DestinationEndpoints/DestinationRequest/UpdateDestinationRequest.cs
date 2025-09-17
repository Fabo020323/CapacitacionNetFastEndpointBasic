using Suntravel.Abstractions;
using Suntravel.Endpoint.DestinationEndpoints.DestinationResponse;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationRequest
{
    public record UpdateDestinationRequest(
        int IdDestinationUpdate,
        string LanguageCodeUpdateSearch,
        string? PrincipalName,
        string LanguageCodeUpdateUpdate,
        string? Name,
        string? Description,
        List<string?> Curiosities,
        bool? IsActive,
        IFormFile? PrincipalImage) : ICommand<UpdateDestinationsResponse>;
}