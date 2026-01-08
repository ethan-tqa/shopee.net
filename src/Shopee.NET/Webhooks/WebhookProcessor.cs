using System.Text.Json;
using Shopee.NET.Authentication;
using Shopee.NET.Exceptions;

namespace Shopee.NET.Webhooks;

/// <summary>
/// Processes and validates incoming Shopee webhooks.
/// </summary>
public sealed class WebhookProcessor
{
    private readonly SignatureGenerator _signer;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="WebhookProcessor"/> class.
    /// </summary>
    /// <param name="signer">The signature generator.</param>
    public WebhookProcessor(SignatureGenerator signer)
    {
        _signer = signer;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Verifies the webhook signature using the full URL and payload.
    /// Format: {webhook_url}|{payload}
    /// </summary>
    /// <param name="webhookUrl">The full URL of the webhook endpoint.</param>
    /// <param name="payload">Raw webhook payload (request body).</param>
    /// <param name="signature">Signature from Authorization header.</param>
    /// <returns>True if signature is valid.</returns>
    public bool VerifySignature(string webhookUrl, string payload, string signature)
    {
        if (string.IsNullOrEmpty(webhookUrl) || string.IsNullOrEmpty(signature))
            return false;

        var expectedSignature = _signer.GenerateWebhookSignature(webhookUrl, payload);
        return string.Equals(expectedSignature, signature, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Verifies the webhook signature using only the payload.
    /// Use this if you need a simpler signature check.
    /// </summary>
    /// <param name="payload">Raw webhook payload (request body).</param>
    /// <param name="signature">Signature from Authorization header.</param>
    /// <returns>True if signature is valid.</returns>
    public bool VerifyPayloadSignature(string payload, string signature)
    {
        if (string.IsNullOrEmpty(payload) || string.IsNullOrEmpty(signature))
            return false;

        var expectedSignature = _signer.GeneratePayloadSignature(payload);
        return string.Equals(expectedSignature, signature, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Parses the webhook payload without signature verification.
    /// </summary>
    /// <param name="payload">Raw webhook payload (request body).</param>
    /// <returns>The parsed webhook payload.</returns>
    /// <exception cref="ShopeeException">Thrown when parsing fails.</exception>
    public WebhookPayload Parse(string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);

        try
        {
            return JsonSerializer.Deserialize<WebhookPayload>(payload, _jsonOptions)
                ?? throw new ShopeeException("Failed to parse webhook payload");
        }
        catch (JsonException ex)
        {
            throw new ShopeeException($"Failed to parse webhook payload: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Verifies signature and parses the webhook payload.
    /// Throws if signature is invalid.
    /// </summary>
    /// <param name="webhookUrl">The full URL of the webhook endpoint.</param>
    /// <param name="payload">Raw webhook payload (request body).</param>
    /// <param name="signature">Signature from Authorization header.</param>
    /// <returns>The parsed webhook payload.</returns>
    /// <exception cref="ShopeeAuthException">Thrown when signature is invalid.</exception>
    public WebhookPayload ParseAndVerify(string webhookUrl, string payload, string signature)
    {
        if (!VerifySignature(webhookUrl, payload, signature))
            throw new ShopeeAuthException("Invalid webhook signature");

        return Parse(payload);
    }

    /// <summary>
    /// Extracts typed data from the webhook payload.
    /// </summary>
    /// <typeparam name="T">The expected data type.</typeparam>
    /// <param name="payload">The webhook payload.</param>
    /// <returns>The deserialized data, or null if no data.</returns>
    public T? GetData<T>(WebhookPayload payload) where T : class
    {
        if (payload.Data is null || payload.Data.Value.ValueKind == JsonValueKind.Null)
            return null;

        try
        {
            return payload.Data.Value.Deserialize<T>(_jsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Gets the raw JSON data from the webhook payload as a string.
    /// </summary>
    /// <param name="payload">The webhook payload.</param>
    /// <returns>The raw JSON string, or null if no data.</returns>
    public string? GetRawData(WebhookPayload payload)
    {
        if (payload.Data is null || payload.Data.Value.ValueKind == JsonValueKind.Null)
            return null;

        return payload.Data.Value.GetRawText();
    }
}
