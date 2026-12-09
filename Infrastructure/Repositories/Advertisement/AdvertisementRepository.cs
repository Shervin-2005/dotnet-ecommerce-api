using Application.Interfaces.Advertisement;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Advertisement;

public class AdvertisementRepository : GenericRepository<Domain.Entities.Advertisement>, IAdvertisementRepository
{

    public AdvertisementRepository(AppDbContext context) : base(context)
    {

    }

    public async Task<IReadOnlyList<Domain.Entities.Advertisement>> GetByPlacementAsync(AdvertisementPlacement placement, CancellationToken cancellationToken = default)
    {
        return await _context.Advertisements
            .AsNoTracking()
            .Where(x => x.Placement == placement)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByPlacementAsync(AdvertisementPlacement placement, CancellationToken cancellationToken = default)
    {
        return await _context.Advertisements
            .CountAsync(x => x.Placement == placement, cancellationToken);
    }
}