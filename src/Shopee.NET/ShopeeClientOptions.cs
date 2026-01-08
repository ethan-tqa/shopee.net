namespace Shopee.NET;

/// <summary>
/// Configuration options for the Shopee API client.
/// </summary>
public sealed class ShopeeClientOptions
{
    /// <summary>
    /// Partner ID assigned by Shopee Open Platform.
    /// </summary>
    public required long PartnerId { get; init; }

    /// <summary>
    /// Partner key (secret) for signing requests.
    /// </summary>
    public required string PartnerKey { get; init; }

    /// <summary>
    /// Whether to use the sandbox (test-stable) environment. Default: false.
    /// </summary>
    public bool UseSandbox { get; init; }

    /// <summary>
    /// The region to use. Default: Global.
    /// </summary>
    public ShopeeRegion Region { get; init; } = ShopeeRegion.Global;

    /// <summary>
    /// HTTP request timeout. Default: 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Maximum retry attempts for transient failures. Default: 3.
    /// </summary>
    public int MaxRetryAttempts { get; init; } = 3;

    /// <summary>
    /// Custom hostname override. When set, this takes precedence over Region and UseSandbox.
    /// </summary>
    public string? CustomHostname { get; init; }

    /// <summary>
    /// Base URL determined by region and environment.
    /// </summary>
    public string BaseUrl
    {
        get
        {
            if (!string.IsNullOrEmpty(CustomHostname))
            {
                return CustomHostname.TrimEnd('/');
            }

            return (Region, UseSandbox) switch
            {
                (ShopeeRegion.Global, false) => "https://partner.shopeemobile.com",
                (ShopeeRegion.Global, true) => "https://partner.test-stable.shopeemobile.com",
                (ShopeeRegion.China, false) => "https://openplatform.shopee.cn",
                (ShopeeRegion.China, true) => "https://openplatform.test-stable.shopee.cn",
                (ShopeeRegion.Brazil, false) => "https://openplatform.shopee.com.br",
                (ShopeeRegion.Brazil, true) => "https://openplatform.test-stable.shopee.com.br",
                _ => "https://partner.shopeemobile.com"
            };
        }
    }
}

/// <summary>
/// Shopee API regions.
/// </summary>
public enum ShopeeRegion
{
    /// <summary>
    /// Global region (default).
    /// </summary>
    Global,

    /// <summary>
    /// China region.
    /// </summary>
    China,

    /// <summary>
    /// Brazil region.
    /// </summary>
    Brazil
}
