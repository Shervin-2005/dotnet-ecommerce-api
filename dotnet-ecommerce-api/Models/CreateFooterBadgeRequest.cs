namespace dotnet_ecommerce_api.Models;

public class CreateFooterBadgeRequest
{
    public string Title { get; set; } = null!;
    public string AltText { get; set; } = null!;
    public string? TargetUrl { get; set; }
    public int DisplayOrder { get; set; }
    public IFormFile File { get; set; } = null!;
}