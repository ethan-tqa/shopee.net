using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Shop;

/// <summary>
/// Result of getting shop info.
/// </summary>
public sealed record ShopInfoResult
{
    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }

    [JsonPropertyName("shop_name")]
    public string ShopName { get; init; } = string.Empty;

    [JsonPropertyName("region")]
    public string Region { get; init; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("auth_time")]
    public long AuthTimeUnix { get; init; }

    [JsonPropertyName("expire_time")]
    public long ExpireTimeUnix { get; init; }

    [JsonIgnore]
    public DateTimeOffset AuthTime => DateTimeOffset.FromUnixTimeSeconds(AuthTimeUnix);

    [JsonIgnore]
    public DateTimeOffset ExpireTime => DateTimeOffset.FromUnixTimeSeconds(ExpireTimeUnix);
}

/// <summary>
/// Result of getting shop profile.
/// </summary>
public sealed record ShopProfileResult
{
    [JsonPropertyName("shop_logo")]
    public string? ShopLogo { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("shop_name")]
    public string? ShopName { get; init; }
}

/// <summary>
/// Result of updating shop profile.
/// </summary>
public sealed record UpdateProfileResult
{
    [JsonPropertyName("shop_logo")]
    public string? ShopLogo { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("shop_name")]
    public string? ShopName { get; init; }
}

/// <summary>
/// Result of getting warehouse detail.
/// </summary>
public sealed record WarehouseDetailResult
{
    [JsonPropertyName("warehouse_list")]
    public IReadOnlyList<Warehouse>? Warehouses { get; init; }
}

/// <summary>
/// Warehouse information.
/// </summary>
public sealed record Warehouse
{
    [JsonPropertyName("warehouse_id")]
    public long WarehouseId { get; init; }

    [JsonPropertyName("warehouse_name")]
    public string? WarehouseName { get; init; }

    [JsonPropertyName("address")]
    public string? Address { get; init; }

    [JsonPropertyName("region")]
    public string? Region { get; init; }
}

/// <summary>
/// Result of getting shop notification.
/// </summary>
public sealed record ShopNotificationResult
{
    [JsonPropertyName("message_list")]
    public IReadOnlyList<ShopNotification>? Messages { get; init; }
}

/// <summary>
/// Shop notification.
/// </summary>
public sealed record ShopNotification
{
    [JsonPropertyName("message_id")]
    public long MessageId { get; init; }

    [JsonPropertyName("message_type")]
    public string? MessageType { get; init; }

    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }
}
