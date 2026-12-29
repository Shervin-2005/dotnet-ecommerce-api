using Amazon.Runtime;
using Amazon.S3;
using Application.Interfaces;
using Application.Interfaces.Common;
using Application.Interfaces.Payment;
using Application.Interfaces.UserAndAuth;
using Application.Settings;
using Infrastructure.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace dotnet_ecommerce_api.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IImageStorageService, S3FileStorageService>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IPasswordHasher, PasswordHasherService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPaymentGateway, MockPaymentGateway>();
        services.AddScoped<IEmailSenderService, SmtpEmailSenderService>();

        // SMTP
        services.AddOptions<SmtpSettings>()
            .Bind(configuration.GetSection("SmtpSettings"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Email OTP
        services.AddOptions<EmailOtpSettings>()
            .Bind(configuration.GetSection("EmailOtp"))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        //SMS OTP
        services.AddOptions<SmsOtpSettings>()
            .Bind(configuration.GetSection("SmsOtp"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // ArvanCloud S3 storage
        services.AddOptions<S3Settings>()
            .Bind(configuration.GetSection("ArvanStorage"))
            .ValidateDataAnnotations()
            .Validate(
                settings =>
                    Uri.TryCreate(
                        settings.ServiceUrl,
                        UriKind.Absolute,
                        out var uri) &&
                    uri.Scheme == Uri.UriSchemeHttps,
                "Arvan Storage ServiceUrl must be a valid HTTPS URL.")
            .ValidateOnStart();

        // SMS provider
        services.AddOptions<SmsSettings>()
            .Bind(configuration.GetSection("OTPOptions"))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient();

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<S3Settings>>().Value;

            var credentials = new BasicAWSCredentials(
                settings.AccessKey,
                settings.SecretKey);

            var config = new AmazonS3Config
            {
                ServiceURL = settings.ServiceUrl,
                ForcePathStyle = true
            };

            return new AmazonS3Client(credentials, config);
        });

        return services;
    }
}
