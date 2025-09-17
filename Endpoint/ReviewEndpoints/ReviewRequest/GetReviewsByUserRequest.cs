using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.ReviewEndpoints.ReviewRequest
{
    public class GetReviewsByUserRequest
    {
        [Required(ErrorMessage = "El ID del usuario es requerido")]
        public int UserId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool OnlyApproved { get; set; } = true;
        public bool OnlyPublic { get; set; } = true;
    }
}
