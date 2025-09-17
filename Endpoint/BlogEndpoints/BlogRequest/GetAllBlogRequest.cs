using Suntravel.Data.Models;

namespace Suntravel.Endpoint.BlogEndpoints.BlogRequest
{
    public class GetAllBlogRequest
    {
        //filters by model
        public string? Search { get; set; }
        public string? Language { get; set; }
        public BlogType? BlogType { get; set; }
        public bool? Top { get; set; }
        //filters by order
        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; }
        //filters by paginated
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}
