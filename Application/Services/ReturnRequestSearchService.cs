using Application.DTOs.Common;
using Application.DTOs.ReturnRequest;
using Application.Interfaces.Common;
using Application.Interfaces.ReturnRequest;
using AutoMapper;

namespace Application.Services;

public class ReturnRequestSearchService : IReturnRequestSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReturnRequestSearchService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ReturnRequestDto>> SearchAsync(
        ReturnRequestSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.ReturnRequestSearches
            .SearchAsync(request, cancellationToken);

        var items = _mapper.Map<List<ReturnRequestDto>>(result.Items);

        return new PagedResult<ReturnRequestDto>
        {
            Items = items,
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }
}