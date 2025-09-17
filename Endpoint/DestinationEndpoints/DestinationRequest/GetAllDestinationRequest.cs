namespace Suntravel.Endpoint.DestinationEndpoints.DestinationRequest
{
    public class GetAllDestinationRequest
    {
        //filters by model
        public string? Search { get; set; }
        public string? Language { get; set; }
        //filters by order

        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; }
        //filters by paginated
        public int? Page { get; set; }
        public int? PageSize { get; set; }
    }
}
