using Shopee.NET.Authentication;
using Shopee.NET.Http;
using Shopee.NET.Resources;
using Shopee.NET.Webhooks;

namespace Shopee.NET;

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

    /// <summary>
    /// Initializes a new instance of the <see cref="ShopeeClient"/> class.
    /// </summary>
    /// <param name="context">The shop context.</param>
    /// <param name="auth">The authenticator.</param>
    /// <param name="httpClient">The HTTP client wrapper.</param>
    /// <param name="webhooks">The webhook processor.</param>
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
    /// <param name="shopId">The shop ID.</param>
    /// <param name="accessToken">The access token.</param>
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

    /// <summary>
    /// Gets whether shop credentials are currently set.
    /// </summary>
    public bool IsAuthenticated => _context.IsAuthenticated;

    /// <summary>
    /// Gets the current shop ID, or 0 if not set.
    /// </summary>
    public long CurrentShopId => _context.ShopId;
}
