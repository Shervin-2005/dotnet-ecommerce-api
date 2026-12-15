using Application.DTOs.Common;
using Application.DTOs.Footer;
using Application.Interfaces.Common;
using Application.Interfaces.Footer;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class FooterSocialLinkService : IFooterSocialLinkService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FooterSocialLinkService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<FooterSocialLinkDto>> GetActiveSocialLinksAsync(CancellationToken cancellationToken = default)
    {
        var links = await _unitOfWork.FooterSocialLinks
            .GetActiveSocialLinksAsync(cancellationToken);

        return _mapper.Map<IEnumerable<FooterSocialLinkDto>>(links);
    }

    public async Task<PagedResult<FooterSocialLinkDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.FooterSocialLinks
            .GetAllPagedAsync(request, cancellationToken);

        return new PagedResult<FooterSocialLinkDto>
        {
            Items = _mapper.Map<List<FooterSocialLinkDto>>(result.Items),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<FooterSocialLinkDto?> GetByIdAsync(int id)
    {
        var link = await _unitOfWork.FooterSocialLinks.GetByIdAsync(id);

        return link is null ? null : _mapper.Map<FooterSocialLinkDto>(link);
    }

    public async Task<int> CreateAsync(CreateFooterSocialLinkDto dto)
    {
        var link = _mapper.Map<FooterSocialLink>(dto);

        link.IsActive = true;
        link.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.FooterSocialLinks.AddAsync(link);
        await _unitOfWork.SaveChangesAsync();

        return link.Id;
    }

    public async Task<bool> UpdateAsync(int id, UpdateFooterSocialLinkDto dto)
    {
        var link = await _unitOfWork.FooterSocialLinks.GetByIdAsync(id);

        if (link is null)
            return false;

        _mapper.Map(dto, link);

        link.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.FooterSocialLinks.Update(link);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var link = await _unitOfWork.FooterSocialLinks.GetByIdAsync(id);

        if (link is null)
            return false;

        _unitOfWork.FooterSocialLinks.Delete(link);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}