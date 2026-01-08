using System.Text.Json.Serialization;

namespace Shopee.NET.Authentication.Models;

/// <summary>
/// Contains OAuth2 token information returned from Shopee.
/// </summary>
public sealed record TokenResponse
{
    /// <summary>
    /// Gets the access token for API calls.
    /// </summary>
    public required string AccessToken { get; init; }

    /// <summary>
    /// Gets the refresh token for obtaining new access tokens.
    /// Note: Refresh tokens are single-use. Store the new refresh token after each refresh.
    /// </summary>
    public required string RefreshToken { get; init; }

    /// <summary>
    /// Gets the time span until the access token expires.
    /// </summary>
    public required TimeSpan ExpiresIn { get; init; }

    /// <summary>
    /// Gets the shop ID associated with the token.
    /// </summary>
    public long ShopId { get; init; }

    /// <summary>
    /// Gets the merchant ID if this is a merchant-level token.
    /// </summary>
    public long? MerchantId { get; init; }

    /// <summary>
    /// Calculates the token expiration time from now.
    /// </summary>
    public DateTimeOffset ExpiresAt => DateTimeOffset.UtcNow.Add(ExpiresIn);

    /// <summary>
    /// Returns true if the token should be refreshed (within 10 minutes of expiry).
    /// </summary>
    public bool ShouldRefresh => ExpiresAt <= DateTimeOffset.UtcNow.AddMinutes(10);
}

/// <summary>
/// Internal model for parsing token API responses.
/// </summary>
internal sealed record TokenApiResponse
{
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("access_token")]
    public string? AccessToken { get; init; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; init; }

    [JsonPropertyName("expire_in")]
    public int ExpireIn { get; init; }

    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }

    [JsonPropertyName("merchant_id")]
    public long? MerchantId { get; init; }

    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }
}
