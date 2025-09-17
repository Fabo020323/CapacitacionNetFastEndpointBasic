using System.ComponentModel.DataAnnotations;

namespace Suntravel.Endpoint.DestinationEndpoints.DestinationRequest
{
    public class RemoveAtractionFromDestinationRequest
    {
        [Required(ErrorMessage = "El ID del destino es requerido")]
        public int DestinationId { get; set; }

        [Required(ErrorMessage = "El ID de la atracción es requerido")]
        public int AtractionId { get; set; }
    }
}
