namespace Suntravel.Endpoint.UserEndpoints.PermissionEndpoint.PermissionResponse
{
    public class UpdatePermissionResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Resource { get; set; }

    }
}
