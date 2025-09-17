namespace Suntravel.Endpoint.DestinationEndpoints.DestinationRequest
{
    public class CreateDestinationRequest
    {
        public IFormFile PrincipalImage { get; set; }
        public List<IFormFile> Images { get; set; }
        public string LanguageCode { get; set; }
        public string PrincipalName { get; set; } 
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string>? Curiosities { get; set; } = new List<string>();
    }
}
