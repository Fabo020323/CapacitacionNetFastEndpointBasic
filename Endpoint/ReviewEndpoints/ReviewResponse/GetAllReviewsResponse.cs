namespace Suntravel.Endpoint.ReviewEndpoints.ReviewResponse
{
    public class GetAllReviewsResponse
    {
        public List<ReviewSummary> Reviews { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ReviewSummary
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int UserId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public int? QualityRating { get; set; }
        public int? ValueForMoneyRating { get; set; }
        public int? ServiceRating { get; set; }
        public int? LocationRating { get; set; }
        public double AverageRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsPublic { get; set; }
        public bool IsApproved { get; set; }
        public string? Title { get; set; }
        public bool IsVerifiedPurchase { get; set; }
    }
}
