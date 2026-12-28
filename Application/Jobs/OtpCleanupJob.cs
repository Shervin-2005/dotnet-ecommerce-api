using Application.Interfaces.UserAndAuth;
using Microsoft.Extensions.Logging;

namespace Application.Jobs;

public class OtpCleanupJob : IOtpCleanupJob
{
    private readonly IOtpService _otpService;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly ILogger<OtpCleanupJob> _logger;

    public OtpCleanupJob(
        IOtpService otpService,
        IEmailVerificationService emailVerificationService,
        ILogger<OtpCleanupJob> logger)
    {
        _otpService = otpService;
        _emailVerificationService = emailVerificationService;
        _logger = logger;
    }
    public async Task DeleteExpiredOtpsAsync()
    {
        _logger.LogInformation("Starting expired OTP cleanup.");

        await _otpService.DeleteExpiredOtpsAsync();
        await _emailVerificationService.DeleteExpiredOtpsAsync();

        _logger.LogInformation("Expired OTP cleanup completed.");
    }
}