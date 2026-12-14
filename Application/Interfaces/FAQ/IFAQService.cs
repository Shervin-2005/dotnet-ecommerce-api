using Application.DTOs.Common;
using Application.DTOs.FAQ;

namespace Application.Interfaces.FAQ;

public interface IFaqService
{
    Task<FaqDto> CreateAsync(CreateFaqDto dto);

    Task<FaqDto> UpdateAsync(int id, UpdateFaqDto dto);

    Task DeleteAsync(int id);

    Task<FaqDto> GetByIdAsync(int id);

    Task<PagedResult<FaqDto>> GetAllAsync(
        PaginationRequest request,
        bool activeOnly = false,
        int? categoryId = null,
        CancellationToken cancellationToken = default);
}