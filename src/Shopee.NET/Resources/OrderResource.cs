using Shopee.NET.Http;
using Shopee.NET.Models.Orders;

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
    /// <param name="request">The list request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order list result.</returns>
    public Task<OrderListResult> GetListAsync(
        OrderListRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        request ??= new OrderListRequest
        {
            TimeFrom = DateTimeOffset.UtcNow.AddDays(-7).ToUnixTimeSeconds(),
            TimeTo = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        var queryParams = new
        {
            request.TimeRangeField,
            request.TimeFrom,
            request.TimeTo,
            request.PageSize,
            request.Cursor,
            request.OrderStatus,
            ResponseOptionalFields = request.ResponseOptionalFields is not null
                ? string.Join(",", request.ResponseOptionalFields)
                : null
        };

        return _http.GetAsync<OrderListResult>(
            $"{BasePath}/get_order_list",
            queryParams,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets detailed information for specific orders.
    /// </summary>
    /// <param name="orderSnList">Order serial numbers (max 50).</param>
    /// <param name="responseFields">Optional fields to include in response.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order detail result.</returns>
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
    /// Gets orders ready to ship.
    /// </summary>
    /// <param name="cursor">Cursor for pagination.</param>
    /// <param name="pageSize">Number of entries per page. Default: 20.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The shipment list result.</returns>
    public Task<ShipmentListResult> GetShipmentListAsync(
        string? cursor = null,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ShipmentListResult>(
            $"{BasePath}/get_shipment_list",
            new { Cursor = cursor, PageSize = pageSize },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Cancels an order.
    /// </summary>
    /// <param name="orderSn">The order serial number.</param>
    /// <param name="cancelReason">The cancellation reason.</param>
    /// <param name="itemList">Optional list of items to cancel (for partial cancellation).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cancel result.</returns>
    public Task<CancelOrderResult> CancelAsync(
        string orderSn,
        string cancelReason,
        object[]? itemList = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);
        ArgumentException.ThrowIfNullOrWhiteSpace(cancelReason);

        return _http.PostAsync<CancelOrderResult>(
            $"{BasePath}/cancel_order",
            new { OrderSn = orderSn, CancelReason = cancelReason, ItemList = itemList ?? Array.Empty<object>() },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Handles a buyer's cancellation request.
    /// </summary>
    /// <param name="orderSn">The order serial number.</param>
    /// <param name="accept">Whether to accept (true) or reject (false) the cancellation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The handle cancellation result.</returns>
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
    /// Sets a note for an order.
    /// </summary>
    /// <param name="orderSn">The order serial number.</param>
    /// <param name="note">The note content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The set note result.</returns>
    public Task<SetNoteResult> SetNoteAsync(
        string orderSn,
        string note,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.PostAsync<SetNoteResult>(
            $"{BasePath}/set_note",
            new { OrderSn = orderSn, Note = note ?? string.Empty },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Splits an order into multiple packages.
    /// </summary>
    /// <param name="orderSn">The order serial number.</param>
    /// <param name="packageList">The list of packages with items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The split order result.</returns>
    public Task<SplitOrderResult> SplitOrderAsync(
        string orderSn,
        object[] packageList,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);
        ArgumentNullException.ThrowIfNull(packageList);
        if (packageList.Length == 0)
            throw new ArgumentException("Must provide at least one package", nameof(packageList));

        return _http.PostAsync<SplitOrderResult>(
            $"{BasePath}/split_order",
            new { OrderSn = orderSn, PackageList = packageList },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Undoes order split. Can only be used when order status is READY_TO_SHIP.
    /// </summary>
    /// <param name="orderSn">The order serial number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The unsplit order result.</returns>
    public Task<UnsplitOrderResult> UnsplitOrderAsync(
        string orderSn,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.PostAsync<UnsplitOrderResult>(
            $"{BasePath}/unsplit_order",
            new { OrderSn = orderSn },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets orders pending invoice upload (PH and BR only).
    /// </summary>
    /// <param name="cursor">Cursor for pagination.</param>
    /// <param name="pageSize">Number of entries per page. Default: 20.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The pending invoice result.</returns>
    public Task<PendingInvoiceResult> GetPendingBuyerInvoiceOrderListAsync(
        string? cursor = null,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<PendingInvoiceResult>(
            $"{BasePath}/get_pending_buyer_invoice_order_list",
            new { Cursor = cursor, PageSize = pageSize },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets buyer invoice information for orders.
    /// </summary>
    /// <param name="orderSnList">Order serial numbers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The buyer invoice info result.</returns>
    public Task<BuyerInvoiceInfoResult> GetBuyerInvoiceInfoAsync(
        string[] orderSnList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderSnList);
        if (orderSnList.Length == 0)
            throw new ArgumentException("Must provide at least one order SN", nameof(orderSnList));

        var queries = orderSnList.Select(sn => new { OrderSn = sn }).ToArray();

        return _http.PostAsync<BuyerInvoiceInfoResult>(
            $"{BasePath}/get_buyer_invoice_info",
            new { Queries = queries },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Downloads invoice document (PH and BR only).
    /// </summary>
    /// <param name="orderSn">The order serial number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The invoice document bytes.</returns>
    public Task<byte[]> DownloadInvoiceDocAsync(
        string orderSn,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.PostForBytesAsync(
            $"{BasePath}/download_invoice_doc",
            new { OrderSn = orderSn },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets a paginated list of bookings.
    /// </summary>
    /// <param name="request">The list request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The booking list result.</returns>
    public Task<BookingListResult> GetBookingListAsync(
        BookingListRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        request ??= new BookingListRequest
        {
            TimeFrom = DateTimeOffset.UtcNow.AddDays(-7).ToUnixTimeSeconds(),
            TimeTo = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        return _http.GetAsync<BookingListResult>(
            $"{BasePath}/get_booking_list",
            new
            {
                request.TimeRangeField,
                request.TimeFrom,
                request.TimeTo,
                request.PageSize,
                request.Cursor
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets detailed information for specific bookings.
    /// </summary>
    /// <param name="bookingSnList">Booking serial numbers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The booking detail result.</returns>
    public Task<BookingDetailResult> GetBookingDetailsAsync(
        string[] bookingSnList,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(bookingSnList);
        if (bookingSnList.Length == 0)
            throw new ArgumentException("Must provide at least one booking SN", nameof(bookingSnList));

        return _http.GetAsync<BookingDetailResult>(
            $"{BasePath}/get_booking_detail",
            new { BookingSnList = string.Join(",", bookingSnList) },
            requiresAuth: true,
            cancellationToken);
    }
}
