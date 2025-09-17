namespace Suntravel.Endpoint.AtractionEndpoints.AtractionRequest
{
    public class CreateAtractionRequest
    {
        public IFormFile Image { get; set; }
        public string LanguageCode { get; set; }
        public string PrincipalName { get; set; } = string.Empty;
        public List<IFormFile>? Images { get; set; } = new List<IFormFile>();
        public string Name { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; } = string.Empty;
        public int MinPrice { get; set; } = 0;
        public List<string>? IncludedAtractions { get; set; } = new List<string>();
    }
}
