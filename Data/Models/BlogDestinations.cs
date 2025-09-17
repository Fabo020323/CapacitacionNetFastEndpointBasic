namespace Suntravel.Data.Models
{
    public class BlogDestinations
    {
        public int? IdBlog { get; set; }
        public int IdDestination { get; set; }  
        
        public Blog? Blog { get; set; }
        public Destination? Destination { get; set; }
    }
}
