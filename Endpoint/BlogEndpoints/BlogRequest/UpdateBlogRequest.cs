using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogRequest
{
    public class UpdateBlogRequest
    {
        public int IdBlogUpdate { get; set; }
        public string? LanguageCodeUpdateSearch { get; set; } 
        public string? LanguageCodeUpdateUpdate { get; set; } 
        public string? Name { get; set; }
        public string? HTMlContent { get; set; }
        public bool? IsActive { get; set; }
        public IFormFile? PrincipalImage { get; set; }
        public BlogType? BlogType { get; set; }
        public bool? Top { get; set; }
    }
}
