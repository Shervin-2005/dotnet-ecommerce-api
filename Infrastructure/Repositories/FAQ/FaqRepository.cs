using Application.DTOs.Common;
using Application.Interfaces.FAQ;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.FAQ;
    
public class FaqRepository : GenericRepository<Faq>, IFaqRepository

{
    private readonly AppDbContext _context;
    
    public FaqRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    
    public async Task<PagedResult<Domain.Entities.Faq>> GetAllWithCategoryAsync(
        PaginationRequest request,
        bool activeOnly = false,
        int? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Faqs.AsNoTracking();

        if (activeOnly)
            query = query.Where(x => x.IsActive && x.Category.IsActive);

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (int)Math.Min(
            ((long)request.Page - 1) * request.PageSize,
            int.MaxValue);

        var pageIds = await query
            .OrderBy(x => x.Category.DisplayOrder)
            .ThenBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .Skip(skip)
            .Take(request.PageSize)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var faqs = await _context.Faqs
            .AsNoTracking()
            .Where(x => pageIds.Contains(x.Id))
            .Include(x => x.Category)
            .ToListAsync(cancellationToken);

        var positions = pageIds
            .Select((id, index) => new { id, index })
            .ToDictionary(x => x.id, x => x.index);

        var orderedFAQs = faqs
            .OrderBy(x => positions[x.Id])
            .ToList();

        return new PagedResult<Domain.Entities.Faq>
        {
            Items = orderedFAQs,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Faq?> GetByIdWithCategoryAsync(int id, CancellationToken cancellationToken = default)
    { 
        return await _context.Faqs
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
        
}
