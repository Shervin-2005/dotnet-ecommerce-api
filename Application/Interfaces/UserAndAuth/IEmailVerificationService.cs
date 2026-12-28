using Application.DTOs.UserAndAuth;

namespace Application.Interfaces.UserAndAuth;

public interface IEmailVerificationService
{
    Task RequestVerificationAsync(int userId, RequestEmailVerificationDto dto, CancellationToken cancellationToken = default);
    Task VerifyEmailAsync(int userId, VerifyEmailDto dto, CancellationToken cancellationToken = default);
    Task DeleteExpiredOtpsAsync();
}