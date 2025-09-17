namespace Suntravel.Endpoint.BlogEndpoints.BlogRequest
{
    public class AddImageToBlogRequest
    {
        public required int IdBlog { get; set; }
        public required IFormFile Image { get; set; }
    }
}