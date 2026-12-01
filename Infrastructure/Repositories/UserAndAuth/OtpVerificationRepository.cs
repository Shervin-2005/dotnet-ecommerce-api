using Application.Interfaces.UserAndAuth;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.UserAndAuth
{
    public class OtpVerificationRepository : GenericRepository<OtpVerification>, IOtpVerificationRepository
    {
        public OtpVerificationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<OtpVerification?> GetLatestAsync(string phoneNumber) =>
            await _dbSet
                .Where(o => o.PhoneNumber == phoneNumber)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        
        public async Task<List<OtpVerification>> GetOlderThanAsync(DateTime date)
        {
            return await _dbSet
                .Where(x => x.CreatedAt < date)
                .ToListAsync();
        }
    }
}
