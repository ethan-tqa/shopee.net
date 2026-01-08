using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Returns;

/// <summary>
/// Result of getting return list.
/// </summary>
public sealed record ReturnListResult
{
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    [JsonPropertyName("return_list")]
    public IReadOnlyList<ReturnSummary>? Returns { get; init; }
}

/// <summary>
/// Return summary.
/// </summary>
public sealed record ReturnSummary
{
    [JsonPropertyName("return_sn")]
    public string ReturnSn { get; init; } = string.Empty;

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }

    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }
}

/// <summary>
/// Result of getting return detail.
/// </summary>
public sealed record ReturnDetailResult
{
    [JsonPropertyName("return_sn")]
    public string? ReturnSn { get; init; }

    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonPropertyName("text_reason")]
    public string? TextReason { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }

    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }

    [JsonPropertyName("item")]
    public IReadOnlyList<ReturnItem>? Items { get; init; }

    [JsonPropertyName("user")]
    public ReturnUser? User { get; init; }
}

/// <summary>
/// Return item.
/// </summary>
public sealed record ReturnItem
{
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }

    [JsonPropertyName("item_name")]
    public string? ItemName { get; init; }

    [JsonPropertyName("model_id")]
    public long? ModelId { get; init; }

    [JsonPropertyName("model_name")]
    public string? ModelName { get; init; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("item_price")]
    public decimal ItemPrice { get; init; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
}

/// <summary>
/// Return user information.
/// </summary>
public sealed record ReturnUser
{
    [JsonPropertyName("user_id")]
    public long UserId { get; init; }

    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonPropertyName("portrait")]
    public string? Portrait { get; init; }
}

/// <summary>
/// Result of return actions.
/// </summary>
public sealed record ReturnActionResult
{
    [JsonPropertyName("return_sn")]
    public string? ReturnSn { get; init; }
}

/// <summary>
/// Result of getting dispute reason.
/// </summary>
public sealed record DisputeReasonResult
{
    [JsonPropertyName("dispute_reason_list")]
    public IReadOnlyList<DisputeReason>? Reasons { get; init; }
}

/// <summary>
/// Dispute reason.
/// </summary>
public sealed record DisputeReason
{
    [JsonPropertyName("dispute_reason_id")]
    public long ReasonId { get; init; }

    [JsonPropertyName("dispute_reason")]
    public string? Reason { get; init; }
}
