namespace Suntravel.Endpoint.AtractionEndpoints.AtractionResponse
{
    public class UpdateAtractionResponse
    {
        public int Id { get; set; }
        public string Image { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string PrincipalName { get; set; } = string.Empty;

        public List<AtractionTranslateUpdateResponse> AtractionTranslates { get; set; } = new();
    }

    public class AtractionTranslateUpdateResponse
    {
        public int Id { get; set; }
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public int MinPrice { get; set; } = 0;
        public List<string>? IncludedAtractions { get; set; } = new List<string>();
    }
}
