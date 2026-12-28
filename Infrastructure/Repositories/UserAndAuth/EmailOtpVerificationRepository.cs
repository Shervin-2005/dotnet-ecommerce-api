using Application.Interfaces.UserAndAuth;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.UserAndAuth;

public class EmailOtpVerificationRepository
    : GenericRepository<EmailOtpVerification>, IEmailOtpVerificationRepository
{
    public EmailOtpVerificationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<EmailOtpVerification?> GetLatestAsync(
        int userId,
        string email,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x =>
                x.UserId == userId &&
                x.Email == email &&
                x.Purpose == purpose)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
    
    public async Task<List<EmailOtpVerification>> GetByUserAndPurposeAsync(
        int userId,
        OtpPurpose purpose,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.UserId == userId && x.Purpose == purpose)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EmailOtpVerification>> GetOlderThanAsync(
        DateTime dateTime,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(x => x.CreatedAt < dateTime)
            .ToListAsync(cancellationToken);
    }
}