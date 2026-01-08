using System.Text.Json.Serialization;
using Shopee.NET.Http;

namespace Shopee.NET.Resources;

/// <summary>
/// Public API resource. Provides public data that doesn't require shop authentication.
/// </summary>
public sealed class PublicResource
{
    private const string BasePath = "/api/v2/public";
    private readonly ShopeeHttpClient _http;

    internal PublicResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets shops authorized by this partner.
    /// </summary>
    public Task<ShopsByPartnerResult> GetShopsByPartnerAsync(
        int pageNo = 1,
        int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ShopsByPartnerResult>(
            $"{BasePath}/get_shops_by_partner",
            new { PageNo = pageNo, PageSize = pageSize },
            requiresAuth: false,
            cancellationToken);
    }

    /// <summary>
    /// Gets merchants authorized by this partner.
    /// </summary>
    public Task<MerchantsByPartnerResult> GetMerchantsByPartnerAsync(
        int pageNo = 1,
        int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<MerchantsByPartnerResult>(
            $"{BasePath}/get_merchants_by_partner",
            new { PageNo = pageNo, PageSize = pageSize },
            requiresAuth: false,
            cancellationToken);
    }

    /// <summary>
    /// Gets Shopee IP ranges for webhook verification.
    /// </summary>
    public Task<IpRangesResult> GetShopeeIpRangesAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<IpRangesResult>(
            $"{BasePath}/get_shopee_ip_ranges",
            queryParams: null,
            requiresAuth: false,
            cancellationToken);
    }
}

/// <summary>
/// Result of getting shops by partner.
/// </summary>
public sealed record ShopsByPartnerResult
{
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    [JsonPropertyName("shop_list")]
    public IReadOnlyList<AuthorizedShop>? Shops { get; init; }
}

/// <summary>
/// Authorized shop information.
/// </summary>
public sealed record AuthorizedShop
{
    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }

    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonPropertyName("auth_time")]
    public long AuthTimeUnix { get; init; }

    [JsonPropertyName("expire_time")]
    public long ExpireTimeUnix { get; init; }

    [JsonPropertyName("sip_affi_shop_list")]
    public IReadOnlyList<SipAffiShop>? SipAffiShops { get; init; }
}

/// <summary>
/// SIP affiliated shop.
/// </summary>
public sealed record SipAffiShop
{
    [JsonPropertyName("affi_shop_id")]
    public long AffiShopId { get; init; }

    [JsonPropertyName("region")]
    public string? Region { get; init; }
}

/// <summary>
/// Result of getting merchants by partner.
/// </summary>
public sealed record MerchantsByPartnerResult
{
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    [JsonPropertyName("merchant_list")]
    public IReadOnlyList<AuthorizedMerchant>? Merchants { get; init; }
}

/// <summary>
/// Authorized merchant information.
/// </summary>
public sealed record AuthorizedMerchant
{
    [JsonPropertyName("merchant_id")]
    public long MerchantId { get; init; }

    [JsonPropertyName("auth_time")]
    public long AuthTimeUnix { get; init; }

    [JsonPropertyName("expire_time")]
    public long ExpireTimeUnix { get; init; }

    [JsonPropertyName("shop_list")]
    public IReadOnlyList<MerchantShop>? Shops { get; init; }
}

/// <summary>
/// Merchant shop information.
/// </summary>
public sealed record MerchantShop
{
    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }

    [JsonPropertyName("region")]
    public string? Region { get; init; }
}

/// <summary>
/// Result of getting Shopee IP ranges.
/// </summary>
public sealed record IpRangesResult
{
    [JsonPropertyName("ip_list")]
    public IReadOnlyList<string>? IpList { get; init; }
}
