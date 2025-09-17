using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class UpdateBlogResponse
    {
        public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public BlogType BlogType { get; set; }
        public bool Top { get; set; }

        public List<BlogTranslateUpdateResponse> BlogTranslateResponses { get; set; } = new List<BlogTranslateUpdateResponse>();
        public List<int> DestinationIds { get; set; } = new List<int>();
        public List<int> ServiceIds { get; set; } = new List<int>();
    }

    public class BlogTranslateUpdateResponse
    {
        public int BlogTranslateId { get; set; }
        public string LanguageCode { get; set; } = "es";
        public string Name { get; set; } = string.Empty;
        public string HTMlContent { get; set; } = string.Empty;
    }
}
