using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Suntravel.Data.Models.Users;

namespace Suntravel.Data.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Service")]
        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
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

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        [Required]
        public bool IsPublic { get; set; } = true;

        [Required]
        public bool IsApproved { get; set; } = false;

        [MaxLength(255, ErrorMessage = "El título no puede exceder 255 caracteres")]
        public string? Title { get; set; }

        [Required]
        public bool IsVerifiedPurchase { get; set; } = false;

        // Propiedades calculadas
        public double AverageRating => CalculateAverageRating();

        private double CalculateAverageRating()
        {
            var ratings = new List<int> { Rating };
            
            if (QualityRating.HasValue) ratings.Add(QualityRating.Value);
            if (ValueForMoneyRating.HasValue) ratings.Add(ValueForMoneyRating.Value);
            if (ServiceRating.HasValue) ratings.Add(ServiceRating.Value);
            if (LocationRating.HasValue) ratings.Add(LocationRating.Value);

            return ratings.Average();
        }
    }
}
