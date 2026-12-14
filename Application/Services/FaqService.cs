using Application.DTOs.Common;
using Application.DTOs.FAQ;
using Application.Interfaces.Common;
using Application.Interfaces.FAQ;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class FaqService : IFaqService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FaqService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FaqDto> CreateAsync(CreateFaqDto dto)
    {
        var category = await _unitOfWork.FaqCategories
            .GetByIdAsync(dto.CategoryId);

        if (category is null)
            throw new NotFoundException("FAQ category not found.");

        if (!category.IsActive)
            throw new BadRequestException(
                "Cannot add an FAQ to an inactive category.");

        var faq = _mapper.Map<Faq>(dto);

        faq.Category = category;

        await _unitOfWork.Faqs.AddAsync(faq);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<FaqDto>(faq);
    }

    public async Task<FaqDto> UpdateAsync(int id, UpdateFaqDto dto)
    {
        var faq = await _unitOfWork.Faqs.GetByIdWithCategoryAsync(id);

        if (faq is null)
            throw new NotFoundException("FAQ not found.");

        var category = await _unitOfWork.FaqCategories
            .GetByIdAsync(dto.CategoryId);

        if (category is null)
            throw new NotFoundException("FAQ category not found.");

        if (!category.IsActive)
            throw new BadRequestException(
                "Cannot assign an FAQ to an inactive category.");

        _mapper.Map(dto, faq);

        faq.Category = category;

        _unitOfWork.Faqs.Update(faq);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<FaqDto>(faq);
    }

    public async Task DeleteAsync(int id)
    {
        var faq = await _unitOfWork.Faqs.GetByIdAsync(id);

        if (faq is null)
            throw new NotFoundException("FAQ not found.");

        _unitOfWork.Faqs.Delete(faq);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<FaqDto> GetByIdAsync(int id)
    {
        var faq = await _unitOfWork.Faqs.GetByIdWithCategoryAsync(id);

        if (faq is null)
            throw new NotFoundException("FAQ not found.");

        return _mapper.Map<FaqDto>(faq);
    }

    public async Task<PagedResult<FaqDto>> GetAllAsync(
        PaginationRequest request,
        bool activeOnly = false,
        int? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.Faqs.GetAllWithCategoryAsync(
            request,
            activeOnly,
            categoryId,
            cancellationToken);

        var dtos = _mapper.Map<List<FaqDto>>(result.Items);

        return new PagedResult<FaqDto>
        {
            Items = dtos,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}