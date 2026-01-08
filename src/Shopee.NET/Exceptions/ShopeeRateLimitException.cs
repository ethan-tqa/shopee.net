namespace Shopee.NET.Exceptions;

/// <summary>
/// Thrown when API rate limits are exceeded.
/// </summary>
public sealed class ShopeeRateLimitException : ShopeeException
{
    /// <summary>
    /// Gets the suggested time to wait before retrying, if provided by the API.
    /// </summary>
    public TimeSpan? RetryAfter { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeRateLimitException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ShopeeRateLimitException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeRateLimitException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="retryAfter">The suggested time to wait before retrying.</param>
    public ShopeeRateLimitException(string message, TimeSpan retryAfter) : base(message)
    {
        RetryAfter = retryAfter;
    }
}
