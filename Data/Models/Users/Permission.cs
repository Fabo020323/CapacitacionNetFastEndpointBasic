namespace Suntravel.Data.Models.Users
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty; // "payments", "destinations"
        public PermissionType Type { get; set; }
        public string? Description { get; set; }

        // Relaciones - solo con roles
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

        public string DisplayName => $"{Resource}.{Type}";
    }
}