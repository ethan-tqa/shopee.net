namespace Shopee.NET.Exceptions;

/// <summary>
/// Base exception for all Shopee SDK errors.
/// </summary>
public class ShopeeException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ShopeeException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="inner">The inner exception.</param>
    public ShopeeException(string message, Exception inner) : base(message, inner) { }
}
