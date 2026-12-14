using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.FAQ;

public interface IFaqCategoryRepository : IGenericRepository<Domain.Entities.FaqCategory>
{
    Task<IReadOnlyList<FaqCategory>> GetAllOrderedAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<bool> HasFaqsAsync(int categoryId);
}