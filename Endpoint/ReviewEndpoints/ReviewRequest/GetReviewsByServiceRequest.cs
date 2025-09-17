using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.ReviewEndpoints.ReviewRequest
{
    public class GetReviewsByServiceRequest
    {
        [Required(ErrorMessage = "El ID del servicio es requerido")]
        public int ServiceId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool OnlyApproved { get; set; } = true;
        public bool OnlyPublic { get; set; } = true;
    }
}
