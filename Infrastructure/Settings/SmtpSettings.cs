using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Settings;

public class SmtpSettings
{
    [Required]
    public string Host { get; set; } = null!;

    [Range(1, 65535)]
    public int Port { get; set; }

    [Required]
    public string SenderName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string SenderEmail { get; set; } = null!;

    [Required]
    public string Username { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}