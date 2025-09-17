namespace Suntravel.Endpoint.RequestBaseEndpoint.RequestBaseRequest
{
    public class GetAllRequestBaseRequest
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }

        public DateTime? DateOfJourney { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public int? NumberOfPeople { get; set; } 
    }
}
