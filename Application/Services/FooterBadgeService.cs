using Application.DTOs.Common;
using Application.DTOs.Footer;
using Application.Interfaces.Common;
using Application.Interfaces.Footer;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class FooterBadgeService : IFooterBadgeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IImageStorageService _imageStorageService;
    private readonly ILogger<FooterBadgeService> _logger;

    public FooterBadgeService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IImageStorageService imageStorageService,
        ILogger<FooterBadgeService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _imageStorageService = imageStorageService;
        _logger = logger;
    }

    public async Task<IEnumerable<FooterBadgeDto>> GetActiveBadgesAsync(
        CancellationToken cancellationToken = default)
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
        string? uploadedImageUrl = null;
        var badgeSaved = false;

        try
        {
            var badge = _mapper.Map<FooterBadge>(dto);

            badge.ImageFolderId = Guid.NewGuid();
            badge.IsActive = true;
            badge.CreatedAt = DateTime.UtcNow;

            var extension = Path.GetExtension(dto.ImageName);
            var imageName = $"main-{Guid.NewGuid():N}{extension}";

            uploadedImageUrl = await _imageStorageService.UploadAsync(
                dto.Image,
                $"FooterBadges/{badge.ImageFolderId}/images",
                imageName,
                dto.ContentType);

            badge.ImageUrl = uploadedImageUrl;

            await _unitOfWork.FooterBadges.AddAsync(badge);

            await _unitOfWork.SaveChangesAsync();

            badgeSaved = true;

            return badge.Id;
        }
        catch
        {
            if (!badgeSaved && !string.IsNullOrWhiteSpace(uploadedImageUrl))
            {
                await TryDeleteImageAsync(uploadedImageUrl);
            }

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
        var databaseSaved = false;

        try
        {
            _mapper.Map(dto, badge);

            badge.UpdatedAt = DateTime.UtcNow;

            if (dto.Image is not null)
            {
                var extension = Path.GetExtension(dto.ImageName);
                var imageName = $"main-{Guid.NewGuid():N}{extension}";

                newImageUrl = await _imageStorageService.UploadAsync(
                    dto.Image,
                    $"FooterBadges/{badge.ImageFolderId}/images",
                    imageName,
                    dto.ContentType!);

                badge.ImageUrl = newImageUrl;
            }

            _unitOfWork.FooterBadges.Update(badge);

            await _unitOfWork.SaveChangesAsync();

            databaseSaved = true;
        }
        catch
        {
            if (!databaseSaved && !string.IsNullOrWhiteSpace(newImageUrl))
            {
                await TryDeleteImageAsync(newImageUrl);
            }

            throw;
        }

        // Delete the previous image only after the database has committed.
        if (!string.IsNullOrWhiteSpace(newImageUrl) &&
            !string.IsNullOrWhiteSpace(oldImageUrl) &&
            !string.Equals(oldImageUrl, newImageUrl, StringComparison.Ordinal))
        {
            await TryDeleteImageAsync(oldImageUrl);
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

        if (!string.IsNullOrWhiteSpace(imageUrl))
        {
            await TryDeleteImageAsync(imageUrl);
        }

        return true;
    }

    private async Task TryDeleteImageAsync(string imageUrl)
    {
        try
        {
            await _imageStorageService.DeleteAsync(imageUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete footer badge image from storage. ImageUrl: {ImageUrl}", imageUrl);
        }
    }
}