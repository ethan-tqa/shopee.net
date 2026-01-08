using Shopee.NET.Http;
using Shopee.NET.Models.Push;

namespace Shopee.NET.Resources;

/// <summary>
/// Push API resource. Provides webhook/push notification configuration.
/// </summary>
public sealed class PushResource
{
    private const string BasePath = "/api/v2/push";
    private readonly ShopeeHttpClient _http;

    internal PushResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets current push configuration.
    /// </summary>
    public Task<PushConfigResult> GetAppPushConfigAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<PushConfigResult>(
            $"{BasePath}/get_app_push_config",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Sets push configuration.
    /// </summary>
    /// <param name="callbackUrl">The webhook callback URL.</param>
    /// <param name="setOn">Push codes to enable.</param>
    /// <param name="setOff">Push codes to disable.</param>
    /// <param name="blockedShopIds">Shop IDs to block from push.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public Task<SetPushConfigResult> SetAppPushConfigAsync(
        string? callbackUrl = null,
        int[]? setOn = null,
        int[]? setOff = null,
        long[]? blockedShopIds = null,
        CancellationToken cancellationToken = default)
    {
        return _http.PostAsync<SetPushConfigResult>(
            $"{BasePath}/set_app_push_config",
            new
            {
                CallbackUrl = callbackUrl,
                SetPushConfigOn = setOn ?? Array.Empty<int>(),
                SetPushConfigOff = setOff ?? Array.Empty<int>(),
                BlockedShopIdList = blockedShopIds ?? Array.Empty<long>()
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets lost push messages (within 3 days).
    /// </summary>
    public Task<LostPushMessageResult> GetLostPushMessageAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<LostPushMessageResult>(
            $"{BasePath}/get_lost_push_message",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Confirms consumed lost push message.
    /// </summary>
    public Task<ConfirmLostMessageResult> ConfirmConsumedLostPushMessageAsync(
        string lastMessageId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lastMessageId);

        return _http.PostAsync<ConfirmLostMessageResult>(
            $"{BasePath}/confirm_consumed_lost_push_message",
            new { LastMessageId = lastMessageId },
            requiresAuth: true,
            cancellationToken);
    }
}
