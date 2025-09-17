using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class BlogResponse
    {
        public int IdTranslate { get; set; }
        public int IdBlog { get; set; }

        public Blog? Blog { get; set; }
        public string LanguageCode { get; set; }
        public string Name { get; set; }
        public string HTMlContent { get; set; }
        public string PrincipalImage { get; set; }
        public List<string>? Images { get; set; }
        public bool IsActive { get; set; }
        public BlogType BlogType { get; set; }
        public bool Top { get; set; }
    }
}
