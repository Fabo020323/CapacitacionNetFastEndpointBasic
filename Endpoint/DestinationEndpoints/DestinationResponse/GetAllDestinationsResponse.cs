using Suntravel.Data.Models;
using Suntravel.Endpoint.BlogEndpoints.BlogResponse;
using Suntravel.Endpoint.ServiceEnpoints.ServiceResponse;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationResponse
{
    public class GetAllDestinationsResponse
    {
        public int IdDestination { get; set; }
        public string PrincipalImage { get; set; }
        public string PrincipalName { get; set; } 
        public List<string> Images { get; set; }
        public bool IsActive { get; set; } = true;
        public List<DestinationTraslateResponse> DestinationTraslateResponses { get; set; } = new();
    }

    public class DestinationTraslateResponse
    {
        public int Id { get; set; }
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string>? Curiosities { get; set; } = new List<string>();
    }
}
