namespace Suntravel.Endpoint.LanguageEndpoints.LanguageRequest
{
    public class GetAllLanguageRequest
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }
        public bool? IsActive { get; set; }
    }
}
