using Application.DTOs.Brand;
using Application.DTOs.Common;
using Application.Interfaces.Brand;
using Application.Interfaces.Common;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IImageStorageService _imageStorageService;
        private readonly ILogger<BrandService> _logger;

        public BrandService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IImageStorageService imageStorageService,
            ILogger<BrandService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }

        public async Task<BrandDto> CreateAsync(CreateBrandDto dto)
        {
            string? uploadedImageUrl = null;
            var brandSaved = false;

            try
            {
                var brandGroup = await _unitOfWork.BrandGroups.GetByIdAsync(dto.BrandGroupId);

                if (brandGroup is null)
                    throw new NotFoundException("Brand group not found.");

                var brand = _mapper.Map<Brand>(dto);

                var extension = Path.GetExtension(dto.ImageName);
                var imageName = $"main-{Guid.NewGuid():N}{extension}";

                var folderId = Guid.NewGuid();
                brand.ImageFolderId = folderId;

                uploadedImageUrl = await _imageStorageService.UploadAsync(
                    dto.Image,
                    $"Brands/{folderId}/images",
                    imageName,
                    dto.ContentType);

                brand.MainImageUrl = uploadedImageUrl;

                await _unitOfWork.Brands.AddAsync(brand);

                await _unitOfWork.SaveChangesAsync();

                brandSaved = true;

                return _mapper.Map<BrandDto>(brand);
            }
            catch
            {
                if (!brandSaved && !string.IsNullOrWhiteSpace(uploadedImageUrl))
                {
                    await TryDeleteImageAsync(uploadedImageUrl);
                }

                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);

            if (brand is null)
                return false;

            var imageUrl = brand.MainImageUrl;

            _unitOfWork.Brands.Delete(brand);

            await _unitOfWork.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                await TryDeleteImageAsync(imageUrl);
            }

            return true;
        }

        public async Task<PagedResult<BrandDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _unitOfWork.Brands.GetAllPagedAsync(request, cancellationToken);

            var brandDtos = _mapper.Map<List<BrandDto>>(result.Items);

            return new PagedResult<BrandDto>
            {
                Items = brandDtos,
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<BrandDto?> GetByIdAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);

            return brand is null ? null : _mapper.Map<BrandDto>(brand);
        }

        public async Task<bool> UpdateAsync(int id, UpdateBrandDto dto)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);

            if (brand is null)
                return false;

            if (dto.BrandGroupId.HasValue)
            {
                var brandGroup = await _unitOfWork.BrandGroups.GetByIdAsync(dto.BrandGroupId.Value);

                if (brandGroup is null)
                    throw new NotFoundException("Brand group not found.");

                brand.BrandGroupId = dto.BrandGroupId.Value;
            }

            var oldImageUrl = brand.MainImageUrl;

            string? newImageUrl = null;
            var databaseSaved = false;

            try
            {
                brand.BrandName = dto.BrandName;

                if (dto.Image is not null)
                {
                    var extension = Path.GetExtension(dto.ImageName);
                    var imageName = $"main-{Guid.NewGuid():N}{extension}";

                    newImageUrl = await _imageStorageService.UploadAsync(
                        dto.Image,
                        $"Brands/{brand.ImageFolderId}/images",
                        imageName,
                        dto.ContentType!);

                    brand.MainImageUrl = newImageUrl;
                }

                _unitOfWork.Brands.Update(brand);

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

        private async Task TryDeleteImageAsync(string imageUrl)
        {
            try
            {
                await _imageStorageService.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete brand image from storage. ImageUrl: {ImageUrl}", imageUrl);
            }
        }
    }
}