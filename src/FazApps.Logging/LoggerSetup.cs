using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace FazApps.Logging;

public static class LoggerSetup
{
    public static void PreHostCreationLoggingSetup(string? remoteConfigFile = null)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") 
                          ?? "Production";

        var earlyConfigBuilder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        if (remoteConfigFile != null)
        {
            earlyConfigBuilder.AddJsonFile(remoteConfigFile, optional: true, reloadOnChange: false);
        }

        var earlyConfig = earlyConfigBuilder.Build();
        
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(earlyConfig)
            .CreateBootstrapLogger();
    }
    
    public static IHostBuilder PreBuildLoggingSetup(this IHostBuilder builder)
    {
        builder.UseSerilog();
        
        return builder;
    }
    
    public static IHost PostBuildLoggingSetup(this IHost host)
    {
        var bootstrapLogger = Log.Logger;
        bootstrapLogger.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: start"); // TODO: STARTUP-HANG-DEBUG remove

        var configuration = host.Services.GetRequiredService<IConfiguration>();
        bootstrapLogger.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: IConfiguration resolved"); // TODO: STARTUP-HANG-DEBUG remove

        var loggerConfiguration = new LoggerConfiguration();
        loggerConfiguration.ReadFrom.Configuration(configuration);
        bootstrapLogger.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: ReadFrom.Configuration done"); // TODO: STARTUP-HANG-DEBUG remove

        loggerConfiguration.ReadFrom.Services(host.Services);
        bootstrapLogger.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: ReadFrom.Services done"); // TODO: STARTUP-HANG-DEBUG remove

        var logger = loggerConfiguration.CreateLogger();
        bootstrapLogger.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: CreateLogger done"); // TODO: STARTUP-HANG-DEBUG remove

        Log.Logger = logger;
        bootstrapLogger.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: Log.Logger replaced (bootstrap logger)"); // TODO: STARTUP-HANG-DEBUG remove
        Log.Information("[STARTUP-DEBUG] PostBuildLoggingSetup: Log.Logger replaced (new logger)"); // TODO: STARTUP-HANG-DEBUG remove

        return host;
    }
}