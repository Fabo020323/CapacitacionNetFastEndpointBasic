namespace Suntravel.Endpoint.BlogEndpoints.BlogResponse
{
    public class AddServiceToBlogResponse
    {
        public int IdBlog { get; set; }
        public int IdService { get; set; }
        public required AddServiceToBlogServiceResponse ServiceResponse { get; set; } 
    }
    public class AddServiceToBlogServiceResponse
    {
         public int Id { get; set; }
        public string PrincipalImage { get; set; } = string.Empty;
        public string PrincipalName { get; set; } = string.Empty;

    }
}