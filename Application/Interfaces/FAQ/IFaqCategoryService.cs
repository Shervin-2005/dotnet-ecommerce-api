using Application.DTOs.FAQ;

namespace Application.Interfaces.FAQ;

public interface IFaqCategoryService
{
    Task<FaqCategoryDto> CreateAsync(CreateFaqCategoryDto dto);

    Task<FaqCategoryDto> UpdateAsync(int id, UpdateFaqCategoryDto dto);

    Task DeleteAsync(int id);

    Task<FaqCategoryDto> GetByIdAsync(int id);

    Task<IReadOnlyList<FaqCategoryDto>> GetAllAsync(bool activeOnly = false);
}