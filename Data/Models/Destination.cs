namespace Suntravel.Data.Models
{
    public class Destination
    {
        public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new List<string>();
        public ICollection<DestinationAtraction>? DestinationAtractions { get; set; } = new List<DestinationAtraction>();
        public ICollection<BlogDestinations>? BlogDestinations { get; set; } = new List<BlogDestinations>();
        public ICollection<DestinationTranslate>? DestinationTranslates { get; set; } = new List<DestinationTranslate>();
        public bool IsActive { get; set; } = true;



    }

    public class DestinationTranslate
    {
        public int Id { get; set; }
        public int IdDestination { get; set; }
        public Language Language { get; set; } = new Language();
        public int LanguageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Destination Destination { get; set; } = null!;
        public List<string>? Curiosities { get; set; } = new List<string>();


    }
}
