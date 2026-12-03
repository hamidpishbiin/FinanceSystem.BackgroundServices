using FinanceSystem.BackgroundServices;
using Serilog;
using Shared.Serilog;

const string appName = "FinanceSystem.BackgroundServices";

Log.Logger = SerilogFactory.CreateLogger(appName);

try
{
    var builder = WebApplication.CreateBuilder(args);

    if (builder.Environment.IsProduction())
    {
        var envPath = Environment.GetEnvironmentVariable("FINANCESYSTEM_ENV_FILE") ?? "/etc/financesystem/.env";

        if (!File.Exists(envPath))
        {
            throw new InvalidOperationException($"Env file not found at path '{envPath}'");
        }

        DotNetEnv.Env.Load(envPath);

        builder.Configuration.AddEnvironmentVariables();
    }

    builder.Services.AddWorkerOptions(builder.Configuration);

    builder.Services.AddSharedServices();

    builder.Services.AddHostedServices();

    builder.Services.AddMessaging(builder.Configuration);

    var app = builder.Build();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host of {App} terminated unexpectedly", appName);
    throw;
}
finally
{
    Log.Information("Shutting down web host for {App}", appName);
    Log.CloseAndFlush();
}

