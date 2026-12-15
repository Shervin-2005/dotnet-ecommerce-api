namespace dotnet_ecommerce_api.Models;

public class UpdateFooterBadgeRequest
{
    public string Title { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
    public string? TargetUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public IFormFile? File { get; set; }
}