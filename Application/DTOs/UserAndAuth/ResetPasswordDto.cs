namespace Application.DTOs.UserAndAuth;

public class ResetPasswordDto
{
    public string PhoneNumber { get; set; } = null!;
    public string Otp { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}