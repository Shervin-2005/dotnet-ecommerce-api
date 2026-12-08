using Application.DTOs.Common;
using Application.DTOs.Product;
using Application.DTOs.SearchTerm;
using Application.Interfaces.Common;
using Application.Interfaces.SearchTerm;
using AutoMapper;

namespace Application.Services;

public class ProductSearchService : IProductSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> SearchAsync(ProductSearchRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ProductSearches.SearchAsync(request, cancellationToken);

        var productDtos = _mapper.Map<List<ProductDto>>(result.Items);

        var ratingSummaries =
            await _unitOfWork.Reviews.GetRatingSummariesAsync(
                result.Items.Select(p => p.ProductId));

        foreach (var productDto in productDtos)
        {
            if (ratingSummaries.TryGetValue(productDto.ProductId, out var summary))
            {
                productDto.AverageRating = Math.Round(summary.AverageRating, 1);

                productDto.ReviewCount = summary.Count;
            }
        }

        return new PagedResult<ProductDto>
        {
            Items = productDtos,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}