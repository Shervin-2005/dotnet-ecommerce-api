using Application.Interfaces.Payment;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Payment;

public class PaymentRepository : GenericRepository<Domain.Entities.Payment>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Domain.Entities.Payment>> GetByOrderIdAsync(int orderId) =>
        await _dbSet
            .Where(p => p.OrderId == orderId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
}