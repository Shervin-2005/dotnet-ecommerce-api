using Application.DTOs.Category;
using Application.DTOs.Common;

namespace Application.Interfaces.Category;

public interface ICategorySearchService
{
    Task<PagedResult<CategoryDto>> SearchAsync(CategorySearchRequest request, CancellationToken cancellationToken = default);
}