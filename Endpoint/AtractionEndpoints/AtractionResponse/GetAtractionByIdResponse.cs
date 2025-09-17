namespace Suntravel.Endpoint.AtractionEndpoints.AtractionResponse
{
    public class GetAtractionByIdResponse
    {
        public int Id { get; set; }
        public string Image { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<string>? Images { get; set; } = new List<string>();

        // Traducción en el idioma solicitado
        public List<AtractionTranslateByIdResponse>? Translates { get; set; }
    }

    public class AtractionTranslateByIdResponse
    {
        public int AtractionTranslateId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public int MinPrice { get; set; } = 0;
        public string Code { get; set; } = "es";
        public List<string>? IncludedAtractions { get; set; } = new List<string>();
    }
}
