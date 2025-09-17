using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.ReviewEndpoints.ReviewRequest
{
    public class GetReviewByIdRequest
    {
        [Required(ErrorMessage = "El ID de la reseña es requerido")]
        public int Id { get; set; }
    }
}
