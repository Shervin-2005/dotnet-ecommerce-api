using Application.Settings;
using Serilog;

namespace dotnet_ecommerce_api.Extensions;

public static class MiddlewarePipelineExtensions
{
    public const string ReactCorsPolicy = "ReactCorsPolicy";

    public static IServiceCollection AddReactCors(this IServiceCollection services, IConfiguration configuration)
    {
        var corsSettings = configuration
                               .GetSection("Cors")
                               .Get<CorsSettings>()
                           ?? throw new InvalidOperationException("CORS settings are not configured.");

        if (corsSettings.AllowedOrigins.Length == 0 || corsSettings.AllowedOrigins.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException("At least one valid CORS origin must be configured.");
        

        services.AddCors(options =>
        {
            options.AddPolicy(ReactCorsPolicy, policy =>
            {
                policy
                    .WithOrigins(corsSettings.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }

    public static WebApplication UseApplicationMiddleware(
        this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseSerilogRequestLogging();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint(
                    "/swagger/v1/swagger.json",
                    "v1");

                options.RoutePrefix = string.Empty;
            });
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors(ReactCorsPolicy);

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
