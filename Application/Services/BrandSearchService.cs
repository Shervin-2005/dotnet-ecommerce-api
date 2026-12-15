using Application.DTOs.Brand;
using Application.DTOs.Common;
using Application.Interfaces.Brand;
using Application.Interfaces.Common;
using Application.Interfaces.SearchTerm;
using AutoMapper;

namespace Application.Services;

public class BrandSearchService : IBrandSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public BrandSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<BrandDto>> SearchAsync(BrandSearchRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.BrandSearches.SearchAsync(request, cancellationToken);

        return new PagedResult<BrandDto>
        {
            Items = _mapper.Map<IReadOnlyList<BrandDto>>(result.Items),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}