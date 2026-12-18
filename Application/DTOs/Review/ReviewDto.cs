namespace Application.DTOs.Review
{
    public class ReviewDto
    {
        public int ProductReviewId { get; set; }
        public int ProductId { get; set; }
        public string ReviewerName { get; set; } = null!;
        public int? Rating { get; set; }
        public string Comment { get; set; } = null!;
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public bool? CurrentUserReaction { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }   
}