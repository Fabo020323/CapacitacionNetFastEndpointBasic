using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class GetBlogByIdResponse
    {
        public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public BlogType BlogType { get; set; }
        public bool Top { get; set; }

        public List<BlogTranslateResponse>? BlogTranslates { get; set; } = new();

        public List<DestinationSummaryResponse> Destinations { get; set; } = new();

        public List<ServiceSummaryResponse> Services { get; set; } = new();
    }

    public class BlogSummaryTranslateResponse
    {
        public string Name { get; set; } = string.Empty;
        public string HTMlContent { get; set; } = string.Empty;
    }

    public class DestinationSummaryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PrincipalImage { get; set; } = string.Empty;
    }

    public class ServiceSummaryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PrincipalImage { get; set; } = string.Empty;
    }
}
