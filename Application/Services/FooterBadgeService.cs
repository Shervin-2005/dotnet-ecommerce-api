using Application.DTOs.Common;
using Application.DTOs.Footer;
using Application.Interfaces.Common;
using Application.Interfaces.Footer;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class FooterBadgeService : IFooterBadgeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IImageStorageService _imageStorageService;

    public FooterBadgeService(IUnitOfWork unitOfWork, IMapper mapper, IImageStorageService imageStorageService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _imageStorageService = imageStorageService;
    }

    public async Task<IEnumerable<FooterBadgeDto>> GetActiveBadgesAsync(CancellationToken cancellationToken = default)
    {
        var badges = await _unitOfWork.FooterBadges.GetActiveBadgesAsync(cancellationToken);

        return _mapper.Map<IEnumerable<FooterBadgeDto>>(badges);
    }
    
    public async Task<PagedResult<FooterBadgeDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.FooterBadges.GetAllPagedAsync(request, cancellationToken);

        return new PagedResult<FooterBadgeDto>
        {
            Items = _mapper.Map<List<FooterBadgeDto>>(result.Items),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<FooterBadgeDto?> GetByIdAsync(int id)
    {
        var badge = await _unitOfWork.FooterBadges.GetByIdAsync(id);

        return badge is null ? null : _mapper.Map<FooterBadgeDto>(badge);
    }

    public async Task<int> CreateAsync(CreateFooterBadgeDto dto)
    {
        string? imageUrl = null;

        try
        {
            var badge = _mapper.Map<FooterBadge>(dto);

            badge.ImageFolderId = Guid.NewGuid();
            badge.IsActive = true;
            badge.CreatedAt = DateTime.UtcNow;

            var extension = Path.GetExtension(dto.ImageName);
            var imageName = $"main{extension}";

            imageUrl = await _imageStorageService.UploadAsync(
                dto.Image,
                $"FooterBadges/{badge.ImageFolderId}/images",
                imageName,
                dto.ContentType);

            badge.ImageUrl = imageUrl;

            await _unitOfWork.FooterBadges.AddAsync(badge);
            await _unitOfWork.SaveChangesAsync();

            return badge.Id;
        }
        catch
        {
            if (!string.IsNullOrEmpty(imageUrl))
                await _imageStorageService.DeleteAsync(imageUrl);

            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateFooterBadgeDto dto)
    {
        var badge = await _unitOfWork.FooterBadges.GetByIdAsync(id);

        if (badge is null)
            return false;

        var oldImageUrl = badge.ImageUrl;
        string? newImageUrl = null;

        try
        {
            _mapper.Map(dto, badge);

            badge.UpdatedAt = DateTime.UtcNow;

            if (dto.Image is not null)
            {
                var extension = Path.GetExtension(dto.ImageName);
                var imageName = $"main{extension}";

                newImageUrl = await _imageStorageService.UploadAsync(
                    dto.Image,
                    $"FooterBadges/{badge.ImageFolderId}/images",
                    imageName,
                    dto.ContentType!);

                badge.ImageUrl = newImageUrl;
            }

            _unitOfWork.FooterBadges.Update(badge);

            await _unitOfWork.SaveChangesAsync();
        }
        catch
        {
            if (!string.IsNullOrEmpty(newImageUrl))
                await _imageStorageService.DeleteAsync(newImageUrl);

            throw;
        }

        if (newImageUrl is not null &&
            !string.Equals(oldImageUrl, newImageUrl, StringComparison.OrdinalIgnoreCase))
        {
            await _imageStorageService.DeleteAsync(oldImageUrl);
        }

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var badge = await _unitOfWork.FooterBadges.GetByIdAsync(id);

        if (badge is null)
            return false;

        var imageUrl = badge.ImageUrl;

        _unitOfWork.FooterBadges.Delete(badge);

        await _unitOfWork.SaveChangesAsync();

        await _imageStorageService.DeleteAsync(imageUrl);

        return true;
    }
}