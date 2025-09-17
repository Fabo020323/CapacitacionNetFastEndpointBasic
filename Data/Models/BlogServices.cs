namespace Suntravel.Data.Models
{
    public class BlogServices
    {
        public int? IdBlog { get; set; }
        public Blog? Blog { get; set; }
        public int IdService { get; set; }
        public Service? Service { get; set; }
    }
}
