using Application.DTOs.FAQ;
using Application.Interfaces.Common;
using Application.Interfaces.FAQ;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class FaqCategoryService : IFaqCategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FaqCategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FaqCategoryDto> CreateAsync(CreateFaqCategoryDto dto)
    {
        var category = _mapper.Map<FaqCategory>(dto);

        await _unitOfWork.FaqCategories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<FaqCategoryDto>(category);
    }

    public async Task<FaqCategoryDto> UpdateAsync(
        int id,
        UpdateFaqCategoryDto dto)
    {
        var category = await _unitOfWork.FaqCategories.GetByIdAsync(id);

        if (category is null)
            throw new NotFoundException("FAQ category not found.");

        _mapper.Map(dto, category);

        _unitOfWork.FaqCategories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<FaqCategoryDto>(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _unitOfWork.FaqCategories.GetByIdAsync(id);

        if (category is null)
            throw new NotFoundException("FAQ category not found.");

        var hasFaqs = await _unitOfWork.FaqCategories.HasFaqsAsync(id);

        if (hasFaqs)
            throw new BadRequestException(
                "Cannot delete a category that contains FAQs.");

        _unitOfWork.FaqCategories.Delete(category);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<FaqCategoryDto> GetByIdAsync(int id)
    {
        var category = await _unitOfWork.FaqCategories.GetByIdAsync(id);

        if (category is null)
            throw new NotFoundException("FAQ category not found.");

        return _mapper.Map<FaqCategoryDto>(category);
    }

    public async Task<IReadOnlyList<FaqCategoryDto>> GetAllAsync(
        bool activeOnly = false)
    {
        var categories = await _unitOfWork.FaqCategories.GetAllOrderedAsync(
            activeOnly);

        return _mapper.Map<IReadOnlyList<FaqCategoryDto>>(categories);
    }
}