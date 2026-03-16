using CacheImplementation.Core.Abstractions;
using CacheImplementation.Core.Models;
using CacheImplementation.Infrastructure.Caching;
using CacheImplementation.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CacheImplementation.Console;

public static class ServiceRegistration
{
    public static IServiceCollection AddCachingInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<CacheOptions>()
            .Bind(configuration.GetSection(CacheOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<RemoteOptions>()
            .Bind(configuration.GetSection(RemoteOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<DemoOptions>()
            .Bind(configuration.GetSection(DemoOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IEvictionPolicy<int>, LruEvictionPolicy<int>>();
        services.AddSingleton<ICache<int, TodoDto>, InMemoryCache<int, TodoDto>>();

        services.AddSingleton<ConsoleRenderer>();
        services.AddSingleton<CacheDemoRunner>();
        services.AddSingleton<CacheInteractiveRunner>();

        var useMock = configuration
            .GetSection(RemoteOptions.SectionName)
            .GetValue<bool>(nameof(RemoteOptions.UseMockData));

        if (useMock)
        {
            services.AddSingleton<IRemoteDataService<int, TodoDto>, LocalTodoService>();
        }
        else
        {
            services.AddHttpClient<IRemoteDataService<int, TodoDto>, JsonPlaceholderService>()
                .ConfigureHttpClient((sp, client) =>
                {
                    var remote = sp.GetRequiredService<IOptions<RemoteOptions>>().Value;
                    client.BaseAddress = new Uri(remote.BaseUrl);
                    client.Timeout = TimeSpan.FromSeconds(remote.TimeoutSeconds);
                })
                .ConfigurePrimaryHttpMessageHandler(sp =>
                {
                    var remote = sp.GetRequiredService<IOptions<RemoteOptions>>().Value;
                    return new HttpClientHandler
                    {
                        UseDefaultCredentials = true,
                        ServerCertificateCustomValidationCallback = remote.BypassSslValidation
                            ? HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                            : null
                    };
                });
        }

        return services;
    }
}
