using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class CreateBlogResponse
    {
        public string PrincipalImage { get; set; }
        // public string PresignedUrlPrincipalImage { get; set; }

        public string PrincipalName { get; set; }
        public List<string>? Images { get; set; }
        public bool IsActive { get; set; }
        public int IdTranslate { get; set; }
        public int IdBlog { get; set; }
        public string LanguageCode { get; set; } 
        public string Name { get; set; }
        public string HTMlContent { get; set; } 
        public BlogType BlogType { get; set; }
        public bool Top { get; set; }


    }
}
