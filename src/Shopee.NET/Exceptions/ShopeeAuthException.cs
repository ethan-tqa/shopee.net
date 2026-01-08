namespace Shopee.NET.Exceptions;

/// <summary>
/// Thrown when authentication fails or credentials are invalid.
/// This includes invalid access tokens, expired tokens, or invalid authorization codes.
/// </summary>
public sealed class ShopeeAuthException : ShopeeException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeAuthException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ShopeeAuthException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeAuthException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="inner">The inner exception.</param>
    public ShopeeAuthException(string message, Exception inner) : base(message, inner) { }
}
