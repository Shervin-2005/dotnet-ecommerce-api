using Application.Interfaces.Common;
using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces.Advertisement;

public interface IAdvertisementRepository : IGenericRepository<Domain.Entities.Advertisement>
{
    Task<IReadOnlyList<Domain.Entities.Advertisement>> GetByPlacementAsync(AdvertisementPlacement placement, CancellationToken cancellationToken = default);

    Task<int> CountByPlacementAsync(AdvertisementPlacement placement, CancellationToken cancellationToken = default);
}