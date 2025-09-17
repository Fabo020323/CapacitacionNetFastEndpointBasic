using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.UserEndpoints.UsersEndpoint.UsersRequest
{
    /// <summary>
    /// Request DTO para obtener todos los usuarios con filtros y paginación
    /// </summary>
    public class GetAllUsersRequest
    {
        /// <summary>
        /// Búsqueda general en nombre, apellido y email
        /// </summary>
        public string? Search { get; set; }

        /// <summary>
        /// Campo por el cual ordenar los resultados
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Indica si el ordenamiento es descendente
        /// </summary>
        public bool? IsDescending { get; set; }

        /// <summary>
        /// Número de página (por defecto: 1)
        /// </summary>
        [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor a 0")]
        public int? Page { get; set; } = 1;

        /// <summary>
        /// Tamaño de página (por defecto: 10, máximo: 100)
        /// </summary>
        [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100")]
        public int? PageSize { get; set; } = 10;

        /// <summary>
        /// Filtrar por nombre
        /// </summary>
        public string? FirstName { get; set; }

        /// <summary>
        /// Filtrar por apellido
        /// </summary>
        public string? LastName { get; set; }

        /// <summary>
        /// Filtrar por email
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Filtrar por número de teléfono
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Filtrar por estado activo
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Filtrar por verificación de email
        /// </summary>
        public bool? EmailVerified { get; set; }

        /// <summary>
        /// Filtrar por ID de rol
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// Filtrar por fecha de creación desde
        /// </summary>
        public DateTime? CreatedFrom { get; set; }

        /// <summary>
        /// Filtrar por fecha de creación hasta
        /// </summary>
        public DateTime? CreatedTo { get; set; }

        /// <summary>
        /// Filtrar por último login desde
        /// </summary>
        public DateTime? LastLoginFrom { get; set; }

        /// <summary>
        /// Filtrar por último login hasta
        /// </summary>
        public DateTime? LastLoginTo { get; set; }
    }
}
