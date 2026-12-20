using System.ComponentModel.DataAnnotations;

namespace Application.Settings;

public class ObservabilitySettings
{
    [Required]
    public string ServiceName { get; set; } = null!;

    [Required]
    [Url]
    public string OtlpEndpoint { get; set; } = null!;
}