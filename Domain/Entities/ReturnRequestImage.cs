namespace Domain.Entities;

public class ReturnRequestImage
{
    public int Id { get; set; }
    public int ReturnRequestItemId { get; set; }
    public string ImageUrl { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public DateTime UploadedAt { get; set; }
    
    public ReturnRequestItem ReturnRequestItem { get; set; } = null!;

}