using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Shopee.NET.Authentication;

/// <summary>
/// Generates HMAC-SHA256 signatures for Shopee API requests.
/// </summary>
public sealed class SignatureGenerator
{
    private readonly byte[] _keyBytes;
    private readonly long _partnerId;

    /// <summary>
    /// Initializes a new instance of the <see cref="SignatureGenerator"/> class.
    /// </summary>
    /// <param name="options">The Shopee client options.</param>
    /// <exception cref="ArgumentNullException">Thrown when options is null.</exception>
    /// <exception cref="ArgumentException">Thrown when PartnerKey is null or whitespace.</exception>
    public SignatureGenerator(IOptions<ShopeeClientOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options?.Value);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.Value.PartnerKey);

        _partnerId = options.Value.PartnerId;
        _keyBytes = Encoding.UTF8.GetBytes(options.Value.PartnerKey);
    }

    /// <summary>
    /// Generates signature for API request.
    /// Base string format: {partner_id}{path}{timestamp}{access_token}{shop_id}
    /// </summary>
    /// <param name="apiPath">The API path (e.g., /api/v2/product/get_item_list).</param>
    /// <param name="timestamp">Unix timestamp in seconds.</param>
    /// <param name="accessToken">The access token (optional, excluded for auth endpoints).</param>
    /// <param name="shopId">The shop ID (optional, excluded for auth endpoints).</param>
    /// <returns>The HMAC-SHA256 signature as a lowercase hex string.</returns>
    /// <exception cref="ArgumentException">Thrown when apiPath is null or whitespace.</exception>
    public string GenerateSignature(
        string apiPath,
        long timestamp,
        string? accessToken = null,
        long? shopId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiPath);

        var baseString = new StringBuilder()
            .Append(_partnerId)
            .Append(apiPath)
            .Append(timestamp);

        // Only append access_token and shop_id if provided (not for auth endpoints)
        if (!string.IsNullOrEmpty(accessToken))
            baseString.Append(accessToken);

        if (shopId.HasValue && shopId.Value > 0)
            baseString.Append(shopId.Value);

        return ComputeHmacSha256(baseString.ToString());
    }

    /// <summary>
    /// Generates signature for webhook verification.
    /// Format: {webhook_url}|{payload}
    /// </summary>
    /// <param name="webhookUrl">The webhook URL.</param>
    /// <param name="payload">The raw webhook payload (request body).</param>
    /// <returns>The HMAC-SHA256 signature as a lowercase hex string.</returns>
    /// <exception cref="ArgumentException">Thrown when webhookUrl is null or whitespace.</exception>
    public string GenerateWebhookSignature(string webhookUrl, string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(webhookUrl);

        var stringToBeSigned = $"{webhookUrl}|{payload ?? string.Empty}";
        return ComputeHmacSha256(stringToBeSigned);
    }

    /// <summary>
    /// Generates signature for webhook payload only (simpler variant).
    /// </summary>
    /// <param name="payload">The raw webhook payload (request body).</param>
    /// <returns>The HMAC-SHA256 signature as a lowercase hex string.</returns>
    public string GeneratePayloadSignature(string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        return ComputeHmacSha256(payload);
    }

    private string ComputeHmacSha256(string data)
    {
        using var hmac = new HMACSHA256(_keyBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
