using Suntravel.Utils.Commons;

namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest
{
    public class GetAllRolesRequest 
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedTo { get; set; }
    }
}
