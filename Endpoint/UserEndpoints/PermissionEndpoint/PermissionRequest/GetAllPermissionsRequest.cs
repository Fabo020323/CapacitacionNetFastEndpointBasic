using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest
{
    public class GetAllPermissionsRequest 
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public bool? IsDescending { get; set; }
        public int? Page { get; set; }
        public int? PageSize { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Resource { get; set; }
        public PermissionType? Type { get; set; }
    }
}
