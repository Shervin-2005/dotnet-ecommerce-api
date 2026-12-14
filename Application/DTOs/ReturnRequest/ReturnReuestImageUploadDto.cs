namespace Application.DTOs.ReturnRequest;

public class ReturnReuestImageUploadDto
{
    public Stream Image { get; set; } = null!;
    public string ImageName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}