using Shopee.NET.Http;
using Shopee.NET.Models.Returns;

namespace Shopee.NET.Resources;

/// <summary>
/// Returns API resource. Provides return/refund management.
/// </summary>
public sealed class ReturnsResource
{
    private const string BasePath = "/api/v2/returns";
    private readonly ShopeeHttpClient _http;

    internal ReturnsResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets return list.
    /// </summary>
    public Task<ReturnListResult> GetListAsync(
        int pageNo = 1,
        int pageSize = 40,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<ReturnListResult>(
            $"{BasePath}/get_return_list",
            new { PageNo = pageNo, PageSize = pageSize },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets return detail.
    /// </summary>
    public Task<ReturnDetailResult> GetDetailAsync(
        string returnSn,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(returnSn);

        return _http.GetAsync<ReturnDetailResult>(
            $"{BasePath}/get_return_detail",
            new { ReturnSn = returnSn },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Confirms return request.
    /// </summary>
    public Task<ReturnActionResult> ConfirmAsync(
        string returnSn,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(returnSn);

        return _http.PostAsync<ReturnActionResult>(
            $"{BasePath}/confirm",
            new { ReturnSn = returnSn },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Disputes return request.
    /// </summary>
    public Task<ReturnActionResult> DisputeAsync(
        string returnSn,
        string email,
        long disputeReasonId,
        string? disputeTextReason = null,
        string[]? images = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(returnSn);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        return _http.PostAsync<ReturnActionResult>(
            $"{BasePath}/dispute",
            new
            {
                ReturnSn = returnSn,
                Email = email,
                DisputeReason = disputeReasonId,
                DisputeTextReason = disputeTextReason,
                Images = images
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets available dispute reasons.
    /// </summary>
    public Task<DisputeReasonResult> GetReturnDisputeReasonAsync(
        string returnSn,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(returnSn);

        return _http.GetAsync<DisputeReasonResult>(
            $"{BasePath}/get_return_dispute_reason",
            new { ReturnSn = returnSn },
            requiresAuth: true,
            cancellationToken);
    }
}
