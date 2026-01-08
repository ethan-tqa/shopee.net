# Shopee .NET SDK Translation Plan (Revised)

## Overview

This document outlines the plan to translate the EcomPHP/shopee-php library into a modern C# .NET 8 library optimized for ASP.NET Core applications. This revision focuses on a reduced API surface, simplified architecture without interfaces, and idiomatic C# patterns.

---

## 1. Scope Definition

### 1.1 Included API Modules

| Module | Access Level | Description |
|--------|--------------|-------------|
| **Product** | Read-only | Item listing, details, categories, attributes |
| **Order** | Full CRUD | Order management, cancellation, fulfillment |
| **Logistics** | Full CRUD | Shipping channels, tracking, waybills |
| **Shop** | Full CRUD | Shop info, settings, performance metrics |
| **Payment** | Read-only | Wallet transactions, payout details |
| **MediaSpace** | Read-only | Retrieve uploaded images/videos |
| **Returns** | Full CRUD | Return/refund processing |
| **Push** | Full CRUD | Webhook/push notification configuration |
| **Public** | Read-only | Public API (shop categories, regions) |

### 1.2 Core Infrastructure (Included)

- OAuth2 Authentication (full flow)
- Webhook verification and parsing
- Exception handling hierarchy
- HTTP client with retry/timeout
- Request signing (HMAC-SHA256)

### 1.3 Excluded Modules

Discount, BundleDeal, AddOnDeal, Voucher, FollowPrize, TopPicks, ShopCategory, AccountHealth, Ads, SellerChat, Merchant, FirstMile, GlobalProduct

---

## 2. Technology Stack

| Component | Choice | Rationale |
|-----------|--------|-----------|
| **Target Framework** | .NET 8.0 | LTS, performance, modern features |
| **HTTP** | `HttpClient` + `IHttpClientFactory` | Connection pooling, lifetime management |
| **JSON** | `System.Text.Json` | Performance, native, source generators |
| **Async** | `async/await` throughout | Non-blocking I/O |
| **Resilience** | `Microsoft.Extensions.Http.Resilience` | Built-in .NET 8 resilience |
| **Logging** | `Microsoft.Extensions.Logging` | Standard abstraction |
| **Testing** | xUnit + NSubstitute | Modern, expressive |

---

## 3. Project Structure

```
Shopee.NET/
├── src/
│   └── Shopee.NET/
│       ├── Shopee.NET.csproj
│       │
│       ├── ShopeeClient.cs                    # Main entry point
│       ├── ShopeeClientOptions.cs             # Configuration
│       ├── ShopeeContext.cs                   # Per-request shop context
│       │
│       ├── Authentication/
│       │   ├── ShopeeAuthenticator.cs         # OAuth2 implementation
│       │   ├── SignatureGenerator.cs          # HMAC-SHA256 signing
│       │   └── Models/
│       │       ├── TokenResponse.cs
│       │       └── AuthorizationResult.cs
│       │
│       ├── Http/
│       │   ├── ShopeeHttpClient.cs            # HTTP wrapper
│       │   ├── ShopeeRequestBuilder.cs        # Fluent request building
│       │   └── ShopeeApiResponse.cs           # Generic response wrapper
│       │
│       ├── Resources/
│       │   ├── ProductResource.cs
│       │   ├── OrderResource.cs
│       │   ├── LogisticsResource.cs
│       │   ├── ShopResource.cs
│       │   ├── PaymentResource.cs
│       │   ├── MediaSpaceResource.cs
│       │   ├── ReturnsResource.cs
│       │   ├── PushResource.cs
│       │   └── PublicResource.cs
│       │
│       ├── Models/
│       │   ├── Common/
│       │   │   ├── PagedResult.cs
│       │   │   ├── ShopeeError.cs
│       │   │   └── Pagination.cs
│       │   ├── Products/
│       │   │   ├── Product.cs
│       │   │   ├── ProductListRequest.cs
│       │   │   ├── ProductCategory.cs
│       │   │   └── ...
│       │   ├── Orders/
│       │   ├── Logistics/
│       │   ├── Shop/
│       │   ├── Payment/
│       │   ├── Media/
│       │   ├── Returns/
│       │   └── Push/
│       │
│       ├── Webhooks/
│       │   ├── WebhookProcessor.cs
│       │   ├── WebhookPayload.cs
│       │   └── WebhookEventType.cs
│       │
│       ├── Exceptions/
│       │   ├── ShopeeException.cs
│       │   ├── ShopeeAuthException.cs
│       │   ├── ShopeeApiException.cs
│       │   └── ShopeeRateLimitException.cs
│       │
│       └── Extensions/
│           ├── ServiceCollectionExtensions.cs
│           └── JsonExtensions.cs
│
├── tests/
│   └── Shopee.NET.Tests/
│       ├── Unit/
│       └── Integration/
│
├── samples/
│   └── Shopee.WebApp.Sample/
│
└── Shopee.NET.sln
```

---

## 4. Architecture Design

### 4.1 Design Principles

| Principle | Implementation |
|-----------|----------------|
| **No interfaces for resources** | Direct class instantiation, simplifies DI |
| **Immutable models** | Use `record` types with `init` properties |
| **Fail-fast validation** | Validate inputs early, throw `ArgumentException` |
| **Async-only API** | No synchronous methods (avoids deadlocks) |
| **Nullable reference types** | Enabled, explicit nullability |
| **Central configuration** | `IOptions<T>` pattern |
| **Structured logging** | Use `LoggerMessage` source generators |

### 4.2 Class Diagram (Simplified)

```
┌─────────────────────────────────────────────────────────────┐
│                      ShopeeClient                           │
│─────────────────────────────────────────────────────────────│
│ + Auth: ShopeeAuthenticator                                 │
│ + Products: ProductResource                                 │
│ + Orders: OrderResource                                     │
│ + Logistics: LogisticsResource                              │
│ + Shop: ShopResource                                        │
│ + Payment: PaymentResource                                  │
│ + Media: MediaSpaceResource                                 │
│ + Returns: ReturnsResource                                  │
│ + Push: PushResource                                        │
│ + Public: PublicResource                                    │
│ + Webhooks: WebhookProcessor                                │
│─────────────────────────────────────────────────────────────│
│ + SetShopCredentials(shopId, accessToken): void             │
│ + ClearCredentials(): void                                  │
└─────────────────────────────────────────────────────────────┘
                              │
                              │ uses
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    ShopeeHttpClient                         │
│─────────────────────────────────────────────────────────────│
│ - _httpClient: HttpClient                                   │
│ - _options: ShopeeClientOptions                             │
│ - _signer: SignatureGenerator                               │
│ - _context: ShopeeContext                                   │
│─────────────────────────────────────────────────────────────│
│ + GetAsync<T>(path, queryParams): Task<T>                   │
│ + PostAsync<T>(path, body): Task<T>                         │
└─────────────────────────────────────────────────────────────┘
```

---

## 5. Core Implementation

### 5.1 Configuration Options

```csharp
namespace Shopee.NET;

/// <summary>
/// Configuration options for the Shopee API client.
/// </summary>
public sealed class ShopeeClientOptions
{
    /// <summary>
    /// Partner ID assigned by Shopee Open Platform.
    /// </summary>
    public required long PartnerId { get; init; }
    
    /// <summary>
    /// Partner key (secret) for signing requests.
    /// </summary>
    public required string PartnerKey { get; init; }
    
    /// <summary>
    /// Whether to use the sandbox environment. Default: false.
    /// </summary>
    public bool UseSandbox { get; init; }
    
    /// <summary>
    /// HTTP request timeout. Default: 30 seconds.
    /// </summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
    
    /// <summary>
    /// Maximum retry attempts for transient failures. Default: 3.
    /// </summary>
    public int MaxRetryAttempts { get; init; } = 3;
    
    /// <summary>
    /// Base URL determined by environment.
    /// </summary>
    public string BaseUrl => UseSandbox
        ? "https://partner.test-stable.shopeemobile.com"
        : "https://partner.shopeemobile.com";
}
```

### 5.2 Shop Context (Per-Request State)

```csharp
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
    
    public long ShopId
    {
        get { lock (_lock) return _shopId; }
    }
    
    public string? AccessToken
    {
        get { lock (_lock) return _accessToken; }
    }
    
    public bool IsAuthenticated
    {
        get { lock (_lock) return !string.IsNullOrEmpty(_accessToken); }
    }
    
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
    
    public void Clear()
    {
        lock (_lock)
        {
            _shopId = 0;
            _accessToken = null;
        }
    }
}
```

### 5.3 Signature Generator

```csharp
namespace Shopee.NET.Authentication;

using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Generates HMAC-SHA256 signatures for Shopee API requests.
/// </summary>
public sealed class SignatureGenerator
{
    private readonly byte[] _keyBytes;
    private readonly long _partnerId;
    
    public SignatureGenerator(ShopeeClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.PartnerKey);
        
        _partnerId = options.PartnerId;
        _keyBytes = Encoding.UTF8.GetBytes(options.PartnerKey);
    }
    
    /// <summary>
    /// Generates signature for API request.
    /// Base string format: {partner_id}{path}{timestamp}{access_token}{shop_id}
    /// </summary>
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
        
        if (!string.IsNullOrEmpty(accessToken))
            baseString.Append(accessToken);
        
        if (shopId.HasValue && shopId.Value > 0)
            baseString.Append(shopId.Value);
        
        return ComputeHmacSha256(baseString.ToString());
    }
    
    /// <summary>
    /// Generates signature for webhook verification.
    /// </summary>
    public string GenerateWebhookSignature(string payload)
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
```

### 5.4 HTTP Client Wrapper

```csharp
namespace Shopee.NET.Http;

using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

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
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
    }
    
    public async Task<TResponse> GetAsync<TResponse>(
        string path,
        object? queryParams = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams, requiresAuth);
        
        Log.SendingRequest(_logger, "GET", url);
        
        using var response = await _httpClient.GetAsync(url, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, cancellationToken);
    }
    
    public async Task<TResponse> PostAsync<TResponse>(
        string path,
        object? body = null,
        bool requiresAuth = true,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUrl(path, queryParams: null, requiresAuth);
        
        Log.SendingRequest(_logger, "POST", url);
        
        using var content = body is not null
            ? JsonContent.Create(body, options: _jsonOptions)
            : null;
        
        using var response = await _httpClient.PostAsync(url, content, cancellationToken);
        return await HandleResponseAsync<TResponse>(response, cancellationToken);
    }
    
    private string BuildUrl(string path, object? queryParams, bool requiresAuth)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        
        string? accessToken = null;
        long? shopId = null;
        
        if (requiresAuth)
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
        
        if (requiresAuth)
        {
            queryBuilder
                .Add("access_token", accessToken!)
                .Add("shop_id", shopId!.Value);
        }
        
        // Add custom query parameters
        if (queryParams is not null)
        {
            foreach (var prop in queryParams.GetType().GetProperties())
            {
                var value = prop.GetValue(queryParams);
                if (value is not null)
                {
                    var name = JsonNamingPolicy.SnakeCaseLower.ConvertName(prop.Name);
                    queryBuilder.Add(name, value);
                }
            }
        }
        
        return $"{_options.BaseUrl}{path}?{queryBuilder}";
    }
    
    private async Task<TResponse> HandleResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var json = await response.Content.ReadAsStringAsync(cancellationToken);
        
        Log.ReceivedResponse(_logger, (int)response.StatusCode, json.Length);
        
        // Shopee always returns 200, errors are in the response body
        var apiResponse = JsonSerializer.Deserialize<ShopeeApiResponse<TResponse>>(json, _jsonOptions)
            ?? throw new ShopeeException("Failed to deserialize API response");
        
        if (!string.IsNullOrEmpty(apiResponse.Error))
        {
            throw apiResponse.Error switch
            {
                "error_auth" => new ShopeeAuthException(apiResponse.Message ?? "Authentication failed"),
                "error_rate_limit" => new ShopeeRateLimitException(apiResponse.Message ?? "Rate limit exceeded"),
                _ => new ShopeeApiException(apiResponse.Error, apiResponse.Message, apiResponse.RequestId)
            };
        }
        
        return apiResponse.Response 
            ?? throw new ShopeeException("API response contained no data");
    }
    
    // High-performance logging using source generators
    private static partial class Log
    {
        [LoggerMessage(Level = LogLevel.Debug, Message = "Sending {Method} request to {Url}")]
        public static partial void SendingRequest(ILogger logger, string method, string url);
        
        [LoggerMessage(Level = LogLevel.Debug, Message = "Received response: {StatusCode}, {Length} bytes")]
        public static partial void ReceivedResponse(ILogger logger, int statusCode, int length);
    }
}

/// <summary>
/// Generic wrapper for Shopee API responses.
/// </summary>
internal sealed record ShopeeApiResponse<T>
{
    [JsonPropertyName("error")]
    public string? Error { get; init; }
    
    [JsonPropertyName("message")]
    public string? Message { get; init; }
    
    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }
    
    [JsonPropertyName("response")]
    public T? Response { get; init; }
}
```

### 5.5 Query String Builder Utility

```csharp
namespace Shopee.NET.Http;

using System.Text;
using System.Web;

internal sealed class QueryStringBuilder
{
    private readonly List<(string Key, string Value)> _params = [];
    
    public QueryStringBuilder Add(string key, object value)
    {
        var stringValue = value switch
        {
            bool b => b ? "true" : "false",
            DateTime dt => new DateTimeOffset(dt).ToUnixTimeSeconds().ToString(),
            DateTimeOffset dto => dto.ToUnixTimeSeconds().ToString(),
            IEnumerable<object> list => string.Join(",", list),
            _ => value.ToString() ?? string.Empty
        };
        
        _params.Add((key, stringValue));
        return this;
    }
    
    public override string ToString()
    {
        return string.Join("&", _params.Select(p => 
            $"{HttpUtility.UrlEncode(p.Key)}={HttpUtility.UrlEncode(p.Value)}"));
    }
}
```

### 5.6 Exception Hierarchy

```csharp
namespace Shopee.NET.Exceptions;

/// <summary>
/// Base exception for all Shopee SDK errors.
/// </summary>
public class ShopeeException : Exception
{
    public ShopeeException(string message) : base(message) { }
    public ShopeeException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>
/// Thrown when authentication fails or credentials are invalid.
/// </summary>
public sealed class ShopeeAuthException : ShopeeException
{
    public ShopeeAuthException(string message) : base(message) { }
}

/// <summary>
/// Thrown when the Shopee API returns an error response.
/// </summary>
public sealed class ShopeeApiException : ShopeeException
{
    public string ErrorCode { get; }
    public string? RequestId { get; }
    
    public ShopeeApiException(string errorCode, string? message, string? requestId)
        : base(message ?? $"API error: {errorCode}")
    {
        ErrorCode = errorCode;
        RequestId = requestId;
    }
}

/// <summary>
/// Thrown when API rate limits are exceeded.
/// </summary>
public sealed class ShopeeRateLimitException : ShopeeException
{
    public TimeSpan? RetryAfter { get; init; }
    
    public ShopeeRateLimitException(string message) : base(message) { }
}
```

### 5.7 Authenticator

```csharp
namespace Shopee.NET.Authentication;

using System.Net.Http.Json;
using Microsoft.Extensions.Options;

/// <summary>
/// Handles OAuth2 authentication flow with Shopee.
/// </summary>
public sealed class ShopeeAuthenticator
{
    private readonly HttpClient _httpClient;
    private readonly ShopeeClientOptions _options;
    private readonly SignatureGenerator _signer;
    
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
    /// Exchanges authorization code for access and refresh tokens.
    /// </summary>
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
        
        var response = await _httpClient.PostAsJsonAsync(url, requestBody, cancellationToken);
        return await ParseTokenResponseAsync(response, cancellationToken);
    }
    
    /// <summary>
    /// Refreshes an expired access token using the refresh token.
    /// </summary>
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
        
        var response = await _httpClient.PostAsJsonAsync(url, requestBody, cancellationToken);
        return await ParseTokenResponseAsync(response, cancellationToken);
    }
    
    private static async Task<TokenResponse> ParseTokenResponseAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var result = await response.Content.ReadFromJsonAsync<TokenApiResponse>(cancellationToken: cancellationToken)
            ?? throw new ShopeeException("Failed to parse token response");
        
        if (!string.IsNullOrEmpty(result.Error))
            throw new ShopeeAuthException(result.Message ?? result.Error);
        
        return new TokenResponse
        {
            AccessToken = result.AccessToken ?? throw new ShopeeException("No access token in response"),
            RefreshToken = result.RefreshToken ?? throw new ShopeeException("No refresh token in response"),
            ExpiresIn = TimeSpan.FromSeconds(result.ExpireIn),
            ShopId = result.ShopId
        };
    }
    
    private sealed record TokenApiResponse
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
    }
}

/// <summary>
/// Contains OAuth2 token information.
/// </summary>
public sealed record TokenResponse
{
    public required string AccessToken { get; init; }
    public required string RefreshToken { get; init; }
    public required TimeSpan ExpiresIn { get; init; }
    public long ShopId { get; init; }
    
    /// <summary>
    /// Calculates the token expiration time from now.
    /// </summary>
    public DateTimeOffset ExpiresAt => DateTimeOffset.UtcNow.Add(ExpiresIn);
    
    /// <summary>
    /// Returns true if the token should be refreshed (within 10 minutes of expiry).
    /// </summary>
    public bool ShouldRefresh => ExpiresAt <= DateTimeOffset.UtcNow.AddMinutes(10);
}
```

### 5.8 Webhook Processor

```csharp
namespace Shopee.NET.Webhooks;

using System.Text.Json;

/// <summary>
/// Processes and validates incoming Shopee webhooks.
/// </summary>
public sealed class WebhookProcessor
{
    private readonly SignatureGenerator _signer;
    private readonly JsonSerializerOptions _jsonOptions;
    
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
    /// Verifies the webhook signature.
    /// </summary>
    /// <param name="payload">Raw webhook payload (request body).</param>
    /// <param name="signature">Signature from Authorization header.</param>
    /// <returns>True if signature is valid.</returns>
    public bool VerifySignature(string payload, string signature)
    {
        if (string.IsNullOrEmpty(payload) || string.IsNullOrEmpty(signature))
            return false;
        
        var expectedSignature = _signer.GenerateWebhookSignature(payload);
        return string.Equals(expectedSignature, signature, StringComparison.OrdinalIgnoreCase);
    }
    
    /// <summary>
    /// Parses the webhook payload without signature verification.
    /// </summary>
    public WebhookPayload Parse(string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);
        
        return JsonSerializer.Deserialize<WebhookPayload>(payload, _jsonOptions)
            ?? throw new ShopeeException("Failed to parse webhook payload");
    }
    
    /// <summary>
    /// Verifies signature and parses the webhook payload.
    /// Throws if signature is invalid.
    /// </summary>
    public WebhookPayload ParseAndVerify(string payload, string signature)
    {
        if (!VerifySignature(payload, signature))
            throw new ShopeeAuthException("Invalid webhook signature");
        
        return Parse(payload);
    }
    
    /// <summary>
    /// Extracts typed data from the webhook payload.
    /// </summary>
    public T? GetData<T>(WebhookPayload payload) where T : class
    {
        if (payload.Data is null)
            return null;
        
        return payload.Data.Value.Deserialize<T>(_jsonOptions);
    }
}

/// <summary>
/// Represents a Shopee webhook payload.
/// </summary>
public sealed record WebhookPayload
{
    [JsonPropertyName("code")]
    public int Code { get; init; }
    
    [JsonPropertyName("shop_id")]
    public long ShopId { get; init; }
    
    [JsonPropertyName("timestamp")]
    public long Timestamp { get; init; }
    
    [JsonPropertyName("data")]
    public JsonElement? Data { get; init; }
    
    /// <summary>
    /// Gets the webhook timestamp as DateTimeOffset.
    /// </summary>
    public DateTimeOffset ReceivedAt => DateTimeOffset.FromUnixTimeSeconds(Timestamp);
    
    /// <summary>
    /// Gets the event type based on the code.
    /// </summary>
    public WebhookEventType EventType => (WebhookEventType)Code;
}

/// <summary>
/// Shopee webhook event types.
/// </summary>
public enum WebhookEventType
{
    Unknown = 0,
    
    // Shop events
    ShopAuthorization = 1,
    ShopDeauthorization = 2,
    
    // Order events
    OrderStatusUpdate = 3,
    OrderTrackingUpdate = 4,
    
    // Product events
    ProductBanned = 5,
    ProductDeleted = 6,
    
    // Return events
    ReturnCreated = 7,
    ReturnStatusUpdate = 8,
    
    // Other events...
}
```

### 5.9 Main Client

```csharp
namespace Shopee.NET;

using Microsoft.Extensions.Options;

/// <summary>
/// Main entry point for interacting with the Shopee API.
/// </summary>
public sealed class ShopeeClient
{
    private readonly ShopeeContext _context;
    
    /// <summary>
    /// OAuth2 authentication helper.
    /// </summary>
    public ShopeeAuthenticator Auth { get; }
    
    /// <summary>
    /// Product resource (read-only operations).
    /// </summary>
    public ProductResource Products { get; }
    
    /// <summary>
    /// Order resource (full CRUD).
    /// </summary>
    public OrderResource Orders { get; }
    
    /// <summary>
    /// Logistics resource (full CRUD).
    /// </summary>
    public LogisticsResource Logistics { get; }
    
    /// <summary>
    /// Shop resource (full CRUD).
    /// </summary>
    public ShopResource Shop { get; }
    
    /// <summary>
    /// Payment resource (read-only operations).
    /// </summary>
    public PaymentResource Payment { get; }
    
    /// <summary>
    /// Media space resource (read-only operations).
    /// </summary>
    public MediaSpaceResource Media { get; }
    
    /// <summary>
    /// Returns/refunds resource (full CRUD).
    /// </summary>
    public ReturnsResource Returns { get; }
    
    /// <summary>
    /// Push notification configuration resource.
    /// </summary>
    public PushResource Push { get; }
    
    /// <summary>
    /// Public API resource (read-only, no auth required).
    /// </summary>
    public PublicResource Public { get; }
    
    /// <summary>
    /// Webhook processor for handling incoming notifications.
    /// </summary>
    public WebhookProcessor Webhooks { get; }
    
    public ShopeeClient(
        ShopeeContext context,
        ShopeeAuthenticator auth,
        ShopeeHttpClient httpClient,
        WebhookProcessor webhooks)
    {
        _context = context;
        Auth = auth;
        Webhooks = webhooks;
        
        // Initialize resources
        Products = new ProductResource(httpClient);
        Orders = new OrderResource(httpClient);
        Logistics = new LogisticsResource(httpClient);
        Shop = new ShopResource(httpClient);
        Payment = new PaymentResource(httpClient);
        Media = new MediaSpaceResource(httpClient);
        Returns = new ReturnsResource(httpClient);
        Push = new PushResource(httpClient);
        Public = new PublicResource(httpClient);
    }
    
    /// <summary>
    /// Sets the shop credentials for subsequent API calls.
    /// Must be called before using any resource methods that require authentication.
    /// </summary>
    public void SetShopCredentials(long shopId, string accessToken)
    {
        _context.SetCredentials(shopId, accessToken);
    }
    
    /// <summary>
    /// Clears the current shop credentials.
    /// </summary>
    public void ClearCredentials()
    {
        _context.Clear();
    }
}
```

### 5.10 Example Resource Implementation (Product - Read Only)

```csharp
namespace Shopee.NET.Resources;

/// <summary>
/// Product API resource. Provides read-only access to product data.
/// </summary>
public sealed class ProductResource
{
    private const string BasePath = "/api/v2/product";
    private readonly ShopeeHttpClient _http;
    
    internal ProductResource(ShopeeHttpClient http) => _http = http;
    
    /// <summary>
    /// Gets a paginated list of products.
    /// </summary>
    public Task<ProductListResult> GetListAsync(
        ProductListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        return _http.GetAsync<ProductListResult>(
            $"{BasePath}/get_item_list",
            request,
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Gets detailed information for specific products.
    /// </summary>
    /// <param name="itemIds">Product IDs (max 50).</param>
    public Task<ProductDetailResult> GetDetailsAsync(
        long[] itemIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        if (itemIds.Length == 0 || itemIds.Length > 50)
            throw new ArgumentException("Must provide 1-50 item IDs", nameof(itemIds));
        
        return _http.GetAsync<ProductDetailResult>(
            $"{BasePath}/get_item_base_info",
            new { ItemIdList = itemIds },
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Gets product categories for the shop's marketplace.
    /// </summary>
    public Task<CategoryResult> GetCategoriesAsync(
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<CategoryResult>(
            $"{BasePath}/get_category",
            language is not null ? new { Language = language } : null,
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Gets attributes for a specific category.
    /// </summary>
    public Task<AttributeResult> GetAttributesAsync(
        long categoryId,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);
        
        return _http.GetAsync<AttributeResult>(
            $"{BasePath}/get_attributes",
            new { CategoryId = categoryId, Language = language },
            requiresAuth: true,
            cancellationToken);
    }
}

// Models
namespace Shopee.NET.Models.Products;

public sealed record ProductListRequest
{
    public int Offset { get; init; }
    public int PageSize { get; init; } = 20;
    public string? ItemStatus { get; init; }
    public long? UpdateTimeFrom { get; init; }
    public long? UpdateTimeTo { get; init; }
}

public sealed record ProductListResult
{
    [JsonPropertyName("item")]
    public IReadOnlyList<ProductSummary> Items { get; init; } = [];
    
    [JsonPropertyName("total_count")]
    public int TotalCount { get; init; }
    
    [JsonPropertyName("has_next_page")]
    public bool HasNextPage { get; init; }
    
    [JsonPropertyName("next_offset")]
    public int? NextOffset { get; init; }
}

public sealed record ProductSummary
{
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }
    
    [JsonPropertyName("item_status")]
    public string Status { get; init; } = string.Empty;
    
    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }
    
    public DateTimeOffset UpdateTime => DateTimeOffset.FromUnixTimeSeconds(UpdateTimeUnix);
}

public sealed record ProductDetailResult
{
    [JsonPropertyName("item_list")]
    public IReadOnlyList<ProductDetail> Items { get; init; } = [];
}

public sealed record ProductDetail
{
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }
    
    [JsonPropertyName("item_name")]
    public string Name { get; init; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;
    
    [JsonPropertyName("item_sku")]
    public string Sku { get; init; } = string.Empty;
    
    [JsonPropertyName("item_status")]
    public string Status { get; init; } = string.Empty;
    
    [JsonPropertyName("category_id")]
    public long CategoryId { get; init; }
    
    [JsonPropertyName("brand")]
    public ProductBrand? Brand { get; init; }
    
    [JsonPropertyName("price_info")]
    public IReadOnlyList<PriceInfo> Prices { get; init; } = [];
    
    [JsonPropertyName("stock_info_v2")]
    public StockInfo? Stock { get; init; }
    
    [JsonPropertyName("image")]
    public ProductImages? Images { get; init; }
}

public sealed record ProductBrand
{
    [JsonPropertyName("brand_id")]
    public long BrandId { get; init; }
    
    [JsonPropertyName("original_brand_name")]
    public string Name { get; init; } = string.Empty;
}

public sealed record PriceInfo
{
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;
    
    [JsonPropertyName("original_price")]
    public decimal OriginalPrice { get; init; }
    
    [JsonPropertyName("current_price")]
    public decimal CurrentPrice { get; init; }
}

public sealed record StockInfo
{
    [JsonPropertyName("summary_info")]
    public StockSummary? Summary { get; init; }
}

public sealed record StockSummary
{
    [JsonPropertyName("total_reserved_stock")]
    public int ReservedStock { get; init; }
    
    [JsonPropertyName("total_available_stock")]
    public int AvailableStock { get; init; }
}

public sealed record ProductImages
{
    [JsonPropertyName("image_url_list")]
    public IReadOnlyList<string> Urls { get; init; } = [];
    
    [JsonPropertyName("image_id_list")]
    public IReadOnlyList<string> Ids { get; init; } = [];
}
```

### 5.11 Order Resource (Full CRUD)

```csharp
namespace Shopee.NET.Resources;

/// <summary>
/// Order API resource. Provides full order management capabilities.
/// </summary>
public sealed class OrderResource
{
    private const string BasePath = "/api/v2/order";
    private readonly ShopeeHttpClient _http;
    
    internal OrderResource(ShopeeHttpClient http) => _http = http;
    
    /// <summary>
    /// Gets a paginated list of orders.
    /// </summary>
    public Task<OrderListResult> GetListAsync(
        OrderListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        
        return _http.GetAsync<OrderListResult>(
            $"{BasePath}/get_order_list",
            request,
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Gets detailed information for specific orders.
    /// </summary>
    /// <param name="orderSnList">Order serial numbers (max 50).</param>
    /// <param name="responseFields">Optional fields to include in response.</param>
    public Task<OrderDetailResult> GetDetailsAsync(
        string[] orderSnList,
        string[]? responseFields = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderSnList);
        if (orderSnList.Length == 0 || orderSnList.Length > 50)
            throw new ArgumentException("Must provide 1-50 order SNs", nameof(orderSnList));
        
        return _http.GetAsync<OrderDetailResult>(
            $"{BasePath}/get_order_detail",
            new 
            { 
                OrderSnList = string.Join(",", orderSnList),
                ResponseOptionalFields = responseFields is not null 
                    ? string.Join(",", responseFields) 
                    : null
            },
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Cancels an order.
    /// </summary>
    public Task<CancelOrderResult> CancelAsync(
        string orderSn,
        string cancelReason,
        long? itemId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);
        ArgumentException.ThrowIfNullOrWhiteSpace(cancelReason);
        
        return _http.PostAsync<CancelOrderResult>(
            $"{BasePath}/cancel_order",
            new { OrderSn = orderSn, CancelReason = cancelReason, ItemId = itemId },
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Handles a buyer's cancellation request.
    /// </summary>
    public Task<HandleCancellationResult> HandleBuyerCancellationAsync(
        string orderSn,
        bool accept,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);
        
        var operation = accept ? "ACCEPT" : "REJECT";
        
        return _http.PostAsync<HandleCancellationResult>(
            $"{BasePath}/handle_buyer_cancellation",
            new { OrderSn = orderSn, Operation = operation },
            requiresAuth: true,
            cancellationToken);
    }
    
    /// <summary>
    /// Marks an order as shipped (for non-integrated logistics).
    /// </summary>
    public Task<ShipOrderResult> ShipAsync(
        string orderSn,
        ShipOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);
        ArgumentNullException.ThrowIfNull(request);
        
        return _http.PostAsync<ShipOrderResult>(
            $"{BasePath}/ship_order",
            new 
            { 
                OrderSn = orderSn, 
                request.PackageNumber,
                request.Pickup,
                request.Dropoff,
                request.NonIntegrated
            },
            requiresAuth: true,
            cancellationToken);
    }
}

// Models
namespace Shopee.NET.Models.Orders;

public sealed record OrderListRequest
{
    public string TimeRangeField { get; init; } = "create_time";
    public long TimeFrom { get; init; }
    public long TimeTo { get; init; }
    public int PageSize { get; init; } = 20;
    public string? Cursor { get; init; }
    public string? OrderStatus { get; init; }
    public string[]? ResponseOptionalFields { get; init; }
}

public sealed record OrderListResult
{
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }
    
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
    
    [JsonPropertyName("order_list")]
    public IReadOnlyList<OrderSummary> Orders { get; init; } = [];
}

public sealed record OrderSummary
{
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;
    
    [JsonPropertyName("order_status")]
    public string Status { get; init; } = string.Empty;
}

public sealed record OrderDetailResult
{
    [JsonPropertyName("order_list")]
    public IReadOnlyList<OrderDetail> Orders { get; init; } = [];
}

public sealed record OrderDetail
{
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;
    
    [JsonPropertyName("order_status")]
    public string Status { get; init; } = string.Empty;
    
    [JsonPropertyName("region")]
    public string Region { get; init; } = string.Empty;
    
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;
    
    [JsonPropertyName("total_amount")]
    public decimal TotalAmount { get; init; }
    
    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }
    
    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }
    
    [JsonPropertyName("buyer_user_id")]
    public long BuyerUserId { get; init; }
    
    [JsonPropertyName("buyer_username")]
    public string BuyerUsername { get; init; } = string.Empty;
    
    [JsonPropertyName("recipient_address")]
    public RecipientAddress? Address { get; init; }
    
    [JsonPropertyName("item_list")]
    public IReadOnlyList<OrderItem> Items { get; init; } = [];
    
    public DateTimeOffset CreateTime => DateTimeOffset.FromUnixTimeSeconds(CreateTimeUnix);
    public DateTimeOffset UpdateTime => DateTimeOffset.FromUnixTimeSeconds(UpdateTimeUnix);
}

public sealed record RecipientAddress
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
    
    [JsonPropertyName("phone")]
    public string Phone { get; init; } = string.Empty;
    
    [JsonPropertyName("full_address")]
    public string FullAddress { get; init; } = string.Empty;
    
    [JsonPropertyName("city")]
    public string City { get; init; } = string.Empty;
    
    [JsonPropertyName("state")]
    public string State { get; init; } = string.Empty;
    
    [JsonPropertyName("zipcode")]
    public string ZipCode { get; init; } = string.Empty;
    
    [JsonPropertyName("country")]
    public string Country { get; init; } = string.Empty;
}

public sealed record OrderItem
{
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }
    
    [JsonPropertyName("item_name")]
    public string Name { get; init; } = string.Empty;
    
    [JsonPropertyName("item_sku")]
    public string Sku { get; init; } = string.Empty;
    
    [JsonPropertyName("model_quantity_purchased")]
    public int Quantity { get; init; }
    
    [JsonPropertyName("model_discounted_price")]
    public decimal Price { get; init; }
}

public sealed record ShipOrderRequest
{
    public string? PackageNumber { get; init; }
    public PickupInfo? Pickup { get; init; }
    public DropoffInfo? Dropoff { get; init; }
    public NonIntegratedInfo? NonIntegrated { get; init; }
}

public sealed record PickupInfo
{
    public long AddressId { get; init; }
    public string? PickupTimeId { get; init; }
}

public sealed record DropoffInfo
{
    public long? BranchId { get; init; }
    public string? TrackingNumber { get; init; }
}

public sealed record NonIntegratedInfo
{
    public string TrackingNumber { get; init; } = string.Empty;
}

public sealed record CancelOrderResult
{
    [JsonPropertyName("update_time")]
    public long UpdateTime { get; init; }
}

public sealed record HandleCancellationResult
{
    [JsonPropertyName("update_time")]
    public long UpdateTime { get; init; }
}

public sealed record ShipOrderResult
{
    // Shipping result properties
}
```

### 5.12 Dependency Injection Setup

```csharp
namespace Shopee.NET.Extensions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Shopee SDK services to the dependency injection container.
    /// </summary>
    public static IServiceCollection AddShopeeClient(
        this IServiceCollection services,
        Action<ShopeeClientOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(configureOptions);
        
        // Register configuration
        services.Configure(configureOptions);
        
        // Register core services as singletons (thread-safe, stateless)
        services.AddSingleton<SignatureGenerator>();
        
        // Register context as scoped (per-request in web apps)
        services.AddScoped<ShopeeContext>();
        
        // Register HTTP client with resilience
        services.AddHttpClient<ShopeeHttpClient>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ShopeeClientOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = options.Timeout;
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            })
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts = 3;
                options.Retry.Delay = TimeSpan.FromSeconds(1);
                options.Retry.UseJitter = true;
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
            });
        
        // Register authenticator with separate HTTP client (no auth required)
        services.AddHttpClient<ShopeeAuthenticator>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<ShopeeClientOptions>>().Value;
                client.Timeout = options.Timeout;
            });
        
        // Register webhook processor
        services.AddSingleton<WebhookProcessor>();
        
        // Register main client as scoped
        services.AddScoped<ShopeeClient>();
        
        return services;
    }
}
```

---

## 6. Implementation Timeline

### Phase 1: Foundation (Days 1-5)

| Day | Tasks |
|-----|-------|
| 1 | Project setup, solution structure, NuGet config |
| 2 | Options, Context, Exception classes |
| 3 | SignatureGenerator, QueryStringBuilder |
| 4 | ShopeeHttpClient with error handling |
| 5 | Unit tests for core components |

### Phase 2: Authentication & Webhooks (Days 6-8)

| Day | Tasks |
|-----|-------|
| 6 | ShopeeAuthenticator (full OAuth2 flow) |
| 7 | WebhookProcessor with signature verification |
| 8 | Integration tests for auth flow |

### Phase 3: Resources (Days 9-16)

| Day | Resource | Methods |
|-----|----------|---------|
| 9 | ProductResource | GetList, GetDetails, GetCategories, GetAttributes |
| 10 | OrderResource | GetList, GetDetails |
| 11 | OrderResource | Cancel, HandleCancellation, Ship |
| 12 | LogisticsResource | GetChannels, GetTracking, GetWaybill |
| 13 | ShopResource | GetInfo, GetProfile, UpdateProfile |
| 14 | PaymentResource | GetTransactions, GetPayoutDetails |
| 15 | ReturnsResource | GetList, GetDetails, Confirm, Dispute |
| 16 | MediaSpaceResource, PushResource, PublicResource |

### Phase 4: Integration & Docs (Days 17-20)

| Day | Tasks |
|-----|-------|
| 17 | DI extensions, full integration tests |
| 18 | Sample ASP.NET Core application |
| 19 | XML documentation, README |
| 20 | Final review, NuGet packaging |

**Total: 20 working days (~4 weeks)**

---

## 7. Usage Examples

### 7.1 ASP.NET Core Setup

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddShopeeClient(options =>
{
    options.PartnerId = builder.Configuration.GetValue<long>("Shopee:PartnerId");
    options.PartnerKey = builder.Configuration["Shopee:PartnerKey"]!;
    options.UseSandbox = builder.Environment.IsDevelopment();
});

var app = builder.Build();
```

### 7.2 Authentication Flow

```csharp
[ApiController]
[Route("api/shopee/auth")]
public class ShopeeAuthController : ControllerBase
{
    private readonly ShopeeClient _shopee;
    
    public ShopeeAuthController(ShopeeClient shopee) => _shopee = shopee;
    
    [HttpGet("url")]
    public IActionResult GetAuthUrl([FromQuery] string redirectUri)
    {
        var state = Guid.NewGuid().ToString("N");
        HttpContext.Session.SetString("shopee_state", state);
        
        var url = _shopee.Auth.GetAuthorizationUrl(redirectUri, state);
        return Ok(new { url });
    }
    
    [HttpPost("callback")]
    public async Task<IActionResult> Callback(
        [FromBody] AuthCallbackRequest request,
        CancellationToken ct)
    {
        // Verify state to prevent CSRF
        var expectedState = HttpContext.Session.GetString("shopee_state");
        if (request.State != expectedState)
            return BadRequest("Invalid state parameter");
        
        var token = await _shopee.Auth.GetAccessTokenAsync(request.Code, request.ShopId, ct);
        
        // Store tokens securely (e.g., encrypted in database)
        // ...
        
        return Ok(new 
        { 
            shopId = token.ShopId,
            expiresAt = token.ExpiresAt 
        });
    }
}

public record AuthCallbackRequest(string Code, long ShopId, string? State);
```

### 7.3 Product Listing

```csharp
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ShopeeClient _shopee;
    
    public ProductsController(ShopeeClient shopee) => _shopee = shopee;
    
    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromHeader(Name = "X-Shop-Id")] long shopId,
        [FromHeader(Name = "X-Access-Token")] string accessToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        _shopee.SetShopCredentials(shopId, accessToken);
        
        var result = await _shopee.Products.GetListAsync(new ProductListRequest
        {
            Offset = (page - 1) * pageSize,
            PageSize = pageSize,
            ItemStatus = "NORMAL"
        }, ct);
        
        return Ok(new
        {
            items = result.Items,
            total = result.TotalCount,
            hasMore = result.HasNextPage
        });
    }
}
```

### 7.4 Order Management

```csharp
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly ShopeeClient _shopee;
    
    public OrdersController(ShopeeClient shopee) => _shopee = shopee;
    
    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromHeader(Name = "X-Shop-Id")] long shopId,
        [FromHeader(Name = "X-Access-Token")] string accessToken,
        [FromQuery] string? status,
        [FromQuery] string? cursor,
        CancellationToken ct = default)
    {
        _shopee.SetShopCredentials(shopId, accessToken);
        
        var now = DateTimeOffset.UtcNow;
        var result = await _shopee.Orders.GetListAsync(new OrderListRequest
        {
            TimeRangeField = "create_time",
            TimeFrom = now.AddDays(-30).ToUnixTimeSeconds(),
            TimeTo = now.ToUnixTimeSeconds(),
            PageSize = 50,
            OrderStatus = status,
            Cursor = cursor
        }, ct);
        
        return Ok(result);
    }
    
    [HttpPost("{orderSn}/cancel")]
    public async Task<IActionResult> CancelOrder(
        string orderSn,
        [FromHeader(Name = "X-Shop-Id")] long shopId,
        [FromHeader(Name = "X-Access-Token")] string accessToken,
        [FromBody] CancelRequest request,
        CancellationToken ct = default)
    {
        _shopee.SetShopCredentials(shopId, accessToken);
        
        var result = await _shopee.Orders.CancelAsync(orderSn, request.Reason, ct: ct);
        return Ok(result);
    }
}

public record CancelRequest(string Reason);
```

### 7.5 Webhook Handling

```csharp
[ApiController]
[Route("api/webhooks/shopee")]
public class ShopeeWebhookController : ControllerBase
{
    private readonly ShopeeClient _shopee;
    private readonly ILogger<ShopeeWebhookController> _logger;
    
    public ShopeeWebhookController(ShopeeClient shopee, ILogger<ShopeeWebhookController> logger)
    {
        _shopee = shopee;
        _logger = logger;
    }
    
    [HttpPost]
    public async Task<IActionResult> HandleWebhook(CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(ct);
        
        var signature = Request.Headers["Authorization"].FirstOrDefault() ?? "";
        
        try
        {
            var webhook = _shopee.Webhooks.ParseAndVerify(payload, signature);
            
            _logger.LogInformation(
                "Received webhook: Type={Type}, ShopId={ShopId}",
                webhook.EventType, webhook.ShopId);
            
            // Handle based on event type
            switch (webhook.EventType)
            {
                case WebhookEventType.OrderStatusUpdate:
                    await HandleOrderUpdateAsync(webhook, ct);
                    break;
                    
                case WebhookEventType.ReturnCreated:
                    await HandleReturnCreatedAsync(webhook, ct);
                    break;
                    
                // Handle other events...
            }
            
            return Ok();
        }
        catch (ShopeeAuthException)
        {
            _logger.LogWarning("Invalid webhook signature");
            return Unauthorized();
        }
    }
    
    private Task HandleOrderUpdateAsync(WebhookPayload webhook, CancellationToken ct)
    {
        var data = _shopee.Webhooks.GetData<OrderUpdateData>(webhook);
        // Process order update...
        return Task.CompletedTask;
    }
    
    private Task HandleReturnCreatedAsync(WebhookPayload webhook, CancellationToken ct)
    {
        var data = _shopee.Webhooks.GetData<ReturnData>(webhook);
        // Process return...
        return Task.CompletedTask;
    }
}
```

---

## 8. Configuration Reference

### appsettings.json

```json
{
  "Shopee": {
    "PartnerId": 123456,
    "PartnerKey": "your-partner-key-here",
    "UseSandbox": false,
    "Timeout": "00:00:30",
    "MaxRetryAttempts": 3
  }
}
```

### Environment Variables

```bash
SHOPEE__PARTNERID=123456
SHOPEE__PARTNERKEY=your-partner-key-here
SHOPEE__USESANDBOX=false
```

---

## 9. Error Handling Best Practices

```csharp
// Global exception handler middleware example
public class ShopeeExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ShopeeExceptionMiddleware> _logger;
    
    public ShopeeExceptionMiddleware(RequestDelegate next, ILogger<ShopeeExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ShopeeRateLimitException ex)
        {
            _logger.LogWarning(ex, "Shopee rate limit exceeded");
            
            context.Response.StatusCode = 429;
            context.Response.Headers.RetryAfter = ex.RetryAfter?.TotalSeconds.ToString() ?? "60";
            await context.Response.WriteAsJsonAsync(new { error = "rate_limit", message = ex.Message });
        }
        catch (ShopeeAuthException ex)
        {
            _logger.LogWarning(ex, "Shopee authentication failed");
            
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "auth_failed", message = ex.Message });
        }
        catch (ShopeeApiException ex)
        {
            _logger.LogError(ex, "Shopee API error: {ErrorCode}, RequestId: {RequestId}", ex.ErrorCode, ex.RequestId);
            
            context.Response.StatusCode = 502;
            await context.Response.WriteAsJsonAsync(new 
            { 
                error = ex.ErrorCode, 
                message = ex.Message,
                requestId = ex.RequestId 
            });
        }
        catch (ShopeeException ex)
        {
            _logger.LogError(ex, "Shopee SDK error");
            
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new { error = "shopee_error", message = ex.Message });
        }
    }
}
```

---

## 10. Testing Strategy

### Unit Tests

```csharp
public class SignatureGeneratorTests
{
    [Fact]
    public void GenerateSignature_WithAllParameters_ReturnsExpectedHash()
    {
        // Arrange
        var options = new ShopeeClientOptions
        {
            PartnerId = 123456,
            PartnerKey = "test-key"
        };
        var signer = new SignatureGenerator(options);
        
        // Act
        var signature = signer.GenerateSignature(
            "/api/v2/product/get_item_list",
            1640000000,
            "access-token",
            789012);
        
        // Assert
        Assert.NotEmpty(signature);
        Assert.Matches("^[a-f0-9]{64}$", signature); // SHA256 = 64 hex chars
    }
    
    [Fact]
    public void GenerateSignature_SameInputs_ReturnsSameOutput()
    {
        var options = new ShopeeClientOptions { PartnerId = 1, PartnerKey = "key" };
        var signer = new SignatureGenerator(options);
        
        var sig1 = signer.GenerateSignature("/test", 100);
        var sig2 = signer.GenerateSignature("/test", 100);
        
        Assert.Equal(sig1, sig2);
    }
}

public class WebhookProcessorTests
{
    [Fact]
    public void VerifySignature_ValidSignature_ReturnsTrue()
    {
        var options = new ShopeeClientOptions { PartnerId = 1, PartnerKey = "secret" };
        var signer = new SignatureGenerator(options);
        var processor = new WebhookProcessor(signer);
        
        var payload = "{\"code\":3,\"shop_id\":123}";
        var validSignature = signer.GenerateWebhookSignature(payload);
        
        Assert.True(processor.VerifySignature(payload, validSignature));
    }
    
    [Fact]
    public void VerifySignature_InvalidSignature_ReturnsFalse()
    {
        var options = new ShopeeClientOptions { PartnerId = 1, PartnerKey = "secret" };
        var signer = new SignatureGenerator(options);
        var processor = new WebhookProcessor(signer);
        
        var payload = "{\"code\":3,\"shop_id\":123}";
        
        Assert.False(processor.VerifySignature(payload, "invalid-signature"));
    }
}
```

---

## 11. Deliverables Summary

| Deliverable | Description |
|-------------|-------------|
| **Shopee.NET** | Core library NuGet package |
| **Unit Tests** | 80%+ code coverage |
| **Integration Tests** | Sandbox API tests |
| **Sample App** | ASP.NET Core Web API example |
| **Documentation** | XML docs + README + API reference |

---

## Appendix: Complete Resource Method Reference

### ProductResource (Read-only)

| Method | Description |
|--------|-------------|
| `GetListAsync` | List products with pagination |
| `GetDetailsAsync` | Get product details by IDs |
| `GetCategoriesAsync` | Get marketplace categories |
| `GetAttributesAsync` | Get category attributes |
| `GetBrandsAsync` | Get brand list |

### OrderResource (Full CRUD)

| Method | Description |
|--------|-------------|
| `GetListAsync` | List orders with pagination |
| `GetDetailsAsync` | Get order details by SNs |
| `CancelAsync` | Cancel an order |
| `HandleBuyerCancellationAsync` | Accept/reject buyer cancellation |
| `ShipAsync` | Mark order as shipped |
| `GetShippingDocumentAsync` | Get shipping label/invoice |

### LogisticsResource (Full CRUD)

| Method | Description |
|--------|-------------|
| `GetChannelListAsync` | Get available shipping channels |
| `GetShippingParameterAsync` | Get shipping requirements |
| `GetTrackingNumberAsync` | Get tracking number |
| `GetTrackingInfoAsync` | Get shipment tracking |
| `UpdateShippingOrderAsync` | Update shipping info |

### ShopResource (Full CRUD)

| Method | Description |
|--------|-------------|
| `GetInfoAsync` | Get shop information |
| `GetProfileAsync` | Get shop profile |
| `UpdateProfileAsync` | Update shop profile |
| `GetWarehouseAsync` | Get warehouse list |

### PaymentResource (Read-only)

| Method | Description |
|--------|-------------|
| `GetTransactionListAsync` | Get wallet transactions |
| `GetPayoutDetailAsync` | Get payout details |
| `GetEscrowDetailAsync` | Get escrow details |

### MediaSpaceResource (Read-only)

| Method | Description |
|--------|-------------|
| `GetVideoInfoAsync` | Get uploaded video info |
| `GetVideoListAsync` | List uploaded videos |

### ReturnsResource (Full CRUD)

| Method | Description |
|--------|-------------|
| `GetListAsync` | List return requests |
| `GetDetailAsync` | Get return details |
| `ConfirmAsync` | Confirm return request |
| `DisputeAsync` | Dispute return request |

### PushResource (Full CRUD)

| Method | Description |
|--------|-------------|
| `GetConfigAsync` | Get push notification config |
| `SetConfigAsync` | Update push notification config |

### PublicResource (Read-only)

| Method | Description |
|--------|-------------|
| `GetShopCategoriesAsync` | Get global shop categories |
| `GetMerchantsByPartnerAsync` | Get authorized merchants |
