using Application.DTOs.Advertisement;
using Domain.Enums;

namespace Application.Interfaces.Advertisement;

public interface IAdvertisementService
{
    Task<AdvertisementDto> CreateAsync(CreateAdvertisementDto dto);
    Task<AdvertisementDto> UpdateAsync(int id, UpdateAdvertisementDto dto);
    Task DeleteAsync(int id);
    Task<IReadOnlyList<AdvertisementDto>> GetAllAsync();
    Task<IReadOnlyList<AdvertisementDto>> GetByPlacementAsync(AdvertisementPlacement placement);
    Task<IReadOnlyList<AdvertisementDto>> GetPublicByPlacementAsync(AdvertisementPlacement placement);
}