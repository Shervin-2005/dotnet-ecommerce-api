using Application.DTOs.UserAndAuth;
using Application.Interfaces.Common;
using Application.Interfaces.UserAndAuth;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using Application.Settings;

namespace Application.Services;

public class EmailVerificationService : IEmailVerificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailSenderService _emailSenderService;
    private readonly EmailOtpSettings _settings;

    public EmailVerificationService(
        IUnitOfWork unitOfWork,
        IEmailSenderService emailSenderService,
        IOptions<EmailOtpSettings> options)
    {
        _unitOfWork = unitOfWork;
        _emailSenderService = emailSenderService;
        _settings = options.Value;
    }

    public async Task RequestVerificationAsync(int userId, RequestEmailVerificationDto dto, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(dto.Email);

        var user = await _unitOfWork.Users.GetByIdAsync(userId);

        if (user is null)
            throw new NotFoundException("User not found.");

        if (await _unitOfWork.Users.EmailExistsAsync(email, userId, cancellationToken))
            throw new BadRequestException("This email address is already associated with another account.");
        

        if (user.Email == email && user.EmailConfirmed)
            throw new BadRequestException("This email address is already verified.");
        

        var existingOtps = await _unitOfWork.EmailOtpVerifications
            .GetByUserAndPurposeAsync(
                userId,
                OtpPurpose.ChangeEmail,
                cancellationToken);

        var latestOtp = existingOtps.FirstOrDefault();

        if (latestOtp is not null &&
            DateTime.UtcNow - latestOtp.CreatedAt <
            TimeSpan.FromSeconds(_settings.ResendCooldownSeconds))
        {
            throw new BadRequestException(
                "Please wait before requesting another verification code.");
        }

        // Invalidate previous unused OTPs.
        foreach (var existingOtp in existingOtps.Where(x => !x.IsUsed))
        {
            existingOtp.IsUsed = true;
        }

        var code = RandomNumberGenerator.GetInt32(100000, 1_000_000).ToString();

        var otp = new EmailOtpVerification
        {
            UserId = userId,
            Email = email,
            Purpose = OtpPurpose.ChangeEmail,
            CodeHash = Hash(code),
            ExpiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpirationMinutes),
            IsUsed = false,
            FailedAttempts = 0
        };

        await _unitOfWork.EmailOtpVerifications.AddAsync(otp);

        await _unitOfWork.SaveChangesAsync();

        await _emailSenderService.SendVerificationCodeAsync(email, code, cancellationToken);
    }

    public async Task VerifyEmailAsync(
        int userId,
        VerifyEmailDto dto,
        CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(dto.Email);

        var user = await _unitOfWork.Users.GetByIdAsync(userId);

        if (user is null)
            throw new NotFoundException("User not found.");

        var otp = await _unitOfWork.EmailOtpVerifications.GetLatestAsync(
            userId,
            email,
            OtpPurpose.ChangeEmail,
            cancellationToken);

        if (otp is null || otp.IsUsed)
            throw new BadRequestException("Invalid verification code.");

        if (otp.ExpiresAt <= DateTime.UtcNow)
            throw new BadRequestException("Verification code has expired.");

        if (otp.FailedAttempts >= _settings.MaxFailedAttempts)
            throw new BadRequestException("Maximum verification attempts exceeded. Request a new code.");

        var providedHash = Hash(dto.Code);
        var storedHash = Convert.FromHexString(otp.CodeHash);
        var providedHashBytes = Convert.FromHexString(providedHash);

        if (!CryptographicOperations.FixedTimeEquals(storedHash, providedHashBytes))
        {
            otp.FailedAttempts++;

            if (otp.FailedAttempts >= _settings.MaxFailedAttempts)
                otp.IsUsed = true;

            await _unitOfWork.SaveChangesAsync();

            throw new BadRequestException("Invalid verification code.");
        }

        if (await _unitOfWork.Users.EmailExistsAsync(email, userId, cancellationToken))
            throw new BadRequestException("This email address is already associated with another account.");
        
        otp.IsUsed = true;

        user.Email = email;
        user.EmailConfirmed = true;

        _unitOfWork.Users.Update(user);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteExpiredOtpsAsync()
    {
        var expirationTime = DateTime.UtcNow.AddDays(-7);

        var otps = await _unitOfWork.EmailOtpVerifications.GetOlderThanAsync(expirationTime);

        foreach (var otp in otps)
        {
            _unitOfWork.EmailOtpVerifications.Delete(otp);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    private string Hash(string code)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.HmacKey));

        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(code));

        return Convert.ToHexString(hash);
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}