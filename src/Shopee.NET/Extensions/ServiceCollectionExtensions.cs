using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Shopee.NET.Authentication;
using Shopee.NET.Http;
using Shopee.NET.Webhooks;

namespace Shopee.NET.Extensions;

/// <summary>
/// Extension methods for registering Shopee SDK services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Shopee SDK services to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">Action to configure Shopee client options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddShopeeClient(
        this IServiceCollection services,
        Action<ShopeeClientOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(configureOptions);

        // Register configuration
        services.Configure(configureOptions);

        // Register core services as singletons (thread-safe, stateless)
        services.AddSingleton<SignatureGenerator>();

        // Register webhook processor as singleton
        services.AddSingleton<WebhookProcessor>();

        // Register context as scoped (per-request in web apps)
        services.AddScoped<ShopeeContext>();

        // Register HTTP client with resilience
        services.AddHttpClient<ShopeeHttpClient>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ShopeeClientOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = options.Timeout;
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = 3;
                options.Retry.Delay = TimeSpan.FromSeconds(1);
                options.Retry.UseJitter = true;
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
            });

        // Register authenticator with separate HTTP client (no auth required)
        services.AddHttpClient<ShopeeAuthenticator>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ShopeeClientOptions>>().Value;
                client.Timeout = options.Timeout;
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

        // Register main client as scoped
        services.AddScoped<ShopeeClient>();

        return services;
    }

    /// <summary>
    /// Adds Shopee SDK services with configuration from IConfiguration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configurationSection">The configuration section containing Shopee options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddShopeeClient(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfigurationSection configurationSection)
    {
        ArgumentNullException.ThrowIfNull(configurationSection);

        services.Configure<ShopeeClientOptions>(configurationSection);

        // Register core services as singletons (thread-safe, stateless)
        services.AddSingleton<SignatureGenerator>();

        // Register webhook processor as singleton
        services.AddSingleton<WebhookProcessor>();

        // Register context as scoped (per-request in web apps)
        services.AddScoped<ShopeeContext>();

        // Register HTTP client with resilience
        services.AddHttpClient<ShopeeHttpClient>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ShopeeClientOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = options.Timeout;
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = 3;
                options.Retry.Delay = TimeSpan.FromSeconds(1);
                options.Retry.UseJitter = true;
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
            });

        // Register authenticator with separate HTTP client (no auth required)
        services.AddHttpClient<ShopeeAuthenticator>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ShopeeClientOptions>>().Value;
                client.Timeout = options.Timeout;
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

        // Register main client as scoped
        services.AddScoped<ShopeeClient>();

        return services;
    }
}
