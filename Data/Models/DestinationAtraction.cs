namespace Suntravel.Data.Models
{
    public class DestinationAtraction
    {
        public int IdDestination { get; set; }
        public int IdAtraction { get; set; }
        public Destination? Destination { get; set; }
        public Atraction? Atraction { get; set; }
    }
}
