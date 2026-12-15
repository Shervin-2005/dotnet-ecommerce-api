using Application.DTOs.Category;
using Application.DTOs.Common;
using Application.Interfaces.Category;
using Application.Interfaces.Common;
using AutoMapper;

namespace Application.Services;

public class CategorySearchService : ICategorySearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategorySearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<CategoryDto>> SearchAsync(CategorySearchRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.CategorySearches.SearchAsync(request, cancellationToken);

        return new PagedResult<CategoryDto>
        {
            Items = _mapper.Map<IReadOnlyList<CategoryDto>>(result.Items),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}