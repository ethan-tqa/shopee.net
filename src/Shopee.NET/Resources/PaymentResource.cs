using Shopee.NET.Http;
using Shopee.NET.Models.Payment;

namespace Shopee.NET.Resources;

/// <summary>
/// Payment API resource. Provides payment and wallet information.
/// </summary>
public sealed class PaymentResource
{
    private const string BasePath = "/api/v2/payment";
    private readonly ShopeeHttpClient _http;

    internal PaymentResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets escrow detail for an order.
    /// </summary>
    public Task<EscrowDetailResult> GetEscrowDetailAsync(
        string orderSn,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderSn);

        return _http.GetAsync<EscrowDetailResult>(
            $"{BasePath}/get_escrow_detail",
            new { OrderSn = orderSn },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets wallet transaction list.
    /// </summary>
    public Task<WalletTransactionListResult> GetWalletTransactionListAsync(
        long createTimeFrom,
        long createTimeTo,
        string? walletType = null,
        string? transactionType = null,
        int pageSize = 20,
        string? cursor = null,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<WalletTransactionListResult>(
            $"{BasePath}/get_wallet_transaction_list",
            new
            {
                CreateTimeFrom = createTimeFrom,
                CreateTimeTo = createTimeTo,
                WalletType = walletType,
                TransactionType = transactionType,
                PageSize = pageSize,
                Cursor = cursor
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets payout detail.
    /// </summary>
    public Task<PayoutDetailResult> GetPayoutDetailAsync(
        string? pageNo = null,
        string? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<PayoutDetailResult>(
            $"{BasePath}/get_payout_detail",
            new { PageNo = pageNo, PageSize = pageSize },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets payment method list.
    /// </summary>
    public Task<PaymentMethodListResult> GetPaymentMethodListAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<PaymentMethodListResult>(
            $"{BasePath}/get_payment_method_list",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }
}
