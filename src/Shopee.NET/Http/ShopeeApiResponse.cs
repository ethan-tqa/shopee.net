using System.Text.Json.Serialization;

namespace Shopee.NET.Http;

/// <summary>
/// Generic wrapper for Shopee API responses.
/// </summary>
/// <typeparam name="T">The type of the response data.</typeparam>
internal sealed record ShopeeApiResponse<T>
{
    /// <summary>
    /// Gets the error code, if any.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// Gets the error message, if any.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Gets the request ID for debugging.
    /// </summary>
    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }

    /// <summary>
    /// Gets the response data.
    /// </summary>
    [JsonPropertyName("response")]
    public T? Response { get; init; }

    /// <summary>
    /// Gets any warning message.
    /// </summary>
    [JsonPropertyName("warning")]
    public string? Warning { get; init; }
}
