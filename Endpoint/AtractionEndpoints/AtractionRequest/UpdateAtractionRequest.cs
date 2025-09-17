namespace Suntravel.Endpoint.AtractionEndpoints.AtractionRequest
{
    public class UpdateAtractionRequest
    {
        public int IdAtractionUpdate { get; set; }
        public string? LanguageCodeUpdateSearch { get; set; } 
        public string? LanguageCodeUpdateUpdate { get; set; } 
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Duration { get; set; }
        public int MinPrice { get; set; } 
        public List<string>? IncludedAtractions { get; set; }
        public bool? IsActive { get; set; }
        public IFormFile? Image { get; set; } 
    }
}
