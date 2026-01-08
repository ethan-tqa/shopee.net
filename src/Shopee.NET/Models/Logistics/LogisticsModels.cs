using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Logistics;

/// <summary>
/// Result of getting shipping parameter.
/// </summary>
public sealed record ShippingParameterResult
{
    /// <summary>
    /// Gets the info needed to ship.
    /// </summary>
    [JsonPropertyName("info_needed")]
    public InfoNeeded? InfoNeeded { get; init; }

    /// <summary>
    /// Gets the pickup options.
    /// </summary>
    [JsonPropertyName("pickup")]
    public PickupOptions? Pickup { get; init; }

    /// <summary>
    /// Gets the dropoff options.
    /// </summary>
    [JsonPropertyName("dropoff")]
    public DropoffOptions? Dropoff { get; init; }
}

/// <summary>
/// Information needed for shipping.
/// </summary>
public sealed record InfoNeeded
{
    /// <summary>
    /// Gets the dropoff info.
    /// </summary>
    [JsonPropertyName("dropoff")]
    public IReadOnlyList<string>? Dropoff { get; init; }

    /// <summary>
    /// Gets the pickup info.
    /// </summary>
    [JsonPropertyName("pickup")]
    public IReadOnlyList<string>? Pickup { get; init; }

    /// <summary>
    /// Gets the non-integrated info.
    /// </summary>
    [JsonPropertyName("non_integrated")]
    public IReadOnlyList<string>? NonIntegrated { get; init; }
}

/// <summary>
/// Pickup options.
/// </summary>
public sealed record PickupOptions
{
    /// <summary>
    /// Gets the address list.
    /// </summary>
    [JsonPropertyName("address_list")]
    public IReadOnlyList<PickupAddress>? AddressList { get; init; }

    /// <summary>
    /// Gets the time slot list.
    /// </summary>
    [JsonPropertyName("time_slot_list")]
    public IReadOnlyList<TimeSlot>? TimeSlots { get; init; }
}

/// <summary>
/// Pickup address.
/// </summary>
public sealed record PickupAddress
{
    /// <summary>
    /// Gets the address ID.
    /// </summary>
    [JsonPropertyName("address_id")]
    public long AddressId { get; init; }

    /// <summary>
    /// Gets the address.
    /// </summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>
    /// Gets the address flag.
    /// </summary>
    [JsonPropertyName("address_flag")]
    public IReadOnlyList<string>? AddressFlag { get; init; }
}

/// <summary>
/// Time slot for pickup.
/// </summary>
public sealed record TimeSlot
{
    /// <summary>
    /// Gets the date.
    /// </summary>
    [JsonPropertyName("date")]
    public long DateUnix { get; init; }

    /// <summary>
    /// Gets the time text.
    /// </summary>
    [JsonPropertyName("time_text")]
    public string? TimeText { get; init; }

    /// <summary>
    /// Gets the pickup time ID.
    /// </summary>
    [JsonPropertyName("pickup_time_id")]
    public string? PickupTimeId { get; init; }
}

/// <summary>
/// Dropoff options.
/// </summary>
public sealed record DropoffOptions
{
    /// <summary>
    /// Gets the branch list.
    /// </summary>
    [JsonPropertyName("branch_list")]
    public IReadOnlyList<Branch>? Branches { get; init; }

    /// <summary>
    /// Gets the slug list.
    /// </summary>
    [JsonPropertyName("slug_list")]
    public IReadOnlyList<Slug>? Slugs { get; init; }
}

/// <summary>
/// Branch information.
/// </summary>
public sealed record Branch
{
    /// <summary>
    /// Gets the branch ID.
    /// </summary>
    [JsonPropertyName("branch_id")]
    public long BranchId { get; init; }

    /// <summary>
    /// Gets the branch name.
    /// </summary>
    [JsonPropertyName("branch")]
    public string? Name { get; init; }

    /// <summary>
    /// Gets the address.
    /// </summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>
    /// Gets the state.
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>
    /// Gets the district.
    /// </summary>
    [JsonPropertyName("district")]
    public string? District { get; init; }
}

/// <summary>
/// Slug information.
/// </summary>
public sealed record Slug
{
    /// <summary>
    /// Gets the slug.
    /// </summary>
    [JsonPropertyName("slug")]
    public string? SlugValue { get; init; }

    /// <summary>
    /// Gets the slug name.
    /// </summary>
    [JsonPropertyName("slug_name")]
    public string? SlugName { get; init; }
}

/// <summary>
/// Result of getting tracking number.
/// </summary>
public sealed record TrackingNumberResult
{
    /// <summary>
    /// Gets the tracking number.
    /// </summary>
    [JsonPropertyName("tracking_number")]
    public string? TrackingNumber { get; init; }

    /// <summary>
    /// Gets the first mile tracking number.
    /// </summary>
    [JsonPropertyName("first_mile_tracking_number")]
    public string? FirstMileTrackingNumber { get; init; }

    /// <summary>
    /// Gets the plp number.
    /// </summary>
    [JsonPropertyName("plp_number")]
    public string? PlpNumber { get; init; }

    /// <summary>
    /// Gets the hint.
    /// </summary>
    [JsonPropertyName("hint")]
    public string? Hint { get; init; }
}

/// <summary>
/// Result of shipping an order.
/// </summary>
public sealed record ShipOrderResult
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string OrderSn { get; init; } = string.Empty;
}

/// <summary>
/// Result of getting tracking info.
/// </summary>
public sealed record TrackingInfoResult
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string? PackageNumber { get; init; }

    /// <summary>
    /// Gets the logistics status.
    /// </summary>
    [JsonPropertyName("logistics_status")]
    public string? LogisticsStatus { get; init; }

    /// <summary>
    /// Gets the tracking info.
    /// </summary>
    [JsonPropertyName("tracking_info")]
    public IReadOnlyList<TrackingEvent>? TrackingInfo { get; init; }
}

/// <summary>
/// Tracking event.
/// </summary>
public sealed record TrackingEvent
{
    /// <summary>
    /// Gets the update time.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Gets the logistics status.
    /// </summary>
    [JsonPropertyName("logistics_status")]
    public string? LogisticsStatus { get; init; }

    /// <summary>
    /// Gets the update time as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset UpdateTime => DateTimeOffset.FromUnixTimeSeconds(UpdateTimeUnix);
}

/// <summary>
/// Result of getting address list.
/// </summary>
public sealed record AddressListResult
{
    /// <summary>
    /// Gets the address list.
    /// </summary>
    [JsonPropertyName("address_list")]
    public IReadOnlyList<ShopAddress>? Addresses { get; init; }

    /// <summary>
    /// Gets whether to show pickup address.
    /// </summary>
    [JsonPropertyName("show_pickup_address")]
    public bool ShowPickupAddress { get; init; }
}

/// <summary>
/// Shop address.
/// </summary>
public sealed record ShopAddress
{
    /// <summary>
    /// Gets the address ID.
    /// </summary>
    [JsonPropertyName("address_id")]
    public long AddressId { get; init; }

    /// <summary>
    /// Gets the region.
    /// </summary>
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// Gets the state.
    /// </summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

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
    /// Gets the address.
    /// </summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>
    /// Gets the zipcode.
    /// </summary>
    [JsonPropertyName("zipcode")]
    public string? Zipcode { get; init; }

    /// <summary>
    /// Gets the address flag.
    /// </summary>
    [JsonPropertyName("address_flag")]
    public IReadOnlyList<string>? AddressFlag { get; init; }
}

/// <summary>
/// Result of getting logistics channels.
/// </summary>
public sealed record ChannelListResult
{
    /// <summary>
    /// Gets the logistics channel list.
    /// </summary>
    [JsonPropertyName("logistics_channel_list")]
    public IReadOnlyList<LogisticsChannel>? Channels { get; init; }
}

/// <summary>
/// Logistics channel.
/// </summary>
public sealed record LogisticsChannel
{
    /// <summary>
    /// Gets the logistics channel ID.
    /// </summary>
    [JsonPropertyName("logistics_channel_id")]
    public long ChannelId { get; init; }

    /// <summary>
    /// Gets the logistics channel name.
    /// </summary>
    [JsonPropertyName("logistics_channel_name")]
    public string? ChannelName { get; init; }

    /// <summary>
    /// Gets whether the channel is enabled.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; init; }

    /// <summary>
    /// Gets whether COD is enabled.
    /// </summary>
    [JsonPropertyName("cod_enabled")]
    public bool CodEnabled { get; init; }

    /// <summary>
    /// Gets the fee type.
    /// </summary>
    [JsonPropertyName("fee_type")]
    public string? FeeType { get; init; }

    /// <summary>
    /// Gets whether the channel is preferred.
    /// </summary>
    [JsonPropertyName("preferred")]
    public bool Preferred { get; init; }
}

/// <summary>
/// Result of updating a channel.
/// </summary>
public sealed record UpdateChannelResult
{
    /// <summary>
    /// Gets the logistics channel ID.
    /// </summary>
    [JsonPropertyName("logistics_channel_id")]
    public long ChannelId { get; init; }
}

/// <summary>
/// Result of deleting an address.
/// </summary>
public sealed record DeleteAddressResult
{
    /// <summary>
    /// Gets whether the deletion was successful.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; init; }
}

/// <summary>
/// Result of setting address config.
/// </summary>
public sealed record SetAddressConfigResult
{
    /// <summary>
    /// Gets the address ID.
    /// </summary>
    [JsonPropertyName("address_id")]
    public long? AddressId { get; init; }
}

/// <summary>
/// Result of getting shipping document parameter.
/// </summary>
public sealed record ShippingDocumentParameterResult
{
    /// <summary>
    /// Gets the result list.
    /// </summary>
    [JsonPropertyName("result_list")]
    public IReadOnlyList<ShippingDocumentParam>? Results { get; init; }
}

/// <summary>
/// Shipping document parameter.
/// </summary>
public sealed record ShippingDocumentParam
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string? PackageNumber { get; init; }

    /// <summary>
    /// Gets the suggest shipping document type.
    /// </summary>
    [JsonPropertyName("suggest_shipping_document_type")]
    public string? SuggestDocType { get; init; }

    /// <summary>
    /// Gets the selectable shipping document types.
    /// </summary>
    [JsonPropertyName("selectable_shipping_document_type")]
    public IReadOnlyList<string>? SelectableDocTypes { get; init; }

    /// <summary>
    /// Gets the fail error.
    /// </summary>
    [JsonPropertyName("fail_error")]
    public string? FailError { get; init; }

    /// <summary>
    /// Gets the fail message.
    /// </summary>
    [JsonPropertyName("fail_message")]
    public string? FailMessage { get; init; }
}

/// <summary>
/// Result of creating shipping document.
/// </summary>
public sealed record CreateShippingDocumentResult
{
    /// <summary>
    /// Gets the result list.
    /// </summary>
    [JsonPropertyName("result_list")]
    public IReadOnlyList<CreateDocumentStatus>? Results { get; init; }
}

/// <summary>
/// Create document status.
/// </summary>
public sealed record CreateDocumentStatus
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string? PackageNumber { get; init; }

    /// <summary>
    /// Gets the fail error.
    /// </summary>
    [JsonPropertyName("fail_error")]
    public string? FailError { get; init; }

    /// <summary>
    /// Gets the fail message.
    /// </summary>
    [JsonPropertyName("fail_message")]
    public string? FailMessage { get; init; }
}

/// <summary>
/// Result of getting shipping document result.
/// </summary>
public sealed record ShippingDocumentResultResponse
{
    /// <summary>
    /// Gets the result list.
    /// </summary>
    [JsonPropertyName("result_list")]
    public IReadOnlyList<DocumentResultStatus>? Results { get; init; }
}

/// <summary>
/// Document result status.
/// </summary>
public sealed record DocumentResultStatus
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string? PackageNumber { get; init; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Gets the fail error.
    /// </summary>
    [JsonPropertyName("fail_error")]
    public string? FailError { get; init; }

    /// <summary>
    /// Gets the fail message.
    /// </summary>
    [JsonPropertyName("fail_message")]
    public string? FailMessage { get; init; }
}

/// <summary>
/// Result of batch ship order.
/// </summary>
public sealed record BatchShipOrderResult
{
    /// <summary>
    /// Gets the result list.
    /// </summary>
    [JsonPropertyName("result_list")]
    public IReadOnlyList<BatchShipStatus>? Results { get; init; }
}

/// <summary>
/// Batch ship status.
/// </summary>
public sealed record BatchShipStatus
{
    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    /// <summary>
    /// Gets the package number.
    /// </summary>
    [JsonPropertyName("package_number")]
    public string? PackageNumber { get; init; }

    /// <summary>
    /// Gets the fail error.
    /// </summary>
    [JsonPropertyName("fail_error")]
    public string? FailError { get; init; }

    /// <summary>
    /// Gets the fail message.
    /// </summary>
    [JsonPropertyName("fail_message")]
    public string? FailMessage { get; init; }
}

/// <summary>
/// Pickup information for shipping.
/// </summary>
public sealed record PickupInfo
{
    /// <summary>
    /// Gets or sets the address ID.
    /// </summary>
    public long AddressId { get; init; }

    /// <summary>
    /// Gets or sets the pickup time ID.
    /// </summary>
    public string? PickupTimeId { get; init; }
}

/// <summary>
/// Dropoff information for shipping.
/// </summary>
public sealed record DropoffInfo
{
    /// <summary>
    /// Gets or sets the branch ID.
    /// </summary>
    public long? BranchId { get; init; }

    /// <summary>
    /// Gets or sets the sender real name.
    /// </summary>
    public string? SenderRealName { get; init; }

    /// <summary>
    /// Gets or sets the tracking number.
    /// </summary>
    public string? TrackingNumber { get; init; }

    /// <summary>
    /// Gets or sets the slug.
    /// </summary>
    public string? Slug { get; init; }
}

/// <summary>
/// Non-integrated shipping information.
/// </summary>
public sealed record NonIntegratedInfo
{
    /// <summary>
    /// Gets or sets the tracking number.
    /// </summary>
    public string TrackingNumber { get; init; } = string.Empty;
}
