using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Push;

/// <summary>
/// Result of getting push config.
/// </summary>
public sealed record PushConfigResult
{
    [JsonPropertyName("callback_url")]
    public string? CallbackUrl { get; init; }

    [JsonPropertyName("push_config")]
    public IReadOnlyList<int>? PushConfig { get; init; }

    [JsonPropertyName("blocked_shop_id_list")]
    public IReadOnlyList<long>? BlockedShopIds { get; init; }
}

/// <summary>
/// Result of setting push config.
/// </summary>
public sealed record SetPushConfigResult
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }
}

/// <summary>
/// Result of getting lost push messages.
/// </summary>
public sealed record LostPushMessageResult
{
    [JsonPropertyName("message_list")]
    public IReadOnlyList<LostMessage>? Messages { get; init; }
}

/// <summary>
/// Lost push message.
/// </summary>
public sealed record LostMessage
{
    [JsonPropertyName("message_id")]
    public string? MessageId { get; init; }

    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }

    [JsonPropertyName("code")]
    public int Code { get; init; }

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    [JsonPropertyName("data")]
    public object? Data { get; init; }
}

/// <summary>
/// Result of confirming consumed lost push message.
/// </summary>
public sealed record ConfirmLostMessageResult
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }
}
