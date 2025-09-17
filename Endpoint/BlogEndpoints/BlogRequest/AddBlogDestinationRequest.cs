namespace Suntravel.Endpoint.BlogEndpoints.BlogRequest
{
    public class AddBlogDestinationRequest
    {
        public required int BlogId { get; set; }
        public required int DestinationId { get; set; }
    }
}