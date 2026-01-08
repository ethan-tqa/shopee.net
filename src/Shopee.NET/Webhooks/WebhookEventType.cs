namespace Shopee.NET.Webhooks;

/// <summary>
/// Shopee webhook event types (push codes).
/// </summary>
public enum WebhookEventType
{
    /// <summary>
    /// Unknown event type.
    /// </summary>
    Unknown = 0,

    // Shop events (1-2)
    /// <summary>
    /// Shop authorization event.
    /// </summary>
    ShopAuthorization = 1,

    /// <summary>
    /// Shop deauthorization event.
    /// </summary>
    ShopDeauthorization = 2,

    // Order events (3-4)
    /// <summary>
    /// Order status update event.
    /// </summary>
    OrderStatusUpdate = 3,

    /// <summary>
    /// Order tracking number update event.
    /// </summary>
    OrderTrackingUpdate = 4,

    // Product events (5-6)
    /// <summary>
    /// Product banned event.
    /// </summary>
    ProductBanned = 5,

    /// <summary>
    /// Product deleted event.
    /// </summary>
    ProductDeleted = 6,

    // Return events (7-8)
    /// <summary>
    /// Return request created event.
    /// </summary>
    ReturnCreated = 7,

    /// <summary>
    /// Return status update event.
    /// </summary>
    ReturnStatusUpdate = 8,

    // Promotion events (9-10)
    /// <summary>
    /// Promotion update event.
    /// </summary>
    PromotionUpdate = 9,

    /// <summary>
    /// Reserved stock change event.
    /// </summary>
    ReservedStockChange = 10,

    // Webchat events (11-12)
    /// <summary>
    /// Webchat message received event.
    /// </summary>
    WebchatMessageReceived = 11,

    /// <summary>
    /// Webchat conversation updated event.
    /// </summary>
    WebchatConversationUpdated = 12,

    // Brand events (13-14)
    /// <summary>
    /// Brand register result event.
    /// </summary>
    BrandRegisterResult = 13,

    /// <summary>
    /// Brand update event.
    /// </summary>
    BrandUpdate = 14,

    // Open list events (15-16)
    /// <summary>
    /// Open list ended event.
    /// </summary>
    OpenListEnded = 15,

    /// <summary>
    /// Open list updated event.
    /// </summary>
    OpenListUpdated = 16,

    // Video upload event (17)
    /// <summary>
    /// Video upload completed event.
    /// </summary>
    VideoUploadCompleted = 17,

    // Fulfillment status event (18)
    /// <summary>
    /// Fulfillment status updated event.
    /// </summary>
    FulfillmentStatusUpdated = 18
}
