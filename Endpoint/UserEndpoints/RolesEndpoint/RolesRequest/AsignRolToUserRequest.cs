namespace Suntravel.Endpoint.UserEndpoints.RolesEndpoint.RolesRequest
{
    public class AsignRolToUserRequest
    {
        public required int UserId { get; set; }
        public required int RoleId { get; set; }
    }
}