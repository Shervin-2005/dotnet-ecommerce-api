using Application.DTOs.Category;
using Application.DTOs.Common;
using Application.Interfaces.Category;
using Application.Interfaces.Common;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IImageStorageService _imageStorageService;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(
            IUnitOfWork unitOfWork,
            IMapper mapper, 
            IImageStorageService imageStorageService,
            ILogger<CategoryService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _imageStorageService = imageStorageService;
            _logger = logger;
        }
        
        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            string? uploadedImageUrl = null;
            var categorySaved = false;

            try
            {
                await ValidateParentCategoryAsync(dto.ParentCategoryId);

                var category = _mapper.Map<Category>(dto);

                var extension = Path.GetExtension(dto.ImageName);
                var imageName = $"main-{Guid.NewGuid():N}{extension}";

                var folderId = Guid.NewGuid();

                category.ImageFolderId = folderId;

                uploadedImageUrl = await _imageStorageService.UploadAsync(
                    dto.Image,
                    $"Categories/{folderId}/images",
                    imageName,
                    dto.ContentType);

                category.MainImageUrl = uploadedImageUrl;

                await _unitOfWork.Categories.AddAsync(category);

                await _unitOfWork.SaveChangesAsync();

                categorySaved = true;

                return _mapper.Map<CategoryDto>(category);
            }
            catch
            {
                if (!categorySaved && !string.IsNullOrWhiteSpace(uploadedImageUrl))
                {
                    await TryDeleteImageAsync(uploadedImageUrl);
                }

                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return false;

            var imageUrl = category.MainImageUrl;

            _unitOfWork.Categories.Delete(category);

            await _unitOfWork.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                await TryDeleteImageAsync(imageUrl);
            }

            return true;
        }

        public async Task<PagedResult<CategoryDto>> GetAllAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _unitOfWork.Categories.GetAllPagedAsync(request, cancellationToken);

            var categoryDtos = _mapper.Map<List<CategoryDto>>(result.Items);

            return new PagedResult<CategoryDto>
            {
                Items = categoryDtos,
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<IEnumerable<CategoryTreeDto>> GetTreeAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            var categoryDtos = categories.ToDictionary(
                c => c.CategoryId,
                c => new CategoryTreeDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    MainImageUrl = c.MainImageUrl
                });

            var rootCategories = new List<CategoryTreeDto>();

            foreach (var category in categories)
            {
                var currentDto = categoryDtos[category.CategoryId];

                if (category.ParentCategoryId is null)
                {
                    rootCategories.Add(currentDto);
                }
                else if (categoryDtos.TryGetValue(category.ParentCategoryId.Value, out var parentDto))
                {
                    parentDto.SubCategories.Add(currentDto);
                }
            }

            return rootCategories;
        }
        
        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            return category is null ? null : _mapper.Map<CategoryDto>(category);
        }
        
        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
                return false;

            await ValidateParentCategoryAsync(dto.ParentCategoryId, id);

            var oldImageUrl = category.MainImageUrl;

            string? newImageUrl = null;
            var databaseSaved = false;

            try
            {
                category.CategoryName = dto.CategoryName;
                category.ParentCategoryId = dto.ParentCategoryId;

                if (dto.Image is not null)
                {
                    var extension = Path.GetExtension(dto.ImageName);
                    var imageName = $"main-{Guid.NewGuid():N}{extension}";

                    newImageUrl = await _imageStorageService.UploadAsync(
                        dto.Image,
                        $"Categories/{category.ImageFolderId}/images",
                        imageName,
                        dto.ContentType!);

                    category.MainImageUrl = newImageUrl;
                }

                _unitOfWork.Categories.Update(category);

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
                !string.Equals(
                    oldImageUrl,
                    newImageUrl,
                    StringComparison.Ordinal))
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
                _logger.LogError(
                    ex,
                    "Failed to delete category image from storage. ImageUrl: {ImageUrl}",
                    imageUrl);
            }
        }
        
        private async Task ValidateParentCategoryAsync(int? parentCategoryId)
        {
            if (parentCategoryId is null)
                return;

            var parent = await _unitOfWork.Categories.GetByIdAsync(parentCategoryId.Value);

            if (parent is null)
                throw new NotFoundException("Parent category not found.");
        }
        private async Task ValidateParentCategoryAsync(int? parentCategoryId, int categoryId)
        {
            if (parentCategoryId is null)
                return;

            var categories = await _unitOfWork.Categories.GetAllAsync();

            var categoryDictionary = categories.ToDictionary(c => c.CategoryId);

            if (!categoryDictionary.ContainsKey(parentCategoryId.Value))
                throw new NotFoundException("Parent category not found.");

            var currentParentId = parentCategoryId;

            while (currentParentId is not null)
            {
                if (currentParentId == categoryId)
                    throw new BadRequestException("A category cannot be moved under one of its descendants.");

                if (!categoryDictionary.TryGetValue(currentParentId.Value, out var parent))
                    break;

                currentParentId = parent.ParentCategoryId;
            }
        }
    }
}
