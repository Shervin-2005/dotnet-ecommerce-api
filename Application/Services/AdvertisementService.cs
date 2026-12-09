using Application.DTOs.Advertisement;
using Application.Interfaces.Advertisement;
using Application.Interfaces.Common;
using AutoMapper;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services;

public class AdvertisementService : IAdvertisementService
{
    private readonly IImageStorageService _imageStorageService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AdvertisementService(IUnitOfWork unitOfWork, IMapper mapper, IImageStorageService imageStorageService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _imageStorageService = imageStorageService;
    }

    public async Task<AdvertisementDto> CreateAsync(CreateAdvertisementDto dto)
    {
        var count = await _unitOfWork.Advertisements.CountByPlacementAsync(dto.Placement);

        if (count >= GetMaxCount(dto.Placement))
            throw new BadRequestException("The maximum number of advertisements for this placement has been reached.");

        string imageUrl = "";

        try
        {
            var advertisement = _mapper.Map<Domain.Entities.Advertisement>(dto);
            
            var extension = Path.GetExtension(dto.ImageName);
            var imageName = $"main{extension}";
            
            var folderId = Guid.NewGuid();
            advertisement.ImageFolderId = folderId;
            imageUrl = await _imageStorageService.UploadAsync(dto.Image, $"Advertisements/{folderId}/image",
                imageName, dto.ContentType);
            
            advertisement.ImageUrl = imageUrl;
            advertisement.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Advertisements.AddAsync(advertisement);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<AdvertisementDto>(advertisement);
        }
        catch (Exception)
        {
            if (!string.IsNullOrEmpty(imageUrl))
            {
                await _imageStorageService.DeleteAsync(imageUrl);
            }
            throw;
        }
    }

    public async Task<AdvertisementDto> UpdateAsync(int id, UpdateAdvertisementDto dto)
    {
        string? newImageUrl = null;

        var advertisement = await _unitOfWork.Advertisements.GetByIdAsync(id);

        if (advertisement is null)
            throw new NotFoundException("Advertisement not found.");

        if (advertisement.Placement != dto.Placement)
        {
            var count = await _unitOfWork.Advertisements.CountByPlacementAsync(dto.Placement);

            if (count >= GetMaxCount(dto.Placement))
                throw new BadRequestException("The maximum number of advertisements for this placement has been reached.");
            
        }

        var oldImageUrl = advertisement.ImageUrl;

        try
        {
            _mapper.Map(dto, advertisement);

            if (dto.Image is not null)
            {
                var extension = Path.GetExtension(dto.ImageName);
                var imageName = $"main{extension}";
                
                newImageUrl = await _imageStorageService.UploadAsync(dto.Image, $"Advertisements/{advertisement.ImageFolderId}/images", imageName, dto.ContentType!);

                advertisement.ImageUrl = newImageUrl;
            }

            advertisement.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Advertisements.Update(advertisement);

            await _unitOfWork.SaveChangesAsync();

            if (newImageUrl is not null && !string.IsNullOrEmpty(oldImageUrl) && !string.Equals(oldImageUrl, newImageUrl, StringComparison.OrdinalIgnoreCase))
            {
                await _imageStorageService.DeleteAsync(oldImageUrl);
            }

            return _mapper.Map<AdvertisementDto>(advertisement);
        }
        catch
        {
            if (newImageUrl is not null)
            {
                await _imageStorageService.DeleteAsync(newImageUrl);
            }

            throw;
        }
    }

public async Task DeleteAsync(int id)
{
    var advertisement = await _unitOfWork.Advertisements.GetByIdAsync(id);

    if (advertisement is null)
        throw new NotFoundException("Advertisement not found.");

    var imageUrl = advertisement.ImageUrl;

    await _imageStorageService.DeleteAsync(imageUrl);
    
    _unitOfWork.Advertisements.Delete(advertisement);

    await _unitOfWork.SaveChangesAsync();
}

    public async Task<IReadOnlyList<AdvertisementDto>> GetAllAsync()
    {
        var advertisements = await _unitOfWork.Advertisements.GetAllAsync();

        var orderedAdvertisements = advertisements
            .OrderBy(x => x.Placement)
            .ThenBy(x => x.DisplayOrder)
            .ToList();

        return _mapper.Map<List<AdvertisementDto>>(orderedAdvertisements);
    }

    public async Task<IReadOnlyList<AdvertisementDto>> GetByPlacementAsync(AdvertisementPlacement placement)
    {
        var advertisements = await _unitOfWork.Advertisements
            .GetByPlacementAsync(placement);

        return _mapper.Map<List<AdvertisementDto>>(advertisements);
    }

    public async Task<IReadOnlyList<AdvertisementDto>> GetPublicByPlacementAsync(
        AdvertisementPlacement placement)
    {
        var now = DateTime.UtcNow;

        var advertisements = await _unitOfWork.Advertisements.GetByPlacementAsync(placement);

        var activeAdvertisements = advertisements
            .Where(x =>
                x.IsActive &&
                (!x.StartsAt.HasValue || x.StartsAt.Value <= now) &&
                (!x.EndsAt.HasValue || x.EndsAt.Value > now))
            .ToList();

        return _mapper.Map<List<AdvertisementDto>>(activeAdvertisements);
    }

    private static int GetMaxCount(AdvertisementPlacement placement)
    {
        return placement switch
        {
            AdvertisementPlacement.AboveHeader => 1,
            AdvertisementPlacement.MainSlider => 20,
            AdvertisementPlacement.AfterAmazing => 4,
            AdvertisementPlacement.AfterNewestProducts => 4,
            AdvertisementPlacement.AfterBrandsSection => 4,
            AdvertisementPlacement.SearchMenu => 1,

            _ => throw new BadRequestException("Invalid advertisement placement.")
        };
    }
}