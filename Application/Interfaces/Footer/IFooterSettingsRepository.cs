using Application.Interfaces.Common;
using Domain.Entities;

namespace Application.Interfaces.Footer;

public interface IFooterSettingsRepository : IGenericRepository<FooterSettings>
{
    Task<FooterSettings?> GetSettingsAsync(CancellationToken cancellationToken = default);
}