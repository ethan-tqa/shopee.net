using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shopee.NET.Authentication;
using Shopee.NET.Exceptions;

namespace Shopee.NET.Http;

/// <summary>
/// HTTP client wrapper that handles Shopee API specifics:
/// signing, timestamps, error handling.
/// </summary>
public sealed class ShopeeHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ShopeeClientOptions _options;
    private readonly ShopeeContext _context;
    private readonly SignatureGenerator _signer;
    private readonly ILogger<ShopeeHttpClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    private static readonly HashSet<string> AuthPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/v2/auth/token/get",
        "/api/v2/auth/access_token/get"
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeHttpClient"/> class.
    /// </summary>
    public ShopeeHttpClient(
        HttpClient httpClient,
        IOptions<ShopeeClientOptions> options,
        ShopeeContext context,
        SignatureGenerator signer,
        ILogger<ShopeeHttpClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _context = context;
        _signer = signer;
        _logger = logger;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
    }

    /// <summary>
    /// Performs a GET request to the Shopee API.
    /// </summary>
    /// <typeparam name="TResponse">The expected response type.</typeparam>
    /// <param name="path">The API path (e.g., /api/v2/product/get_item_list).</param>
    /// <param name="queryParams">Optional query parameters as an anonymous object.</param>
    /// <param name="requiresAuth">Whether the endpoint requires authentication.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized response.</returns>
    public async Task<TResponse> GetAsync<TResponse>(
        string path,
        object? queryParams = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams, requiresAuth);

        LogSendingRequest("GET", url);

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, cancellationToken);
    }

    /// <summary>
    /// Performs a POST request to the Shopee API.
    /// </summary>
    /// <typeparam name="TResponse">The expected response type.</typeparam>
    /// <param name="path">The API path.</param>
    /// <param name="body">The request body.</param>
    /// <param name="requiresAuth">Whether the endpoint requires authentication.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The deserialized response.</returns>
    public async Task<TResponse> PostAsync<TResponse>(
        string path,
        object? body = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams: null, requiresAuth);

        LogSendingRequest("POST", url);

        using var content = body is not null
            ? JsonContent.Create(body, options: _jsonOptions)
            : null;

        using var response = await _httpClient.PostAsync(url, content, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, cancellationToken);
    }

    /// <summary>
    /// Performs a POST request with raw JSON string body.
    /// </summary>
    public async Task<TResponse> PostRawAsync<TResponse>(
        string path,
        string jsonBody,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams: null, requiresAuth);

        LogSendingRequest("POST", url);

        using var content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync(url, content, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, cancellationToken);
    }

    /// <summary>
    /// Performs a POST request and returns raw bytes (for file downloads).
    /// </summary>
    public async Task<byte[]> PostForBytesAsync(
        string path,
        object? body = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams: null, requiresAuth);

        LogSendingRequest("POST", url);

        using var content = body is not null
            ? JsonContent.Create(body, options: _jsonOptions)
            : null;

        using var response = await _httpClient.PostAsync(url, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Performs a POST request with multipart form data (for file uploads).
    /// </summary>
    public async Task<TResponse> PostMultipartAsync<TResponse>(
        string path,
        MultipartFormDataContent content,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams: null, requiresAuth);

        LogSendingRequest("POST (multipart)", url);

        using var response = await _httpClient.PostAsync(url, content, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, cancellationToken);
    }

    private string BuildUrl(string path, object? queryParams, bool requiresAuth)
    {
        // Ensure path starts with /api/v2/
        if (!path.StartsWith("/api/v2/", StringComparison.OrdinalIgnoreCase))
        {
            path = path.TrimStart('/');
            if (path.StartsWith("api/v2/", StringComparison.OrdinalIgnoreCase))
            {
                path = "/" + path;
            }
            else
            {
                path = "/api/v2/" + path;
            }
        }

        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        string? accessToken = null;
        long? shopId = null;

        // Determine if this is an auth endpoint (doesn't include access_token/shop_id in signature)
        var isAuthEndpoint = AuthPaths.Contains(path);

        if (requiresAuth && !isAuthEndpoint)
        {
            if (!_context.IsAuthenticated)
                throw new ShopeeAuthException("Shop credentials not set. Call SetShopCredentials first.");

            accessToken = _context.AccessToken;
            shopId = _context.ShopId;
        }

        var sign = _signer.GenerateSignature(path, timestamp, accessToken, shopId);

        var queryBuilder = new QueryStringBuilder()
            .Add("partner_id", _options.PartnerId)
            .Add("timestamp", timestamp)
            .Add("sign", sign);

        if (requiresAuth && !isAuthEndpoint)
        {
            queryBuilder
                .Add("access_token", accessToken!)
                .Add("shop_id", shopId!.Value);
        }

        // Add custom query parameters
        if (queryParams is not null)
        {
            queryBuilder.AddFromObject(queryParams);
        }

        return $"{_options.BaseUrl}{path}?{queryBuilder}";
    }

    private async Task<TResponse> HandleResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        LogReceivedResponse((int)response.StatusCode, json.Length);

        // Try to parse as Shopee API response
        ShopeeApiResponse<TResponse>? apiResponse;
        try
        {
            apiResponse = JsonSerializer.Deserialize<ShopeeApiResponse<TResponse>>(json, _jsonOptions);
        }
        catch (JsonException ex)
        {
            throw new ShopeeException($"Failed to deserialize API response: {ex.Message}", ex);
        }

        if (apiResponse is null)
        {
            throw new ShopeeException("Failed to deserialize API response");
        }

        // Check for errors
        if (!string.IsNullOrEmpty(apiResponse.Error))
        {
            throw CreateException(apiResponse.Error, apiResponse.Message, apiResponse.RequestId);
        }

        // Return the response data
        if (apiResponse.Response is not null)
        {
            return apiResponse.Response;
        }

        // Some endpoints return the data directly without a "response" wrapper
        // Try to deserialize the entire JSON as TResponse
        try
        {
            var directResponse = JsonSerializer.Deserialize<TResponse>(json, _jsonOptions);
            if (directResponse is not null)
            {
                return directResponse;
            }
        }
        catch
        {
            // Ignore and fall through to exception
        }

        throw new ShopeeException("API response contained no data");
    }

    private static ShopeeException CreateException(string errorCode, string? message, string? requestId)
    {
        // Authorization errors
        var authErrors = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "error_auth",
            "invalid_code",
            "invalid_access_token",
            "invalid_acceess_token", // Typo in Shopee API
            "refresh_token_expired",
            "error_not_auth"
        };

        if (authErrors.Contains(errorCode))
        {
            return new ShopeeAuthException(message ?? $"Authentication failed: {errorCode}");
        }

        // Rate limit errors
        if (errorCode.Contains("rate_limit", StringComparison.OrdinalIgnoreCase) ||
            errorCode.Contains("too_many", StringComparison.OrdinalIgnoreCase))
        {
            return new ShopeeRateLimitException(message ?? "Rate limit exceeded");
        }

        return new ShopeeApiException(errorCode, message, requestId);
    }

    private void LogSendingRequest(string method, string url)
    {
        _logger.LogDebug("Sending {Method} request to {Url}", method, url);
    }

    private void LogReceivedResponse(int statusCode, int length)
    {
        _logger.LogDebug("Received response: {StatusCode}, {Length} bytes", statusCode, length);
    }
}
