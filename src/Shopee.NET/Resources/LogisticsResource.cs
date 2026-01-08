using Shopee.NET.Http;
using Shopee.NET.Models.Logistics;

namespace Shopee.NET.Resources;

/// <summary>
/// Logistics API resource. Provides full logistics management capabilities.
/// </summary>
public sealed class LogisticsResource
{
    private const string BasePath = "/api/v2/logistics";
    private readonly ShopeeHttpClient _http;

    internal LogisticsResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets shipping parameter for an order.
    /// </summary>
    public Task<ShippingParameterResult> GetShippingParameterAsync(
        string orderSn,
        string? packageNumber = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.GetAsync<ShippingParameterResult>(
            $"{BasePath}/get_shipping_parameter",
            new { OrderSn = orderSn, PackageNumber = packageNumber ?? string.Empty },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets tracking number for an order.
    /// </summary>
    public Task<TrackingNumberResult> GetTrackingNumberAsync(
        string orderSn,
        string? packageNumber = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.GetAsync<TrackingNumberResult>(
            $"{BasePath}/get_tracking_number",
            new { OrderSn = orderSn, PackageNumber = packageNumber },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Ships an order.
    /// </summary>
    public Task<ShipOrderResult> ShipOrderAsync(
        string orderSn,
        string? packageNumber = null,
        PickupInfo? pickup = null,
        DropoffInfo? dropoff = null,
        NonIntegratedInfo? nonIntegrated = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.PostAsync<ShipOrderResult>(
            $"{BasePath}/ship_order",
            new
            {
                OrderSn = orderSn,
                PackageNumber = packageNumber ?? string.Empty,
                Pickup = pickup is not null ? new { pickup.AddressId, pickup.PickupTimeId } : null,
                Dropoff = dropoff is not null ? new { dropoff.BranchId, dropoff.SenderRealName, dropoff.TrackingNumber, dropoff.Slug } : null,
                NonIntegrated = nonIntegrated is not null ? new { nonIntegrated.TrackingNumber } : null
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Updates shipping order for retry.
    /// </summary>
    public Task<ShipOrderResult> UpdateShippingOrderAsync(
        string orderSn,
        string? packageNumber = null,
        PickupInfo? pickup = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.PostAsync<ShipOrderResult>(
            $"{BasePath}/update_shipping_order",
            new
            {
                OrderSn = orderSn,
                PackageNumber = packageNumber ?? string.Empty,
                Pickup = pickup is not null ? new { pickup.AddressId, pickup.PickupTimeId } : null
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets tracking info for an order.
    /// </summary>
    public Task<TrackingInfoResult> GetTrackingInfoAsync(
        string orderSn,
        string? packageNumber = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.GetAsync<TrackingInfoResult>(
            $"{BasePath}/get_tracking_info",
            new { OrderSn = orderSn, PackageNumber = packageNumber ?? string.Empty },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets address list for the shop.
    /// </summary>
    public Task<AddressListResult> GetAddressListAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<AddressListResult>(
            $"{BasePath}/get_address_list",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Sets address configuration for the shop.
    /// </summary>
    public Task<SetAddressConfigResult> SetAddressConfigAsync(
        object[] addressTypeConfig,
        bool showPickupAddress = true,
        CancellationToken cancellationToken = default)
    {
        return _http.PostAsync<SetAddressConfigResult>(
            $"{BasePath}/set_address_config",
            new { AddressTypeConfig = addressTypeConfig, ShowPickupAddress = showPickupAddress },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Deletes an address.
    /// </summary>
    public Task<DeleteAddressResult> DeleteAddressAsync(
        long addressId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(addressId);

        return _http.PostAsync<DeleteAddressResult>(
            $"{BasePath}/delete_address",
            new { AddressId = addressId },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets logistics channel list.
    /// </summary>
    public Task<ChannelListResult> GetChannelListAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ChannelListResult>(
            $"{BasePath}/get_channel_list",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Updates a logistics channel.
    /// </summary>
    public Task<UpdateChannelResult> UpdateChannelAsync(
        long channelId,
        bool enabled = true,
        bool codEnabled = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(channelId);

        return _http.PostAsync<UpdateChannelResult>(
            $"{BasePath}/update_channel",
            new { LogisticsChannelId = channelId, Enabled = enabled, CodEnabled = codEnabled },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets shipping document parameter.
    /// </summary>
    public Task<ShippingDocumentParameterResult> GetShippingDocumentParameterAsync(
        object[] orderList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderList);

        return _http.PostAsync<ShippingDocumentParameterResult>(
            $"{BasePath}/get_shipping_document_parameter",
            new { OrderList = orderList },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Creates shipping document task.
    /// </summary>
    public Task<CreateShippingDocumentResult> CreateShippingDocumentAsync(
        object[] orderList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderList);

        return _http.PostAsync<CreateShippingDocumentResult>(
            $"{BasePath}/create_shipping_document",
            new { OrderList = orderList },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets shipping document result status.
    /// </summary>
    public Task<ShippingDocumentResultResponse> GetShippingDocumentResultAsync(
        object[] orderList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderList);

        return _http.PostAsync<ShippingDocumentResultResponse>(
            $"{BasePath}/get_shipping_document_result",
            new { OrderList = orderList },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Downloads shipping document.
    /// </summary>
    public Task<byte[]> DownloadShippingDocumentAsync(
        object[] orderList,
        string shippingDocumentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderList);
        ArgumentException.ThrowIfNullOrWhiteSpace(shippingDocumentType);

        return _http.PostForBytesAsync(
            $"{BasePath}/download_shipping_document",
            new { OrderList = orderList, ShippingDocumentType = shippingDocumentType },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Batch ships orders.
    /// </summary>
    public Task<BatchShipOrderResult> BatchShipOrderAsync(
        object[] orderList,
        PickupInfo? pickup = null,
        DropoffInfo? dropoff = null,
        NonIntegratedInfo? nonIntegrated = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderList);

        return _http.PostAsync<BatchShipOrderResult>(
            $"{BasePath}/batch_ship_order",
            new
            {
                OrderList = orderList,
                Pickup = pickup is not null ? new { pickup.AddressId, pickup.PickupTimeId } : null,
                Dropoff = dropoff is not null ? new { dropoff.BranchId, dropoff.SenderRealName, dropoff.TrackingNumber, dropoff.Slug } : null,
                NonIntegrated = nonIntegrated is not null ? new { nonIntegrated.TrackingNumber } : null
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets shipping document data info for airwaybill printing.
    /// </summary>
    public Task<object> GetShippingDocumentDataInfoAsync(
        string orderSn,
        string? packageNumber = null,
        object? recipientAddressInfo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.PostAsync<object>(
            $"{BasePath}/get_shipping_document_data_info",
            new
            {
                OrderSn = orderSn,
                PackageNumber = packageNumber ?? string.Empty,
                RecipientAddressInfo = recipientAddressInfo ?? new { }
            },
            requiresAuth: true,
            cancellationToken);
    }
}
