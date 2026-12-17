using Application.DTOs.Common;
using Application.DTOs.Product;
using Application.Interfaces.Common;
using Application.Interfaces.Product;
using AutoMapper;

namespace Application.Services;

public class ProductTagSearchService : IProductTagSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductTagSearchService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductTagDto>> SearchAsync(
        ProductTagSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ProductTagSearches
            .SearchAsync(request, cancellationToken);

        var tags = _mapper.Map<List<ProductTagDto>>(result.Items);

        return new PagedResult<ProductTagDto>
        {
            Items = tags,
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }
}