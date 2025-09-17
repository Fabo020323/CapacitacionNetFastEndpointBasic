namespace Suntravel.Endpoint.DestinationEndpoints.DestinationResponse
{
    public class CreateDestinationResponse
    {
        public int IdTranslate { get; set; }
        public int IdDestination { get; set; }
        public string PrincipalName { get; set; } 
        public string PrincipalImage { get; set; }
        public bool IsActive { get; set; } 
        public string LanguageCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> Images { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string>? Curiosities { get; set; } = new List<string>();
    }
}
