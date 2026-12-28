using Application.Interfaces.Common;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.UserAndAuth;

public interface IEmailOtpVerificationRepository : IGenericRepository<EmailOtpVerification>
{
    Task<EmailOtpVerification?> GetLatestAsync(
        int userId,
        string email,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default);
    
    Task<List<EmailOtpVerification>> GetByUserAndPurposeAsync(
        int userId,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default);
    
    Task<List<EmailOtpVerification>> GetOlderThanAsync(
        DateTime dateTime,
        CancellationToken cancellationToken = default);
}