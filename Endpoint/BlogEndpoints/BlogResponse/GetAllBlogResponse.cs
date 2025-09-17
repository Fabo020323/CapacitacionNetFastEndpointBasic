using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class GetAllBlogResponse
    {
        public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public List<string>? Images { get; set; } = new List<string>();
        public ICollection<BlogDestinationsResponse>? BlogDestinations { get; set; } = new List<BlogDestinationsResponse>();
        public ICollection<BlogServicesResponse>? BlogServices { get; set; } = new List<BlogServicesResponse>();
        public List<BlogTranslateResponse>? BlogTranslates { get; set; }
        public bool IsActive { get; set; } = true;
        public BlogType BlogType { get; set; }
        public bool Top { get; set; }


    }

    public class BlogTranslateResponse
    {
        public int IdTranslate { get; set; }
        public int IdBlog { get; set; }
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string HTMlContent { get; set; } = string.Empty;
    }

    public class BlogDestinationsResponse
    {
        public int Id { get; set; }

    }
    public class BlogServicesResponse
    {
        public int Id { get; set; }
       
    }

}
