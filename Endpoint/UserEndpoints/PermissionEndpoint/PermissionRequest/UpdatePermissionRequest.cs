using Suntravel.Data.Models.Users;

namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionRequest
{
    public class UpdatePermissionRequest
    {
        public int PermissionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public PermissionType? Type { get; set; }
        public string? Resource { get; set; }
    }
}
