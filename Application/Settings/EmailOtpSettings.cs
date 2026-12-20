using System.ComponentModel.DataAnnotations;

namespace Application.Settings;

public class EmailOtpSettings
{
    [Required]
    [MinLength(32)]
    public string HmacKey { get; set; } = null!;

    [Range(1, 10)]
    public int ExpirationMinutes { get; set; } = 2;

    [Range(30, 300)]
    public int ResendCooldownSeconds { get; set; } = 120;

    [Range(1, 10)]
    public int MaxFailedAttempts { get; set; } = 5;
}
