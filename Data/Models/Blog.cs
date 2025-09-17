namespace Suntravel.Data.Models
{
    public class Blog
    {
        public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public List<string>? Images { get; set; } = new List<string>();
        public ICollection<BlogDestinations>? BlogDestinations { get; set; } = new List<BlogDestinations>();
        public ICollection<BlogServices>? BlogServices { get; set; } = new List<BlogServices>();
        public ICollection<BlogTranslate>? BlogTranslates { get; set; } = new List<BlogTranslate>();
        public bool IsActive { get; set; } = true;
        public BlogType blogType { get; set; } 
        public bool Top { get; set; } = false;
    }

    public class BlogTranslate
    {
        public int Id { get; set; }
        public int IdBlog { get; set; }
        public Language Language { get; set; }
        public int LanguageId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string HTMlContent { get; set; } = string.Empty;
        public Blog Blog { get; set; } = null!;
    }
}
