using Suntravel.Data.Models;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationResponse
{
    public class GetByIdDestinationResponse
    {
        public int IdDestination { get; set; }
        public string PrincipalName { get; set; }
        public List<string>? Images { get; set; }
        public bool IsActive { get; set; }
        public string? PrincipalImage { get; set; }


        public List<GetByIdDestinationTraslateResponse> DestinationTraslateResponses { get; set; }


    }
    public class GetByIdDestinationTraslateResponse
    {
        public int IdTranslate { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string>? Curiosities { get; set; } = new List<string>();
    }
}
