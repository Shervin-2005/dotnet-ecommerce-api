namespace Application.DTOs.Review;

public class CreateReviewDto
{
    public int? Rating { get; set; }
    public string Comment { get; set; } = null!;
}