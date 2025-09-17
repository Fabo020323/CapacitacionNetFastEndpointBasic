namespace Suntravel.Endpoint.AtractionEndpoints.AtractionResponse
{
    public class CreateAtractionResponse
    {
        public string PrincipalName { get; set; }
        public string Image { get; set; }
        public int IdTranslate { get; set; }
        public int IdAtraction { get; set; }
        public string LanguageCode { get; set; } 
        public string Name { get; set; } 
        public string Description { get; set; }
        public string Duration { get; set; } = string.Empty;
        public int MinPrice { get; set; } = 0;
        public List<string>? IncludedAtractions { get; set; } = new List<string>();
        public bool IsActive { get; set; }
        public List<string> Images { get; set; }
    }
}
