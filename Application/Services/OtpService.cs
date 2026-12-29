using Application.Interfaces.Common;
using Application.Interfaces.UserAndAuth;
using Application.Settings;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Application.Services;

public class OtpService : IOtpService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISmsService _smsService;
    private readonly SmsOtpSettings _settings;

    public OtpService(IUnitOfWork unitOfWork, ISmsService smsService, IOptions<SmsOtpSettings> options)
    {
        _unitOfWork = unitOfWork;
        _smsService = smsService;
        _settings = options.Value;
    }

    public async Task IssueOtpAsync(string phoneNumber, OtpPurpose purpose)
    {
        var recent = await _unitOfWork.OtpVerifications.GetLatestAsync(phoneNumber);

        if (recent is not null &&
            DateTime.UtcNow - recent.CreatedAt <
            TimeSpan.FromSeconds(_settings.ResendCooldownSeconds) &&
            recent.Purpose == purpose)
        {
            throw new BadRequestException("Please wait before requesting another code.");
        }
        
        var code = RandomNumberGenerator.GetInt32(100000, 1_000_000).ToString();

        var otp = new OtpVerification
        {
            PhoneNumber = phoneNumber,
            Purpose = purpose,
            CodeHash = Hash(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes),
            IsUsed = false,
            FailedAttempts = 0
        };

        await _unitOfWork.OtpVerifications.AddAsync(otp);
        await _unitOfWork.SaveChangesAsync();

        await _smsService.SendAsync(phoneNumber, code);
    }

    public async Task<bool> ConsumeOtpAsync(string phoneNumber, string code)
    {
        var otp = await _unitOfWork.OtpVerifications.GetLatestAsync(phoneNumber);

        if (otp is null || otp.IsUsed || otp.ExpiresAt <= DateTime.UtcNow)
            return false;

        if (otp.FailedAttempts >= _settings.MaxFailedAttempts)
            return false;

        var providedHash = Hash(code);

        var storedHash = Convert.FromHexString(otp.CodeHash);
        var providedHashBytes = Convert.FromHexString(providedHash);

        if (!CryptographicOperations.FixedTimeEquals(storedHash, providedHashBytes))
        {
            otp.FailedAttempts++;

            if (otp.FailedAttempts >= _settings.MaxFailedAttempts)
                otp.IsUsed = true;

            await _unitOfWork.SaveChangesAsync();

            return false;
        }

        otp.IsUsed = true;

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task DeleteExpiredOtpsAsync()
    {
        var expirationTime = DateTime.UtcNow.AddDays(-7);

        var otps = await _unitOfWork.OtpVerifications.GetOlderThanAsync(expirationTime);

        foreach (var otp in otps)
        {
            _unitOfWork.OtpVerifications.Delete(otp);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private string Hash(string code)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.HmacKey));

        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(code));

        return Convert.ToHexString(hash);
    }
}