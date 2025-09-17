namespace Suntravel.Endpoint.DestinationEndpoints.DestinationResponse
{
    public class RemoveAtractionFromDestinationResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int DestinationId { get; set; }
        public int AtractionId { get; set; }
        public string DestinationName { get; set; } = string.Empty;
        public string AtractionName { get; set; } = string.Empty;
    }
}
