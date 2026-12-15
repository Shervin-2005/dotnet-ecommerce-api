using Application.Interfaces.Footer;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Footer;

public class FooterSettingsRepository : GenericRepository<FooterSettings>, IFooterSettingsRepository
{
    private readonly AppDbContext _context;

    public FooterSettingsRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<FooterSettings?> GetSettingsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.FooterSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
    }
}