namespace Suntravel.Endpoint.ReviewEndpoints.ReviewResponse
{
    public class CreateReviewResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int ReviewId { get; set; }
        public int ServiceId { get; set; }
        public int UserId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public double AverageRating { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
