namespace Application.Interfaces.UserAndAuth;

public interface IEmailSenderService
{
    Task SendVerificationCodeAsync(string email, string code, CancellationToken cancellationToken = default);
}