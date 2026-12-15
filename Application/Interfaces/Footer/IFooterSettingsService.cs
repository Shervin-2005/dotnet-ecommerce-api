using Application.DTOs.Footer;

namespace Application.Interfaces.Footer;

public interface IFooterSettingsService
{
    Task<FooterSettingsDto?> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task UpdateSettingsAsync(UpdateFooterSettingsDto dto, CancellationToken cancellationToken = default);
}