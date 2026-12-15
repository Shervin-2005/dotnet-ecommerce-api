using Application.DTOs.Footer;
using Application.Interfaces.Footer;
using Application.Interfaces.Common;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class FooterSettingsService : IFooterSettingsService
{
    private const int SettingsId = 1;

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FooterSettingsService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<FooterSettingsDto?> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.FooterSettings.GetSettingsAsync(cancellationToken);

        return settings == null ? null : _mapper.Map<FooterSettingsDto>(settings);
    }

    public async Task UpdateSettingsAsync(UpdateFooterSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.FooterSettings.GetByIdAsync(SettingsId);

        if (settings == null)
        {
            settings = _mapper.Map<FooterSettings>(dto);

            settings.Id = SettingsId;
            settings.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.FooterSettings.AddAsync(settings);
        }
        else
        {
            _mapper.Map(dto, settings);

            settings.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.FooterSettings.Update(settings);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}