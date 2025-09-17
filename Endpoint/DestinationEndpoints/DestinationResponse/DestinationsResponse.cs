namespace Suntravel.Endpoint.DestinationEndpoints.DestinationResponse
{
    public class DestinationsResponse
    {
        public int IdTranslate { get; set; }
        public int IdDestination { get; set; }
        public string PrincipalName { get; set; } 
        public string PrincipalImage { get; set; }
        public List<string> Images { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

    }
}
