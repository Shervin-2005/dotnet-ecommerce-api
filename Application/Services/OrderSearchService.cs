using Application.DTOs.Common;
using Application.DTOs.Order;
using Application.Interfaces.Common;
using Application.Interfaces.Order;
using AutoMapper;

namespace Application.Services;

public class OrderSearchService : IOrderSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<OrderDto>> SearchAsync(OrderSearchRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.OrderSearches.SearchAsync(request, cancellationToken);

        var orderDtos = _mapper.Map<List<OrderDto>>(result.Items);

        return new PagedResult<OrderDto>
        {
            Items = orderDtos,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}