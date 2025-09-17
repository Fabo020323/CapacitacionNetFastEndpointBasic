namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class AddBlogDestinationResponse
    {
        public int BlogId { get; set; }
        public int DestinationId { get; set; }
        public AddBlogDestinationResponseDestination? Destination { get; set; }

    }

    public class AddBlogDestinationResponseDestination
    {
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;
    }
}