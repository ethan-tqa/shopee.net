namespace Shopee.NET;

/// <summary>
/// Holds the current shop context for API requests.
/// Thread-safe for use in scoped DI scenarios.
/// </summary>
public sealed class ShopeeContext
{
    private long _shopId;
    private string? _accessToken;
    private readonly object _lock = new();

    /// <summary>
    /// Gets the current shop ID.
    /// </summary>
    public long ShopId
    {
        get { lock (_lock) return _shopId; }
    }

    /// <summary>
    /// Gets the current access token.
    /// </summary>
    public string? AccessToken
    {
        get { lock (_lock) return _accessToken; }
    }

    /// <summary>
    /// Gets whether shop credentials are set.
    /// </summary>
    public bool IsAuthenticated
    {
        get { lock (_lock) return !string.IsNullOrEmpty(_accessToken); }
    }

    /// <summary>
    /// Sets the shop credentials for API requests.
    /// </summary>
    /// <param name="shopId">The shop ID.</param>
    /// <param name="accessToken">The access token.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when shopId is zero or negative.</exception>
    /// <exception cref="ArgumentException">Thrown when accessToken is null or whitespace.</exception>
    public void SetCredentials(long shopId, string accessToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shopId);
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);

        lock (_lock)
        {
            _shopId = shopId;
            _accessToken = accessToken;
        }
    }

    /// <summary>
    /// Clears the current shop credentials.
    /// </summary>
    public void Clear()
    {
        lock (_lock)
        {
            _shopId = 0;
            _accessToken = null;
        }
    }
}
