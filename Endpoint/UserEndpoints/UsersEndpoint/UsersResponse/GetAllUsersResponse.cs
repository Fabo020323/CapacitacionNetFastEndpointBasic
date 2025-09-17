namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersResponse
{
    /// <summary>
    /// Response DTO para la lista de usuarios
    /// </summary>
    public class GetAllUsersResponse
    {
        /// <summary>
        /// ID único del usuario
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Email del usuario
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del usuario
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Apellido del usuario
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Nombre completo del usuario
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Número de teléfono del usuario
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Fecha de creación del usuario
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Fecha del último login
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Indica si el usuario está activo
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Indica si el email está verificado
        /// </summary>
        public bool EmailVerified { get; set; }

        /// <summary>
        /// Lista de roles del usuario
        /// </summary>
        public List<UserRoleInfo> Roles { get; set; } = new List<UserRoleInfo>();

        /// <summary>
        /// Cantidad total de roles asignados
        /// </summary>
        public int RolesCount { get; set; }
    }

    /// <summary>
    /// Información básica del rol del usuario
    /// </summary>
    public class UserRoleInfo
    {
        /// <summary>
        /// ID del rol
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del rol
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descripción del rol
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Indica si el rol está activo
        /// </summary>
        public bool IsActive { get; set; }
    }
}
