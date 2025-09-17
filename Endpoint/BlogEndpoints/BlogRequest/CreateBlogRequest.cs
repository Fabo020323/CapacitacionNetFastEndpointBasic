using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogRequest
{
    public class CreateBlogRequest
    {
        public IFormFile PrincipalImage { get; set; }
        public string PrincipalName { get; set; } 
        public List<IFormFile>? Images { get; set; }
        public string LanguageCode { get; set; } 
        public string Name { get; set; } 
        public string HTMlContent { get; set; } 
        public BlogType BlogType { get; set; } = BlogType.Destinations;
        public bool Top { get; set; } = false;
    }
}
