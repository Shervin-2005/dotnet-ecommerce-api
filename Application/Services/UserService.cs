using Application.DTOs.Common;
using Application.DTOs.UserAndAuth;
using Application.Interfaces.Common;
using Application.Interfaces.UserAndAuth;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IOtpService _otpService;
        private readonly IImageStorageService _imageStorageService;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IImageStorageService imageStorageService,
            IOtpService otpService,
            ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _imageStorageService = imageStorageService;
            _otpService = otpService;
            _logger = logger;
        }

        public async Task<UserDto?> GetByIdAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            return user is null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<bool> SoftDeleteAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user is null)
                return false;

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);

            await _unitOfWork.RefreshTokens.RevokeAllForUserAsync(userId);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<PagedResult<UserDto>> GetAllDeletedUsersAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _unitOfWork.Users.GetAllDeletedUsersPagedAsync(request, cancellationToken);

            return new PagedResult<UserDto>
            {
                Items = _mapper.Map<List<UserDto>>(result.Items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<PagedResult<UserDto>> GetAllActiveUsersAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _unitOfWork.Users.GetAllActiveUsersPagedAsync(request, cancellationToken);

            return new PagedResult<UserDto>
            {
                Items = _mapper.Map<List<UserDto>>(result.Items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<PagedResult<UserDto>> GetAllUsersAsync(PaginationRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _unitOfWork.Users.GetAllUsersPagedAsync(request, cancellationToken);

            return new PagedResult<UserDto>
            {
                Items = _mapper.Map<List<UserDto>>(result.Items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<bool> RestoreUserAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetDeletedUserByIdAsync(userId);

            if (user is null)
                return false;

            user.IsDeleted = false;
            user.DeletedAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateProfileAsync(int userId, UpdateUserDto dto)
        {
            string? uploadedProfileUrl = null;
            string? oldProfileUrl = null;
            var databaseSaved = false;

            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(userId);

                if (user is null)
                    return false;

                oldProfileUrl = user.ProfileUrl;

                if (dto.Image is not null)
                {
                    var extension = Path.GetExtension(dto.ImageName);
                    var imageName = $"profile-{Guid.NewGuid():N}{extension}";

                    uploadedProfileUrl = await _imageStorageService.UploadAsync(
                        dto.Image,
                        $"User/{user.ImageFolderId}/images",
                        imageName,
                        dto.ContentType!);

                    user.ProfileUrl = uploadedProfileUrl;
                }

                if (dto.FirstName is not null)
                    user.FirstName = dto.FirstName;

                if (dto.LastName is not null)
                    user.LastName = dto.LastName;

                user.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                databaseSaved = true;

                if (!string.IsNullOrEmpty(uploadedProfileUrl) &&
                    !string.IsNullOrEmpty(oldProfileUrl) &&
                    !string.Equals(oldProfileUrl, uploadedProfileUrl, StringComparison.OrdinalIgnoreCase))
                {
                    await TryDeleteImageAsync(oldProfileUrl);
                }

                return true;
            }
            catch
            {
                if (!databaseSaved && !string.IsNullOrEmpty(uploadedProfileUrl))
                {
                    await TryDeleteImageAsync(uploadedProfileUrl);
                }

                throw;
            }
        }

        private async Task TryDeleteImageAsync(string imageUrl)
        {
            try
            {
                await _imageStorageService.DeleteAsync(imageUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete user profile image: {ImageUrl}", imageUrl);
            }
        }
    }
}