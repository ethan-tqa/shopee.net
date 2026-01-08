using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Orders;

/// <summary>
/// Request parameters for getting order list.
/// </summary>
public sealed record OrderListRequest
{
    /// <summary>
    /// Time range field to filter by. Values: create_time, update_time. Default: create_time.
    /// </summary>
    public string TimeRangeField { get; init; } = "create_time";

    /// <summary>
    /// Start of time range (Unix timestamp).
    /// </summary>
    public long TimeFrom { get; init; }

    /// <summary>
    /// End of time range (Unix timestamp).
    /// </summary>
    public long TimeTo { get; init; }

    /// <summary>
    /// Number of entries per page. Default: 20.
    /// </summary>
    public int PageSize { get; init; } = 20;

    /// <summary>
    /// Cursor for pagination.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Order status filter.
    /// </summary>
    public string? OrderStatus { get; init; }

    /// <summary>
    /// Optional fields to include in response.
    /// </summary>
    public string[]? ResponseOptionalFields { get; init; }
}

/// <summary>
/// Result of getting order list.
/// </summary>
public sealed record OrderListResult
{
    /// <summary>
    /// Gets whether there are more orders.
    /// </summary>
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    /// <summary>
    /// Gets the cursor for the next page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Gets the list of orders.
    /// </summary>
    [JsonPropertyName("order_list")]
    public IReadOnlyList<OrderSummary> Orders { get; init; } = [];
}

/// <summary>
/// Summary information for an order.
/// </summary>
public sealed record OrderSummary
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the order status.
    /// </summary>
    [JsonPropertyName("order_status")]
    public string Status { get; init; } = string.Empty;
}

/// <summary>
/// Result of getting order details.
/// </summary>
public sealed record OrderDetailResult
{
    /// <summary>
    /// Gets the list of orders.
    /// </summary>
    [JsonPropertyName("order_list")]
    public IReadOnlyList<OrderDetail> Orders { get; init; } = [];
}

/// <summary>
/// Detailed information for an order.
/// </summary>
public sealed record OrderDetail
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the order status.
    /// </summary>
    [JsonPropertyName("order_status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the region/country code.
    /// </summary>
    [JsonPropertyName("region")]
    public string Region { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the total amount.
    /// </summary>
    [JsonPropertyName("total_amount")]
    public decimal TotalAmount { get; init; }

    /// <summary>
    /// Gets the shipping carrier.
    /// </summary>
    [JsonPropertyName("shipping_carrier")]
    public string? ShippingCarrier { get; init; }

    /// <summary>
    /// Gets the payment method.
    /// </summary>
    [JsonPropertyName("payment_method")]
    public string? PaymentMethod { get; init; }

    /// <summary>
    /// Gets the estimated shipping fee.
    /// </summary>
    [JsonPropertyName("estimated_shipping_fee")]
    public decimal? EstimatedShippingFee { get; init; }

    /// <summary>
    /// Gets the message to seller.
    /// </summary>
    [JsonPropertyName("message_to_seller")]
    public string? MessageToSeller { get; init; }

    /// <summary>
    /// Gets the create time as Unix timestamp.
    /// </summary>
    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }

    /// <summary>
    /// Gets the update time as Unix timestamp.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }

    /// <summary>
    /// Gets the days to ship.
    /// </summary>
    [JsonPropertyName("days_to_ship")]
    public int? DaysToShip { get; init; }

    /// <summary>
    /// Gets the ship by date as Unix timestamp.
    /// </summary>
    [JsonPropertyName("ship_by_date")]
    public long? ShipByDateUnix { get; init; }

    /// <summary>
    /// Gets the buyer user ID.
    /// </summary>
    [JsonPropertyName("buyer_user_id")]
    public long BuyerUserId { get; init; }

    /// <summary>
    /// Gets the buyer username.
    /// </summary>
    [JsonPropertyName("buyer_username")]
    public string BuyerUsername { get; init; } = string.Empty;

    /// <summary>
    /// Gets the recipient address.
    /// </summary>
    [JsonPropertyName("recipient_address")]
    public RecipientAddress? Address { get; init; }

    /// <summary>
    /// Gets the item list.
    /// </summary>
    [JsonPropertyName("item_list")]
    public IReadOnlyList<OrderItem> Items { get; init; } = [];

    /// <summary>
    /// Gets the package list (for split orders).
    /// </summary>
    [JsonPropertyName("package_list")]
    public IReadOnlyList<OrderPackage>? Packages { get; init; }

    /// <summary>
    /// Gets the invoice data.
    /// </summary>
    [JsonPropertyName("invoice_data")]
    public InvoiceData? Invoice { get; init; }

    /// <summary>
    /// Gets the note.
    /// </summary>
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    /// <summary>
    /// Gets the note update time as Unix timestamp.
    /// </summary>
    [JsonPropertyName("note_update_time")]
    public long? NoteUpdateTimeUnix { get; init; }

    /// <summary>
    /// Gets whether the order has COD fee.
    /// </summary>
    [JsonPropertyName("cod")]
    public bool Cod { get; init; }

    /// <summary>
    /// Gets the cancel reason.
    /// </summary>
    [JsonPropertyName("cancel_reason")]
    public string? CancelReason { get; init; }

    /// <summary>
    /// Gets who cancelled the order.
    /// </summary>
    [JsonPropertyName("cancel_by")]
    public string? CancelBy { get; init; }

    /// <summary>
    /// Gets the create time as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset CreateTime => DateTimeOffset.FromUnixTimeSeconds(CreateTimeUnix);

    /// <summary>
    /// Gets the update time as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset UpdateTime => DateTimeOffset.FromUnixTimeSeconds(UpdateTimeUnix);

    /// <summary>
    /// Gets the ship by date as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset? ShipByDate => ShipByDateUnix.HasValue
        ? DateTimeOffset.FromUnixTimeSeconds(ShipByDateUnix.Value)
        : null;
}

/// <summary>
/// Recipient address information.
/// </summary>
public sealed record RecipientAddress
{
    /// <summary>
    /// Gets the recipient name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the phone number.
    /// </summary>
    [JsonPropertyName("phone")]
    public string Phone { get; init; } = string.Empty;

    /// <summary>
    /// Gets the full address.
    /// </summary>
    [JsonPropertyName("full_address")]
    public string FullAddress { get; init; } = string.Empty;

    /// <summary>
    /// Gets the city.
    /// </summary>
    [JsonPropertyName("city")]
    public string City { get; init; } = string.Empty;

    /// <summary>
    /// Gets the state/province.
    /// </summary>
    [JsonPropertyName("state")]
    public string State { get; init; } = string.Empty;

    /// <summary>
    /// Gets the district.
    /// </summary>
    [JsonPropertyName("district")]
    public string? District { get; init; }

    /// <summary>
    /// Gets the town.
    /// </summary>
    [JsonPropertyName("town")]
    public string? Town { get; init; }

    /// <summary>
    /// Gets the zip code.
    /// </summary>
    [JsonPropertyName("zipcode")]
    public string ZipCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the region/country.
    /// </summary>
    [JsonPropertyName("region")]
    public string Region { get; init; } = string.Empty;
}

/// <summary>
/// Order item information.
/// </summary>
public sealed record OrderItem
{
    /// <summary>
    /// Gets the item ID.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }

    /// <summary>
    /// Gets the item name.
    /// </summary>
    [JsonPropertyName("item_name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the item SKU.
    /// </summary>
    [JsonPropertyName("item_sku")]
    public string Sku { get; init; } = string.Empty;

    /// <summary>
    /// Gets the model ID.
    /// </summary>
    [JsonPropertyName("model_id")]
    public long? ModelId { get; init; }

    /// <summary>
    /// Gets the model name.
    /// </summary>
    [JsonPropertyName("model_name")]
    public string? ModelName { get; init; }

    /// <summary>
    /// Gets the model SKU.
    /// </summary>
    [JsonPropertyName("model_sku")]
    public string? ModelSku { get; init; }

    /// <summary>
    /// Gets the quantity purchased.
    /// </summary>
    [JsonPropertyName("model_quantity_purchased")]
    public int Quantity { get; init; }

    /// <summary>
    /// Gets the original price.
    /// </summary>
    [JsonPropertyName("model_original_price")]
    public decimal OriginalPrice { get; init; }

    /// <summary>
    /// Gets the discounted price.
    /// </summary>
    [JsonPropertyName("model_discounted_price")]
    public decimal DiscountedPrice { get; init; }

    /// <summary>
    /// Gets whether this is a wholesale item.
    /// </summary>
    [JsonPropertyName("wholesale")]
    public bool Wholesale { get; init; }

    /// <summary>
    /// Gets the weight in kg.
    /// </summary>
    [JsonPropertyName("weight")]
    public decimal? Weight { get; init; }

    /// <summary>
    /// Gets whether this is an add-on deal.
    /// </summary>
    [JsonPropertyName("add_on_deal")]
    public bool AddOnDeal { get; init; }

    /// <summary>
    /// Gets the main item for this add-on.
    /// </summary>
    [JsonPropertyName("main_item")]
    public bool MainItem { get; init; }

    /// <summary>
    /// Gets the add-on deal ID.
    /// </summary>
    [JsonPropertyName("add_on_deal_id")]
    public long? AddOnDealId { get; init; }

    /// <summary>
    /// Gets the promotion type.
    /// </summary>
    [JsonPropertyName("promotion_type")]
    public string? PromotionType { get; init; }

    /// <summary>
    /// Gets the promotion ID.
    /// </summary>
    [JsonPropertyName("promotion_id")]
    public long? PromotionId { get; init; }

    /// <summary>
    /// Gets the order item ID.
    /// </summary>
    [JsonPropertyName("order_item_id")]
    public long? OrderItemId { get; init; }

    /// <summary>
    /// Gets the promotion group ID.
    /// </summary>
    [JsonPropertyName("promotion_group_id")]
    public long? PromotionGroupId { get; init; }

    /// <summary>
    /// Gets the image info.
    /// </summary>
    [JsonPropertyName("image_info")]
    public ItemImageInfo? ImageInfo { get; init; }

    /// <summary>
    /// Gets the product location IDs.
    /// </summary>
    [JsonPropertyName("product_location_id")]
    public IReadOnlyList<string>? ProductLocationIds { get; init; }
}

/// <summary>
/// Item image information.
/// </summary>
public sealed record ItemImageInfo
{
    /// <summary>
    /// Gets the image URL.
    /// </summary>
    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; init; }
}

/// <summary>
/// Order package information.
/// </summary>
public sealed record OrderPackage
{
    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string PackageNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the logistics status.
    /// </summary>
    [JsonPropertyName("logistics_status")]
    public string? LogisticsStatus { get; init; }

    /// <summary>
    /// Gets the shipping carrier.
    /// </summary>
    [JsonPropertyName("shipping_carrier")]
    public string? ShippingCarrier { get; init; }

    /// <summary>
    /// Gets the item list in this package.
    /// </summary>
    [JsonPropertyName("item_list")]
    public IReadOnlyList<PackageItem>? Items { get; init; }
}

/// <summary>
/// Package item information.
/// </summary>
public sealed record PackageItem
{
    /// <summary>
    /// Gets the item ID.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }

    /// <summary>
    /// Gets the model ID.
    /// </summary>
    [JsonPropertyName("model_id")]
    public long? ModelId { get; init; }

    /// <summary>
    /// Gets the quantity.
    /// </summary>
    [JsonPropertyName("model_quantity")]
    public int Quantity { get; init; }

    /// <summary>
    /// Gets the order item ID.
    /// </summary>
    [JsonPropertyName("order_item_id")]
    public long? OrderItemId { get; init; }

    /// <summary>
    /// Gets the promotion group ID.
    /// </summary>
    [JsonPropertyName("promotion_group_id")]
    public long? PromotionGroupId { get; init; }
}

/// <summary>
/// Invoice data information.
/// </summary>
public sealed record InvoiceData
{
    /// <summary>
    /// Gets the invoice number.
    /// </summary>
    [JsonPropertyName("number")]
    public string? Number { get; init; }

    /// <summary>
    /// Gets the invoice series code.
    /// </summary>
    [JsonPropertyName("series_code")]
    public string? SeriesCode { get; init; }

    /// <summary>
    /// Gets the access key.
    /// </summary>
    [JsonPropertyName("access_key")]
    public string? AccessKey { get; init; }

    /// <summary>
    /// Gets the issue date.
    /// </summary>
    [JsonPropertyName("issue_date")]
    public long? IssueDateUnix { get; init; }

    /// <summary>
    /// Gets the total value.
    /// </summary>
    [JsonPropertyName("total_value")]
    public decimal? TotalValue { get; init; }

    /// <summary>
    /// Gets the products total value.
    /// </summary>
    [JsonPropertyName("products_total_value")]
    public decimal? ProductsTotalValue { get; init; }

    /// <summary>
    /// Gets the tax code.
    /// </summary>
    [JsonPropertyName("tax_code")]
    public string? TaxCode { get; init; }
}

/// <summary>
/// Result of getting shipment list.
/// </summary>
public sealed record ShipmentListResult
{
    /// <summary>
    /// Gets whether there are more shipments.
    /// </summary>
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    /// <summary>
    /// Gets the cursor for the next page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Gets the list of orders.
    /// </summary>
    [JsonPropertyName("order_list")]
    public IReadOnlyList<ShipmentOrder>? Orders { get; init; }
}

/// <summary>
/// Shipment order information.
/// </summary>
public sealed record ShipmentOrder
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string? PackageNumber { get; init; }
}

/// <summary>
/// Result of cancelling an order.
/// </summary>
public sealed record CancelOrderResult
{
    /// <summary>
    /// Gets the update time.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTime { get; init; }
}

/// <summary>
/// Result of handling buyer cancellation.
/// </summary>
public sealed record HandleCancellationResult
{
    /// <summary>
    /// Gets the update time.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTime { get; init; }
}

/// <summary>
/// Result of setting order note.
/// </summary>
public sealed record SetNoteResult
{
    /// <summary>
    /// Gets the success status.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; init; }
}

/// <summary>
/// Result of splitting an order.
/// </summary>
public sealed record SplitOrderResult
{
    /// <summary>
    /// Gets the package list.
    /// </summary>
    [JsonPropertyName("package_list")]
    public IReadOnlyList<SplitPackage>? Packages { get; init; }
}

/// <summary>
/// Split package information.
/// </summary>
public sealed record SplitPackage
{
    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string PackageNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the item list.
    /// </summary>
    [JsonPropertyName("item_list")]
    public IReadOnlyList<PackageItem>? Items { get; init; }
}

/// <summary>
/// Result of unsplitting an order.
/// </summary>
public sealed record UnsplitOrderResult
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;
}

/// <summary>
/// Result of getting pending invoice orders.
/// </summary>
public sealed record PendingInvoiceResult
{
    /// <summary>
    /// Gets whether there are more orders.
    /// </summary>
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    /// <summary>
    /// Gets the cursor for the next page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Gets the list of order serial numbers.
    /// </summary>
    [JsonPropertyName("order_sn_list")]
    public IReadOnlyList<string>? OrderSnList { get; init; }
}

/// <summary>
/// Result of getting buyer invoice info.
/// </summary>
public sealed record BuyerInvoiceInfoResult
{
    /// <summary>
    /// Gets the invoice info list.
    /// </summary>
    [JsonPropertyName("invoice_info_list")]
    public IReadOnlyList<BuyerInvoiceInfo>? InvoiceInfoList { get; init; }
}

/// <summary>
/// Buyer invoice information.
/// </summary>
public sealed record BuyerInvoiceInfo
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the invoice type.
    /// </summary>
    [JsonPropertyName("invoice_type")]
    public string? InvoiceType { get; init; }

    /// <summary>
    /// Gets the tax ID.
    /// </summary>
    [JsonPropertyName("tax_id")]
    public string? TaxId { get; init; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    [JsonPropertyName("company_name")]
    public string? CompanyName { get; init; }

    /// <summary>
    /// Gets the buyer name.
    /// </summary>
    [JsonPropertyName("buyer_name")]
    public string? BuyerName { get; init; }
}

/// <summary>
/// Result of uploading invoice document.
/// </summary>
public sealed record UploadInvoiceResult
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;
}

/// <summary>
/// Booking request parameters.
/// </summary>
public sealed record BookingListRequest
{
    /// <summary>
    /// Time range field to filter by. Values: create_time, update_time. Default: create_time.
    /// </summary>
    public string TimeRangeField { get; init; } = "create_time";

    /// <summary>
    /// Start of time range (Unix timestamp).
    /// </summary>
    public long TimeFrom { get; init; }

    /// <summary>
    /// End of time range (Unix timestamp).
    /// </summary>
    public long TimeTo { get; init; }

    /// <summary>
    /// Number of entries per page. Default: 20.
    /// </summary>
    public int PageSize { get; init; } = 20;

    /// <summary>
    /// Cursor for pagination.
    /// </summary>
    public string? Cursor { get; init; }
}

/// <summary>
/// Result of getting booking list.
/// </summary>
public sealed record BookingListResult
{
    /// <summary>
    /// Gets whether there are more bookings.
    /// </summary>
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    /// <summary>
    /// Gets the cursor for the next page.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Gets the list of bookings.
    /// </summary>
    [JsonPropertyName("booking_list")]
    public IReadOnlyList<BookingSummary>? Bookings { get; init; }
}

/// <summary>
/// Booking summary information.
/// </summary>
public sealed record BookingSummary
{
    /// <summary>
    /// Gets the booking serial number.
    /// </summary>
    [JsonPropertyName("booking_sn")]
    public string BookingSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the booking status.
    /// </summary>
    [JsonPropertyName("booking_status")]
    public string? Status { get; init; }
}

/// <summary>
/// Result of getting booking details.
/// </summary>
public sealed record BookingDetailResult
{
    /// <summary>
    /// Gets the list of bookings.
    /// </summary>
    [JsonPropertyName("booking_list")]
    public IReadOnlyList<BookingDetail>? Bookings { get; init; }
}

/// <summary>
/// Booking detail information.
/// </summary>
public sealed record BookingDetail
{
    /// <summary>
    /// Gets the booking serial number.
    /// </summary>
    [JsonPropertyName("booking_sn")]
    public string BookingSn { get; init; } = string.Empty;

    /// <summary>
    /// Gets the booking status.
    /// </summary>
    [JsonPropertyName("booking_status")]
    public string? Status { get; init; }

    /// <summary>
    /// Gets the create time as Unix timestamp.
    /// </summary>
    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }

    /// <summary>
    /// Gets the update time as Unix timestamp.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }
}
