using Application.Interfaces.SupportChat;
using Application.Mappings;
using dotnet_ecommerce_api.Extensions;
using dotnet_ecommerce_api.Hubs;
using dotnet_ecommerce_api.Middleware;
using dotnet_ecommerce_api.Services;
using Serilog;

//top-level statements(study topic for later)

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

try
{
    Log.Information("Starting up dotnet-ecommerce-api");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

    var connectionString =
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "DefaultConnection is not configured.");

    builder.Services
        .AddPersistence(builder.Configuration)
        .AddApplicationServices()
        .AddInfrastructureServices(builder.Configuration)
        .AddJwtAuthentication(builder.Configuration)
        .AddSwaggerDocumentation()
        .AddHangfireServices(connectionString, builder.Environment)
        .AddObservability(builder.Configuration)
        .AddValidation();

    builder.Services.AddControllers();
    builder.Services.AddSignalR();

    builder.Services.AddReactCors(builder.Configuration);

    builder.Services.AddScoped<
        ISupportChatNotifier,
        SignalRSupportChatNotifier>();

    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    builder.Services.AddAutoMapper(cfg =>
    {
        cfg.LicenseKey =
            builder.Configuration["AutoMapper:ServiceApiKey"];
    }, typeof(MappingProfile));

    var app = builder.Build();

    app.UseApplicationMiddleware();

    app.UseHangfireJobs();

    app.MapHub<SupportChatHub>("/hubs/support-chat");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }