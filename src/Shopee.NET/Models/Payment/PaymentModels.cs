using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Payment;

/// <summary>
/// Result of getting escrow detail.
/// </summary>
public sealed record EscrowDetailResult
{
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    [JsonPropertyName("buyer_user_name")]
    public string? BuyerUserName { get; init; }

    [JsonPropertyName("return_order_sn_list")]
    public IReadOnlyList<string>? ReturnOrderSnList { get; init; }

    [JsonPropertyName("order_income")]
    public OrderIncome? OrderIncome { get; init; }
}

/// <summary>
/// Order income breakdown.
/// </summary>
public sealed record OrderIncome
{
    [JsonPropertyName("escrow_amount")]
    public decimal EscrowAmount { get; init; }

    [JsonPropertyName("buyer_total_amount")]
    public decimal BuyerTotalAmount { get; init; }

    [JsonPropertyName("original_price")]
    public decimal OriginalPrice { get; init; }

    [JsonPropertyName("seller_discount")]
    public decimal SellerDiscount { get; init; }

    [JsonPropertyName("shopee_discount")]
    public decimal ShopeeDiscount { get; init; }

    [JsonPropertyName("voucher_from_seller")]
    public decimal VoucherFromSeller { get; init; }

    [JsonPropertyName("voucher_from_shopee")]
    public decimal VoucherFromShopee { get; init; }

    [JsonPropertyName("coins")]
    public decimal Coins { get; init; }

    [JsonPropertyName("buyer_paid_shipping_fee")]
    public decimal BuyerPaidShippingFee { get; init; }

    [JsonPropertyName("buyer_transaction_fee")]
    public decimal BuyerTransactionFee { get; init; }

    [JsonPropertyName("cross_border_tax")]
    public decimal CrossBorderTax { get; init; }

    [JsonPropertyName("payment_promotion")]
    public decimal PaymentPromotion { get; init; }

    [JsonPropertyName("commission_fee")]
    public decimal CommissionFee { get; init; }

    [JsonPropertyName("service_fee")]
    public decimal ServiceFee { get; init; }

    [JsonPropertyName("seller_transaction_fee")]
    public decimal SellerTransactionFee { get; init; }

    [JsonPropertyName("seller_lost_compensation")]
    public decimal SellerLostCompensation { get; init; }

    [JsonPropertyName("seller_coin_cash_back")]
    public decimal SellerCoinCashBack { get; init; }

    [JsonPropertyName("escrow_tax")]
    public decimal EscrowTax { get; init; }

    [JsonPropertyName("final_shipping_fee")]
    public decimal FinalShippingFee { get; init; }

    [JsonPropertyName("actual_shipping_fee")]
    public decimal ActualShippingFee { get; init; }
}

/// <summary>
/// Result of getting wallet transactions.
/// </summary>
public sealed record WalletTransactionListResult
{
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    [JsonPropertyName("transaction_list")]
    public IReadOnlyList<WalletTransaction>? Transactions { get; init; }
}

/// <summary>
/// Wallet transaction.
/// </summary>
public sealed record WalletTransaction
{
    [JsonPropertyName("transaction_id")]
    public long TransactionId { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("wallet_type")]
    public string? WalletType { get; init; }

    [JsonPropertyName("transaction_type")]
    public string? TransactionType { get; init; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("current_balance")]
    public decimal CurrentBalance { get; init; }

    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }

    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    [JsonPropertyName("refund_sn")]
    public string? RefundSn { get; init; }

    [JsonPropertyName("withdrawal_id")]
    public long? WithdrawalId { get; init; }

    [JsonIgnore]
    public DateTimeOffset CreateTime => DateTimeOffset.FromUnixTimeSeconds(CreateTimeUnix);
}

/// <summary>
/// Result of getting payout detail.
/// </summary>
public sealed record PayoutDetailResult
{
    [JsonPropertyName("payout_info_list")]
    public IReadOnlyList<PayoutInfo>? PayoutInfoList { get; init; }
}

/// <summary>
/// Payout information.
/// </summary>
public sealed record PayoutInfo
{
    [JsonPropertyName("payout_time")]
    public long PayoutTimeUnix { get; init; }

    [JsonPropertyName("amount")]
    public decimal Amount { get; init; }

    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonPropertyName("payout_type")]
    public string? PayoutType { get; init; }
}

/// <summary>
/// Result of getting payment method list.
/// </summary>
public sealed record PaymentMethodListResult
{
    [JsonPropertyName("payment_method_list")]
    public IReadOnlyList<PaymentMethod>? PaymentMethods { get; init; }
}

/// <summary>
/// Payment method.
/// </summary>
public sealed record PaymentMethod
{
    [JsonPropertyName("payment_method")]
    public string? Method { get; init; }

    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }
}
