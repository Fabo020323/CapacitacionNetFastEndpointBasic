using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.ReviewEndpoints.ReviewRequest
{
    public class CreateReviewRequest
    {
        [Required(ErrorMessage = "El ID del servicio es requerido")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "La calificación es requerida")]
        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5 estrellas")]
        public int Rating { get; set; }

        [MaxLength(2000, ErrorMessage = "El comentario no puede exceder 2000 caracteres")]
        public string? Comment { get; set; }

        [Range(1, 5, ErrorMessage = "La calificación de calidad debe estar entre 1 y 5")]
        public int? QualityRating { get; set; }

        [Range(1, 5, ErrorMessage = "La calificación de relación calidad-precio debe estar entre 1 y 5")]
        public int? ValueForMoneyRating { get; set; }

        [Range(1, 5, ErrorMessage = "La calificación de servicio debe estar entre 1 y 5")]
        public int? ServiceRating { get; set; }

        [Range(1, 5, ErrorMessage = "La calificación de ubicación debe estar entre 1 y 5")]
        public int? LocationRating { get; set; }

        public bool IsPublic { get; set; } = true;

        [MaxLength(255, ErrorMessage = "El título no puede exceder 255 caracteres")]
        public string? Title { get; set; }

        public bool IsVerifiedPurchase { get; set; } = false;
    }
}
