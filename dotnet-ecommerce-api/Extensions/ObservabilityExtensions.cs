using Application.Settings;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace dotnet_ecommerce_api.Extensions;

public static class ObservabilityExtensions
{
    public static IServiceCollection AddObservability(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ObservabilitySettings>()
            .Bind(configuration.GetSection("Observability"))
            .ValidateDataAnnotations()
            .Validate(
                settings =>
                    Uri.TryCreate(
                        settings.OtlpEndpoint,
                        UriKind.Absolute,
                        out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps),
                "OTLP endpoint must be a valid HTTP or HTTPS URL.")
            .ValidateOnStart();

        var settings = configuration
            .GetSection("Observability")
            .Get<ObservabilitySettings>()
            ?? throw new InvalidOperationException(
                "Observability settings are not configured.");

        var endpoint = settings.OtlpEndpoint.TrimEnd('/');

        services.AddOpenTelemetry()
            .ConfigureResource(resource =>
                resource.AddService(settings.ServiceName))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(
                            $"{endpoint}/v1/traces");

                        options.Protocol =
                            OtlpExportProtocol.HttpProtobuf;
                    });
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter("Microsoft.EntityFrameworkCore")
                    .AddOtlpExporter((options, readerOptions) =>
                    {
                        options.Endpoint = new Uri(
                            $"{endpoint}/v1/metrics");

                        options.Protocol =
                            OtlpExportProtocol.HttpProtobuf;

                        readerOptions.TemporalityPreference =
                            MetricReaderTemporalityPreference.Delta;
                    });
            });

        return services;
    }
}
