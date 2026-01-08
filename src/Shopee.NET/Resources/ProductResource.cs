using Shopee.NET.Http;
using Shopee.NET.Models.Products;

namespace Shopee.NET.Resources;

/// <summary>
/// Product API resource. Provides access to product data and operations.
/// </summary>
public sealed class ProductResource
{
    private const string BasePath = "/api/v2/product";
    private readonly ShopeeHttpClient _http;

    internal ProductResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets a paginated list of products.
    /// </summary>
    /// <param name="request">The list request parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product list result.</returns>
    public Task<ProductListResult> GetListAsync(
        ProductListRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        request ??= new ProductListRequest();

        return _http.GetAsync<ProductListResult>(
            $"{BasePath}/get_item_list",
            new
            {
                request.Offset,
                request.PageSize,
                ItemStatus = request.ItemStatus ?? "NORMAL",
                request.UpdateTimeFrom,
                request.UpdateTimeTo
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets detailed information for specific products.
    /// </summary>
    /// <param name="itemIds">Product IDs (max 50).</param>
    /// <param name="needTaxInfo">Whether to include tax info.</param>
    /// <param name="needComplaintPolicy">Whether to include complaint policy.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product detail result.</returns>
    public Task<ProductDetailResult> GetDetailsAsync(
        long[] itemIds,
        bool needTaxInfo = false,
        bool needComplaintPolicy = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        if (itemIds.Length == 0 || itemIds.Length > 50)
            throw new ArgumentException("Must provide 1-50 item IDs", nameof(itemIds));

        return _http.GetAsync<ProductDetailResult>(
            $"{BasePath}/get_item_base_info",
            new
            {
                ItemIdList = string.Join(",", itemIds),
                NeedTaxInfo = needTaxInfo,
                NeedComplaintPolicy = needComplaintPolicy
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets product categories for the shop's marketplace.
    /// </summary>
    /// <param name="language">Optional language code.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The category result.</returns>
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
    /// <param name="categoryId">The category ID.</param>
    /// <param name="language">Optional language code.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The attribute result.</returns>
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

    /// <summary>
    /// Gets attribute tree for categories.
    /// </summary>
    /// <param name="categoryIds">The category IDs.</param>
    /// <param name="language">Optional language code.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The attribute result.</returns>
    public Task<AttributeResult> GetAttributeTreeAsync(
        long[] categoryIds,
        string? language = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(categoryIds);
        if (categoryIds.Length == 0)
            throw new ArgumentException("Must provide at least one category ID", nameof(categoryIds));

        return _http.GetAsync<AttributeResult>(
            $"{BasePath}/get_attribute_tree",
            new { CategoryIdList = string.Join(",", categoryIds), Language = language },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets brands for a specific category.
    /// </summary>
    /// <param name="categoryId">The category ID.</param>
    /// <param name="offset">Starting entry. Default: 0.</param>
    /// <param name="pageSize">Number of entries. Default: 10.</param>
    /// <param name="status">Brand status. Default: 1 (normal).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The brand list result.</returns>
    public Task<BrandListResult> GetBrandsAsync(
        long categoryId,
        int offset = 0,
        int pageSize = 10,
        int status = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);

        return _http.GetAsync<BrandListResult>(
            $"{BasePath}/get_brand_list",
            new { CategoryId = categoryId, Offset = offset, PageSize = pageSize, Status = status },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets model list for a product with variations.
    /// </summary>
    /// <param name="itemId">The item ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The model list result.</returns>
    public Task<ModelListResult> GetModelListAsync(
        long itemId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);

        return _http.GetAsync<ModelListResult>(
            $"{BasePath}/get_model_list",
            new { ItemId = itemId },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets comments for products.
    /// </summary>
    /// <param name="cursor">Cursor for pagination.</param>
    /// <param name="pageSize">Number of entries. Default: 20.</param>
    /// <param name="itemId">Optional item ID filter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The comment result.</returns>
    public Task<CommentResult> GetCommentsAsync(
        string? cursor = null,
        int pageSize = 20,
        long? itemId = null,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<CommentResult>(
            $"{BasePath}/get_comment",
            new { Cursor = cursor ?? string.Empty, PageSize = pageSize, ItemId = itemId },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Replies to a product comment.
    /// </summary>
    /// <param name="commentId">The comment ID.</param>
    /// <param name="comment">The reply content.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The reply result.</returns>
    public Task<ReplyCommentResult> ReplyCommentAsync(
        long commentId,
        string comment,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(commentId);
        ArgumentException.ThrowIfNullOrWhiteSpace(comment);

        return _http.PostAsync<ReplyCommentResult>(
            $"{BasePath}/reply_comment",
            new
            {
                CommentList = new[]
                {
                    new { CommentId = commentId, Comment = comment }
                }
            },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Boosts items to increase visibility.
    /// </summary>
    /// <param name="itemIds">The item IDs to boost.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The boost result.</returns>
    public Task<BoostItemResult> BoostItemsAsync(
        long[] itemIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        if (itemIds.Length == 0)
            throw new ArgumentException("Must provide at least one item ID", nameof(itemIds));

        return _http.PostAsync<BoostItemResult>(
            $"{BasePath}/boost_item",
            new { ItemIdList = itemIds },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets the list of currently boosted items.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The boosted list result.</returns>
    public Task<BoostedListResult> GetBoostedListAsync(
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<BoostedListResult>(
            $"{BasePath}/get_boosted_list",
            queryParams: null,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Adds a new product.
    /// </summary>
    /// <param name="itemData">The item data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The item result with the new item ID.</returns>
    public Task<ItemResult> AddItemAsync(
        object itemData,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(itemData);

        return _http.PostAsync<ItemResult>(
            $"{BasePath}/add_item",
            itemData,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="itemId">The item ID to update.</param>
    /// <param name="itemData">The updated item data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The item result.</returns>
    public Task<ItemResult> UpdateItemAsync(
        long itemId,
        object itemData,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);
        ArgumentNullException.ThrowIfNull(itemData);

        // Merge item_id into the data object using a dictionary
        var data = new Dictionary<string, object> { ["item_id"] = itemId };
        foreach (var prop in itemData.GetType().GetProperties())
        {
            var value = prop.GetValue(itemData);
            if (value is not null)
            {
                data[ToSnakeCase(prop.Name)] = value;
            }
        }

        return _http.PostAsync<ItemResult>(
            $"{BasePath}/update_item",
            data,
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Deletes a product.
    /// </summary>
    /// <param name="itemId">The item ID to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The item result.</returns>
    public Task<ItemResult> DeleteItemAsync(
        long itemId,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);

        return _http.PostAsync<ItemResult>(
            $"{BasePath}/delete_item",
            new { ItemId = itemId },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Initializes tier variation for a product.
    /// </summary>
    /// <param name="itemId">The item ID.</param>
    /// <param name="tierVariation">The tier variation data.</param>
    /// <param name="model">The model data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The model list result.</returns>
    public Task<ModelListResult> InitTierVariationAsync(
        long itemId,
        object tierVariation,
        object model,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);
        ArgumentNullException.ThrowIfNull(tierVariation);
        ArgumentNullException.ThrowIfNull(model);

        return _http.PostAsync<ModelListResult>(
            $"{BasePath}/init_tier_variation",
            new { ItemId = itemId, TierVariation = tierVariation, Model = model },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Updates tier variation for a product.
    /// </summary>
    /// <param name="itemId">The item ID.</param>
    /// <param name="tierVariation">The tier variation data.</param>
    /// <param name="modelList">The model list data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The model list result.</returns>
    public Task<ModelListResult> UpdateTierVariationAsync(
        long itemId,
        object tierVariation,
        object modelList,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);
        ArgumentNullException.ThrowIfNull(tierVariation);
        ArgumentNullException.ThrowIfNull(modelList);

        return _http.PostAsync<ModelListResult>(
            $"{BasePath}/update_tier_variation",
            new { ItemId = itemId, TierVariation = tierVariation, ModelList = modelList },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Adds models to a product with variations.
    /// </summary>
    /// <param name="itemId">The item ID.</param>
    /// <param name="modelList">The model list data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The model list result.</returns>
    public Task<ModelListResult> AddModelAsync(
        long itemId,
        object modelList,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(itemId);
        ArgumentNullException.ThrowIfNull(modelList);

        return _http.PostAsync<ModelListResult>(
            $"{BasePath}/add_model",
            new { ItemId = itemId, ModelList = modelList },
            requiresAuth: true,
            cancellationToken);
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        var result = new System.Text.StringBuilder();
        for (var i = 0; i < input.Length; i++)
        {
            var c = input[i];
            if (char.IsUpper(c))
            {
                if (i > 0) result.Append('_');
                result.Append(char.ToLowerInvariant(c));
            }
            else
            {
                result.Append(c);
            }
        }
        return result.ToString();
    }
}
