namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest
{
    public class UpdateRolesRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
    }
}