using Shopee.NET.Http;
using Shopee.NET.Models.Shop;

namespace Shopee.NET.Resources;

/// <summary>
/// Shop API resource. Provides shop information and settings management.
/// </summary>
public sealed class ShopResource
{
    private const string BasePath = "/api/v2/shop";
    private readonly ShopeeHttpClient _http;

    internal ShopResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets shop information.
    /// </summary>
    public Task<ShopInfoResult> GetInfoAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ShopInfoResult>(
            $"{BasePath}/get_shop_info",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets shop profile.
    /// </summary>
    public Task<ShopProfileResult> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ShopProfileResult>(
            $"{BasePath}/get_profile",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Updates shop profile.
    /// </summary>
    public Task<UpdateProfileResult> UpdateProfileAsync(
        string? shopName = null,
        string? shopLogo = null,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        return _http.PostAsync<UpdateProfileResult>(
            $"{BasePath}/update_profile",
            new { ShopName = shopName, ShopLogo = shopLogo, Description = description },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets warehouse detail.
    /// </summary>
    public Task<WarehouseDetailResult> GetWarehouseDetailAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<WarehouseDetailResult>(
            $"{BasePath}/get_warehouse_detail",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets shop notification.
    /// </summary>
    public Task<ShopNotificationResult> GetShopNotificationAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ShopNotificationResult>(
            $"{BasePath}/get_shop_notification",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }
}
