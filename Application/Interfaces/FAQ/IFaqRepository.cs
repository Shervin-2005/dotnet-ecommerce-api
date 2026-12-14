using Application.DTOs.Common;
using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.FAQ;

public interface IFaqRepository : IGenericRepository<Domain.Entities.Faq>
{
    Task<PagedResult<Domain.Entities.Faq>> GetAllWithCategoryAsync(PaginationRequest request, bool activeOnly = false, int? categoryId = null, CancellationToken cancellationToken = default);
    Task<Faq?> GetByIdWithCategoryAsync(int id, CancellationToken cancellationToken = default);
}