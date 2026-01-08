using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Shopee.NET.Authentication.Models;
using Shopee.NET.Exceptions;
using Shopee.NET.Http;

namespace Shopee.NET.Authentication;

/// <summary>
/// Handles OAuth2 authentication flow with Shopee.
/// </summary>
public sealed class ShopeeAuthenticator
{
    private readonly HttpClient _httpClient;
    private readonly ShopeeClientOptions _options;
    private readonly SignatureGenerator _signer;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeAuthenticator"/> class.
    /// </summary>
    public ShopeeAuthenticator(
        HttpClient httpClient,
        IOptions<ShopeeClientOptions> options,
        SignatureGenerator signer)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _signer = signer;
    }

    /// <summary>
    /// Generates the authorization URL to redirect users for shop authorization.
    /// </summary>
    /// <param name="redirectUri">URL to redirect after authorization.</param>
    /// <param name="state">Optional state parameter for CSRF protection.</param>
    /// <returns>The authorization URL.</returns>
    public string GetAuthorizationUrl(string redirectUri, string? state = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(redirectUri);

        const string path = "/api/v2/shop/auth_partner";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var sign = _signer.GenerateSignature(path, timestamp);

        var query = new QueryStringBuilder()
            .Add("partner_id", _options.PartnerId)
            .Add("timestamp", timestamp)
            .Add("sign", sign)
            .Add("redirect", redirectUri);

        if (!string.IsNullOrEmpty(state))
            query.Add("state", state);

        return $"{_options.BaseUrl}{path}?{query}";
    }

    /// <summary>
    /// Generates the authorization URL for main account authorization.
    /// </summary>
    /// <param name="redirectUri">URL to redirect after authorization.</param>
    /// <param name="state">Optional state parameter for CSRF protection.</param>
    /// <returns>The authorization URL.</returns>
    public string GetMainAccountAuthorizationUrl(string redirectUri, string? state = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(redirectUri);

        const string path = "/api/v2/shop/auth_partner";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var sign = _signer.GenerateSignature(path, timestamp);

        var query = new QueryStringBuilder()
            .Add("partner_id", _options.PartnerId)
            .Add("timestamp", timestamp)
            .Add("sign", sign)
            .Add("redirect", redirectUri)
            .Add("main_account", 1);

        if (!string.IsNullOrEmpty(state))
            query.Add("state", state);

        return $"{_options.BaseUrl}{path}?{query}";
    }

    /// <summary>
    /// Exchanges authorization code for access and refresh tokens.
    /// </summary>
    /// <param name="code">The authorization code from the callback.</param>
    /// <param name="shopId">The shop ID from the callback.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The token response containing access and refresh tokens.</returns>
    public async Task<TokenResponse> GetAccessTokenAsync(
        string code,
        long shopId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shopId);

        const string path = "/api/v2/auth/token/get";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var sign = _signer.GenerateSignature(path, timestamp);

        var url = $"{_options.BaseUrl}{path}?partner_id={_options.PartnerId}&timestamp={timestamp}&sign={sign}";

        var requestBody = new
        {
            code,
            shop_id = shopId,
            partner_id = _options.PartnerId
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, JsonOptions, cancellationToken);
        return await ParseTokenResponseAsync(response, cancellationToken);
    }

    /// <summary>
    /// Exchanges authorization code for main account tokens.
    /// </summary>
    /// <param name="code">The authorization code from the callback.</param>
    /// <param name="mainAccountId">The main account ID from the callback.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The token response containing access and refresh tokens.</returns>
    public async Task<TokenResponse> GetMainAccountAccessTokenAsync(
        string code,
        long mainAccountId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(mainAccountId);

        const string path = "/api/v2/auth/token/get";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var sign = _signer.GenerateSignature(path, timestamp);

        var url = $"{_options.BaseUrl}{path}?partner_id={_options.PartnerId}&timestamp={timestamp}&sign={sign}";

        var requestBody = new
        {
            code,
            main_account_id = mainAccountId,
            partner_id = _options.PartnerId
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, JsonOptions, cancellationToken);
        return await ParseTokenResponseAsync(response, cancellationToken);
    }

    /// <summary>
    /// Refreshes an expired access token using the refresh token.
    /// Note: Refresh tokens are single-use. The response will contain a new refresh token.
    /// </summary>
    /// <param name="refreshToken">The current refresh token.</param>
    /// <param name="shopId">The shop ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The token response containing new access and refresh tokens.</returns>
    public async Task<TokenResponse> RefreshTokenAsync(
        string refreshToken,
        long shopId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(shopId);

        const string path = "/api/v2/auth/access_token/get";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var sign = _signer.GenerateSignature(path, timestamp);

        var url = $"{_options.BaseUrl}{path}?partner_id={_options.PartnerId}&timestamp={timestamp}&sign={sign}";

        var requestBody = new
        {
            refresh_token = refreshToken,
            shop_id = shopId,
            partner_id = _options.PartnerId
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, JsonOptions, cancellationToken);
        return await ParseTokenResponseAsync(response, cancellationToken);
    }

    /// <summary>
    /// Refreshes an expired main account access token using the refresh token.
    /// </summary>
    /// <param name="refreshToken">The current refresh token.</param>
    /// <param name="merchantId">The merchant ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The token response containing new access and refresh tokens.</returns>
    public async Task<TokenResponse> RefreshMerchantTokenAsync(
        string refreshToken,
        long merchantId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(merchantId);

        const string path = "/api/v2/auth/access_token/get";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var sign = _signer.GenerateSignature(path, timestamp);

        var url = $"{_options.BaseUrl}{path}?partner_id={_options.PartnerId}&timestamp={timestamp}&sign={sign}";

        var requestBody = new
        {
            refresh_token = refreshToken,
            merchant_id = merchantId,
            partner_id = _options.PartnerId
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, JsonOptions, cancellationToken);
        return await ParseTokenResponseAsync(response, cancellationToken);
    }

    private static async Task<TokenResponse> ParseTokenResponseAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        TokenApiResponse? result;
        try
        {
            result = JsonSerializer.Deserialize<TokenApiResponse>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new ShopeeException($"Failed to parse token response: {ex.Message}", ex);
        }

        if (result is null)
        {
            throw new ShopeeException("Failed to parse token response");
        }

        if (!string.IsNullOrEmpty(result.Error))
        {
            throw new ShopeeAuthException(result.Message ?? result.Error);
        }

        if (string.IsNullOrEmpty(result.AccessToken))
        {
            throw new ShopeeException("No access token in response");
        }

        if (string.IsNullOrEmpty(result.RefreshToken))
        {
            throw new ShopeeException("No refresh token in response");
        }

        return new TokenResponse
        {
            AccessToken = result.AccessToken,
            RefreshToken = result.RefreshToken,
            ExpiresIn = TimeSpan.FromSeconds(result.ExpireIn),
            ShopId = result.ShopId,
            MerchantId = result.MerchantId
        };
    }
}
