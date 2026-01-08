using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shopee.NET.Webhooks;

/// <summary>
/// Represents a Shopee webhook payload.
/// </summary>
public sealed record WebhookPayload
{
    /// <summary>
    /// Gets the event code (push type).
    /// </summary>
    [JsonPropertyName("code")]
    public int Code { get; init; }

    /// <summary>
    /// Gets the shop ID associated with this event.
    /// </summary>
    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }

    /// <summary>
    /// Gets the Unix timestamp when the event occurred.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }

    /// <summary>
    /// Gets the raw event data as a JSON element.
    /// Use <see cref="WebhookProcessor.GetData{T}"/> to deserialize.
    /// </summary>
    [JsonPropertyName("data")]
    public JsonElement? Data { get; init; }

    /// <summary>
    /// Gets the webhook timestamp as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset ReceivedAt => DateTimeOffset.FromUnixTimeSeconds(Timestamp);

    /// <summary>
    /// Gets the event type based on the code.
    /// </summary>
    [JsonIgnore]
    public WebhookEventType EventType => Enum.IsDefined(typeof(WebhookEventType), Code)
        ? (WebhookEventType)Code
        : WebhookEventType.Unknown;
}

/// <summary>
/// Order status update webhook data.
/// </summary>
public sealed record OrderStatusUpdateData
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("ordersn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the new order status.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the update timestamp.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTime { get; init; }
}

/// <summary>
/// Order tracking update webhook data.
/// </summary>
public sealed record OrderTrackingUpdateData
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("ordersn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the tracking number.
    /// </summary>
    [JsonPropertyName("tracking_no")]
    public string TrackingNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the logistics status.
    /// </summary>
    [JsonPropertyName("logistics_status")]
    public string LogisticsStatus { get; init; } = string.Empty;
}

/// <summary>
/// Return created/updated webhook data.
/// </summary>
public sealed record ReturnUpdateData
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("ordersn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the return serial number.
    /// </summary>
    [JsonPropertyName("returnsn")]
    public string ReturnSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the return status.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;
}

/// <summary>
/// Shop authorization/deauthorization webhook data.
/// </summary>
public sealed record ShopAuthorizationData
{
    /// <summary>
    /// Gets the shop ID.
    /// </summary>
    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }
}

/// <summary>
/// Product banned/deleted webhook data.
/// </summary>
public sealed record ProductEventData
{
    /// <summary>
    /// Gets the item ID.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }
}
