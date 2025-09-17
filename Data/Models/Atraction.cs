namespace Suntravel.Data.Models
{
    public class Atraction
    {
        public int Id { get; set; }
        public string Image { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public ICollection<DestinationAtraction>? DestinationAtractions { get; set; } = new List<DestinationAtraction>();
        public ICollection<AtractionTranslate>? AtractionTranslates { get; set; } = new List<AtractionTranslate>();
        public bool IsActive { get; set; } = true;
        public List<string>? Images { get; set; } = new List<string>();


    }

    public class AtractionTranslate
    {
        public int Id { get; set; }
        public int IdAtraction { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Atraction Atraction { get; set; } = null!;
        public string Duration { get; set; } = string.Empty;
        public int MinPrice { get; set; } = 0;
        public List<string>? IncludedAtractions { get; set; } = new List<string>();
        public Language Language { get; set; } = null!;
        public int LanguageId { get; set; }
    }   
}   
