using Application.DTOs.Common;
using Application.DTOs.OfferCode;
using Application.Interfaces.Common;
using Application.Interfaces.OfferCode;
using AutoMapper;

namespace Application.Services;

public class OfferCodeSearchService : IOfferCodeSearchService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OfferCodeSearchService(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<OfferCodeDto>> SearchAsync(
        OfferCodeSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.OfferCodeSearches
            .SearchAsync(request, cancellationToken);

        var offerCodes = _mapper.Map<List<OfferCodeDto>>(result.Items);

        return new PagedResult<OfferCodeDto>
        {
            Items = offerCodes,
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }
}