namespace Shopee.NET.Exceptions;

/// <summary>
/// Thrown when the Shopee API returns an error response.
/// </summary>
public sealed class ShopeeApiException : ShopeeException
{
    /// <summary>
    /// Gets the error code returned by the Shopee API.
    /// </summary>
    public string ErrorCode { get; }

    /// <summary>
    /// Gets the request ID for debugging with Shopee support.
    /// </summary>
    public string? RequestId { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeApiException"/> class.
    /// </summary>
    /// <param name="errorCode">The error code from the API.</param>
    /// <param name="message">The error message.</param>
    /// <param name="requestId">The request ID for debugging.</param>
    public ShopeeApiException(string errorCode, string? message, string? requestId)
        : base(message ?? $"API error: {errorCode}")
    {
        ErrorCode = errorCode;
        RequestId = requestId;
    }
}
