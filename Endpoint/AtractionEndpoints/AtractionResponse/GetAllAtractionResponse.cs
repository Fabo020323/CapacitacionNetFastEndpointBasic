using Suntravel.Data.Models;

namespace Suntravel.Endpoint.AtractionEndpoints.AtractionResponse
{
    public class GetAllAtractionResponse
    {
        public int Id { get; set; }
        public string Image { get; set; } = string.Empty;
        public List<string>? Images { get; set; } = new List<string>();
        public string PrincipalName { get; set; } = string.Empty;
        public List<AtractionTranslateResponse>? AtractionTranslates { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }

    public class AtractionTranslateResponse
    {
        public int Id { get; set; }
        public int IdAtraction { get; set; }
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public int MinPrice { get; set; } = 0;
        public List<string>? IncludedAtractions { get; set; } = new List<string>();
    }
}
