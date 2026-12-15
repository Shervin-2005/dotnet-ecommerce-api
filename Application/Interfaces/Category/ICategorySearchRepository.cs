using Application.DTOs.Category;
using Application.DTOs.Common;

namespace Application.Interfaces.Category;

public interface ICategorySearchRepository
{
    Task<PagedResult<Domain.Entities.Category>> SearchAsync(
        CategorySearchRequest request,
        CancellationToken cancellationToken = default);
}