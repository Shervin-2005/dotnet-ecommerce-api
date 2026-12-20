using Application.Interfaces.UserAndAuth;
using Infrastructure.Settings;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text.Encodings.Web;

namespace Infrastructure.Services;

public class SmtpEmailSenderService : IEmailSenderService
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<SmtpEmailSenderService> _logger;

    public SmtpEmailSenderService(IOptions<SmtpSettings> options, ILogger<SmtpEmailSenderService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task SendVerificationCodeAsync(string email, string code, CancellationToken cancellationToken = default)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));

        message.To.Add(MailboxAddress.Parse(email));

        message.Subject = "Neo Coffee - Email Verification";

        var safeCode = HtmlEncoder.Default.Encode(code);

        message.Body = new BodyBuilder
        {
            HtmlBody = $"""
                <h2>Verify your email address</h2>
                <p>Your Neo Coffee verification code is:</p>
                <h1>{safeCode}</h1>
                <p>This code expires in 2 minutes.</p>
                <p>If you didn't request this code, you can ignore this email.</p>
                """,

            TextBody = $"""
                Verify your email address.

                Your Neo Coffee verification code is: {code}

                This code expires in 2 minutes.

                If you didn't request this code, you can ignore this email.
                """
        }.ToMessageBody();

        using var client = new SmtpClient();

        client.Timeout = 30000;

        var security = _settings.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        try
        {
            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                security,
                cancellationToken);

            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password,
                cancellationToken);

            await client.SendAsync(message, cancellationToken);

            _logger.LogInformation("Verification email successfully accepted by the SMTP server.");
        }
        catch (OperationCanceledException)when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Email sending operation was cancelled.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send verification email through SMTP.");

            throw;
        }
        finally
        {
            if (client.IsConnected)
            {
                try
                {
                    await client.DisconnectAsync(true, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to gracefully disconnect from the SMTP server.");
                }
            }
        }
    }
}