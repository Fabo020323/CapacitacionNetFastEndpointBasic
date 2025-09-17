using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.ReviewEndpoints.ReviewRequest
{
    public class GetAllReviewsRequest
  {
        /// <summary>
        /// Número de página (opcional, por defecto: 1)
        /// </summary>
        public int? Page { get; set; }
        
        /// <summary>
        /// Tamaño de página (opcional, por defecto: 10)
        /// </summary>
        public int? PageSize { get; set; }
        
        /// <summary>
        /// Solo reseñas aprobadas (opcional, por defecto: true)
        /// </summary>
        public bool? OnlyApproved { get; set; }
        
        /// <summary>
        /// Solo reseñas públicas (opcional, por defecto: true)
        /// </summary>
        public bool? OnlyPublic { get; set; }
        
        /// <summary>
        /// Filtrar por ID de servicio (opcional)
        /// </summary>
        public int? ServiceId { get; set; }
        
        /// <summary>
        /// Filtrar por ID de usuario (opcional)
        /// </summary>
        public int? UserId { get; set; }
        
        /// <summary>
        /// Calificación mínima (opcional, rango: 1-5)
        /// </summary>
        public int? MinRating { get; set; }
        
        /// <summary>
        /// Calificación máxima (opcional, rango: 1-5)
        /// </summary>
        public int? MaxRating { get; set; }
    }
}
