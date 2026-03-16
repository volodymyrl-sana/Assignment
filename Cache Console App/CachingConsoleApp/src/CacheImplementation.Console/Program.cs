using CacheImplementation.Console;
using CacheImplementation.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

try
{
    Log.Information("Application starting up");

    // Full Serilog configuration is read from the "Serilog" section of appsettings.json.
    using var host = Host.CreateDefaultBuilder(args)
        .UseContentRoot(AppContext.BaseDirectory)
        .UseSerilog((context, loggerConfig) =>
            loggerConfig.ReadFrom.Configuration(context.Configuration))
        .ConfigureServices((context, services) =>
            services.AddCachingInfrastructure(context.Configuration))
        .Build();

    var capacity    = host.Services.GetRequiredService<IOptions<CacheOptions>>().Value.Capacity;
    var renderer    = host.Services.GetRequiredService<ConsoleRenderer>();
    var demoRunner  = host.Services.GetRequiredService<CacheDemoRunner>();
    var loopRunner  = host.Services.GetRequiredService<CacheInteractiveRunner>();

    using var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

    renderer.PrintHeader(capacity);

    Log.Information("Starting automatic cache demonstration");
    await demoRunner.RunAsync(cts.Token);

    await loopRunner.RunAsync(cts.Token);

    Log.Information("Application shut down cleanly");
    return 0;
}
catch (OperationCanceledException)
{
    Log.Information("Application cancelled by user");
    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}
