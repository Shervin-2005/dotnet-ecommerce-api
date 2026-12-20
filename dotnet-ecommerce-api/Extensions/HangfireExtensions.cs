using Application.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using dotnet_ecommerce_api.Security;

namespace dotnet_ecommerce_api.Extensions;

public static class HangfireExtensions
{
    public static IServiceCollection AddHangfireServices(this IServiceCollection services, string connectionString, IWebHostEnvironment environment)
    {
        if (environment.IsEnvironment("Testing"))
            return services;

        services.AddHangfire(config =>
            config.UsePostgreSqlStorage(connectionString));

        services.AddHangfireServer();

        return services;
    }

    public static WebApplication UseHangfireJobs(this WebApplication app)
    {
        if (app.Environment.IsEnvironment("Testing"))
            return app;

        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization =
            [
                new HangfireDashboardAuthorizationFilter()
            ]
        });

        using var scope = app.Services.CreateScope();

        var recurringJobManager =
            scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

        recurringJobManager.AddOrUpdate<IOrderCleanupJob>(
            "cancel-expired-pending-orders",
            job => job.CancelExpiredPendingOrdersAsync(),
            "*/5 * * * *");

        recurringJobManager.AddOrUpdate<IOtpCleanupJob>(
            "delete-old-otps",
            job => job.DeleteExpiredOtpsAsync(),
            "0 3 * * *");

        recurringJobManager.AddOrUpdate<ISupportChatCleanupJob>(
            "delete-expired-support-conversations",
            job => job.DeleteExpiredClosedConversationsAsync(),
            Cron.Daily);

        return app;
    }
}