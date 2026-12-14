using Application.Interfaces.FAQ;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.FAQ;

public class FaqCategoryRepository: GenericRepository<FaqCategory>, IFaqCategoryRepository
{
    private readonly AppDbContext _context;

    public FaqCategoryRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FaqCategory>> GetAllOrderedAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.FaqCategories.AsNoTracking();

        if (activeOnly)
            query = query.Where(x => x.IsActive);

        return await query
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasFaqsAsync(int categoryId)
    {
        return await _context.Faqs.AnyAsync(x => x.CategoryId == categoryId);
    }
}