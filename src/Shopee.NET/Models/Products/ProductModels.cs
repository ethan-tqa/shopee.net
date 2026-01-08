using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Products;

/// <summary>
/// Request parameters for getting product list.
/// </summary>
public sealed record ProductListRequest
{
    /// <summary>
    /// Specifies the starting entry of data to return. Default: 0.
    /// </summary>
    public int Offset { get; init; }

    /// <summary>
    /// Number of entries to return. Default: 20. Max: 100.
    /// </summary>
    public int PageSize { get; init; } = 20;

    /// <summary>
    /// Item status filter. Values: NORMAL, BANNED, DELETED, UNLIST.
    /// </summary>
    public string? ItemStatus { get; init; }

    /// <summary>
    /// Filter items updated after this Unix timestamp.
    /// </summary>
    public long? UpdateTimeFrom { get; init; }

    /// <summary>
    /// Filter items updated before this Unix timestamp.
    /// </summary>
    public long? UpdateTimeTo { get; init; }
}

/// <summary>
/// Result of getting product list.
/// </summary>
public sealed record ProductListResult
{
    /// <summary>
    /// Gets the list of items.
    /// </summary>
    [JsonPropertyName("item")]
    public IReadOnlyList<ProductSummary> Items { get; init; } = [];

    /// <summary>
    /// Gets the total count of items.
    /// </summary>
    [JsonPropertyName("total_count")]
    public int TotalCount { get; init; }

    /// <summary>
    /// Gets whether there are more items.
    /// </summary>
    [JsonPropertyName("has_next_page")]
    public bool HasNextPage { get; init; }

    /// <summary>
    /// Gets the offset for the next page.
    /// </summary>
    [JsonPropertyName("next_offset")]
    public int? NextOffset { get; init; }
}

/// <summary>
/// Summary information for a product.
/// </summary>
public sealed record ProductSummary
{
    /// <summary>
    /// Gets the item ID.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }

    /// <summary>
    /// Gets the item status.
    /// </summary>
    [JsonPropertyName("item_status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the update time as Unix timestamp.
    /// </summary>
    [JsonPropertyName("update_time")]
    public long UpdateTimeUnix { get; init; }

    /// <summary>
    /// Gets the update time as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset UpdateTime => DateTimeOffset.FromUnixTimeSeconds(UpdateTimeUnix);
}

/// <summary>
/// Result of getting product details.
/// </summary>
public sealed record ProductDetailResult
{
    /// <summary>
    /// Gets the list of items.
    /// </summary>
    [JsonPropertyName("item_list")]
    public IReadOnlyList<ProductDetail> Items { get; init; } = [];
}

/// <summary>
/// Detailed information for a product.
/// </summary>
public sealed record ProductDetail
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
    /// Gets the item description.
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// Gets the item SKU.
    /// </summary>
    [JsonPropertyName("item_sku")]
    public string Sku { get; init; } = string.Empty;

    /// <summary>
    /// Gets the item status.
    /// </summary>
    [JsonPropertyName("item_status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// Gets the category ID.
    /// </summary>
    [JsonPropertyName("category_id")]
    public long CategoryId { get; init; }

    /// <summary>
    /// Gets the brand information.
    /// </summary>
    [JsonPropertyName("brand")]
    public ProductBrand? Brand { get; init; }

    /// <summary>
    /// Gets the price information.
    /// </summary>
    [JsonPropertyName("price_info")]
    public IReadOnlyList<PriceInfo> Prices { get; init; } = [];

    /// <summary>
    /// Gets the stock information.
    /// </summary>
    [JsonPropertyName("stock_info_v2")]
    public StockInfo? Stock { get; init; }

    /// <summary>
    /// Gets the image information.
    /// </summary>
    [JsonPropertyName("image")]
    public ProductImages? Images { get; init; }

    /// <summary>
    /// Gets the item weight in kg.
    /// </summary>
    [JsonPropertyName("weight")]
    public decimal? Weight { get; init; }

    /// <summary>
    /// Gets the dimension information.
    /// </summary>
    [JsonPropertyName("dimension")]
    public ProductDimension? Dimension { get; init; }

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
    /// Gets the create time as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset CreateTime => DateTimeOffset.FromUnixTimeSeconds(CreateTimeUnix);

    /// <summary>
    /// Gets the update time as DateTimeOffset.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset UpdateTime => DateTimeOffset.FromUnixTimeSeconds(UpdateTimeUnix);
}

/// <summary>
/// Brand information.
/// </summary>
public sealed record ProductBrand
{
    /// <summary>
    /// Gets the brand ID.
    /// </summary>
    [JsonPropertyName("brand_id")]
    public long BrandId { get; init; }

    /// <summary>
    /// Gets the original brand name.
    /// </summary>
    [JsonPropertyName("original_brand_name")]
    public string Name { get; init; } = string.Empty;
}

/// <summary>
/// Price information.
/// </summary>
public sealed record PriceInfo
{
    /// <summary>
    /// Gets the currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the original price.
    /// </summary>
    [JsonPropertyName("original_price")]
    public decimal OriginalPrice { get; init; }

    /// <summary>
    /// Gets the current price.
    /// </summary>
    [JsonPropertyName("current_price")]
    public decimal CurrentPrice { get; init; }
}

/// <summary>
/// Stock information.
/// </summary>
public sealed record StockInfo
{
    /// <summary>
    /// Gets the summary information.
    /// </summary>
    [JsonPropertyName("summary_info")]
    public StockSummary? Summary { get; init; }

    /// <summary>
    /// Gets the seller stock.
    /// </summary>
    [JsonPropertyName("seller_stock")]
    public IReadOnlyList<SellerStock>? SellerStock { get; init; }
}

/// <summary>
/// Stock summary information.
/// </summary>
public sealed record StockSummary
{
    /// <summary>
    /// Gets the total reserved stock.
    /// </summary>
    [JsonPropertyName("total_reserved_stock")]
    public int ReservedStock { get; init; }

    /// <summary>
    /// Gets the total available stock.
    /// </summary>
    [JsonPropertyName("total_available_stock")]
    public int AvailableStock { get; init; }
}

/// <summary>
/// Seller stock information.
/// </summary>
public sealed record SellerStock
{
    /// <summary>
    /// Gets the location ID.
    /// </summary>
    [JsonPropertyName("location_id")]
    public string? LocationId { get; init; }

    /// <summary>
    /// Gets the stock count.
    /// </summary>
    [JsonPropertyName("stock")]
    public int Stock { get; init; }
}

/// <summary>
/// Product images information.
/// </summary>
public sealed record ProductImages
{
    /// <summary>
    /// Gets the list of image URLs.
    /// </summary>
    [JsonPropertyName("image_url_list")]
    public IReadOnlyList<string> Urls { get; init; } = [];

    /// <summary>
    /// Gets the list of image IDs.
    /// </summary>
    [JsonPropertyName("image_id_list")]
    public IReadOnlyList<string> Ids { get; init; } = [];
}

/// <summary>
/// Product dimension information.
/// </summary>
public sealed record ProductDimension
{
    /// <summary>
    /// Gets the package length in cm.
    /// </summary>
    [JsonPropertyName("package_length")]
    public int PackageLength { get; init; }

    /// <summary>
    /// Gets the package width in cm.
    /// </summary>
    [JsonPropertyName("package_width")]
    public int PackageWidth { get; init; }

    /// <summary>
    /// Gets the package height in cm.
    /// </summary>
    [JsonPropertyName("package_height")]
    public int PackageHeight { get; init; }
}

/// <summary>
/// Result of getting categories.
/// </summary>
public sealed record CategoryResult
{
    /// <summary>
    /// Gets the list of categories.
    /// </summary>
    [JsonPropertyName("category_list")]
    public IReadOnlyList<ProductCategory> Categories { get; init; } = [];
}

/// <summary>
/// Product category information.
/// </summary>
public sealed record ProductCategory
{
    /// <summary>
    /// Gets the category ID.
    /// </summary>
    [JsonPropertyName("category_id")]
    public long CategoryId { get; init; }

    /// <summary>
    /// Gets the parent category ID.
    /// </summary>
    [JsonPropertyName("parent_category_id")]
    public long ParentCategoryId { get; init; }

    /// <summary>
    /// Gets the original category name.
    /// </summary>
    [JsonPropertyName("original_category_name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the display category name.
    /// </summary>
    [JsonPropertyName("display_category_name")]
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>
    /// Gets whether this category has children.
    /// </summary>
    [JsonPropertyName("has_children")]
    public bool HasChildren { get; init; }
}

/// <summary>
/// Result of getting attributes.
/// </summary>
public sealed record AttributeResult
{
    /// <summary>
    /// Gets the list of attributes.
    /// </summary>
    [JsonPropertyName("attribute_list")]
    public IReadOnlyList<ProductAttribute> Attributes { get; init; } = [];
}

/// <summary>
/// Product attribute information.
/// </summary>
public sealed record ProductAttribute
{
    /// <summary>
    /// Gets the attribute ID.
    /// </summary>
    [JsonPropertyName("attribute_id")]
    public long AttributeId { get; init; }

    /// <summary>
    /// Gets the original attribute name.
    /// </summary>
    [JsonPropertyName("original_attribute_name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets whether this attribute is mandatory.
    /// </summary>
    [JsonPropertyName("is_mandatory")]
    public bool IsMandatory { get; init; }

    /// <summary>
    /// Gets the input validation type.
    /// </summary>
    [JsonPropertyName("input_validation_type")]
    public string? InputValidationType { get; init; }

    /// <summary>
    /// Gets the format type.
    /// </summary>
    [JsonPropertyName("format_type")]
    public string? FormatType { get; init; }

    /// <summary>
    /// Gets the attribute value list.
    /// </summary>
    [JsonPropertyName("attribute_value_list")]
    public IReadOnlyList<AttributeValue>? Values { get; init; }
}

/// <summary>
/// Attribute value information.
/// </summary>
public sealed record AttributeValue
{
    /// <summary>
    /// Gets the value ID.
    /// </summary>
    [JsonPropertyName("value_id")]
    public long ValueId { get; init; }

    /// <summary>
    /// Gets the original value name.
    /// </summary>
    [JsonPropertyName("original_value_name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the display value name.
    /// </summary>
    [JsonPropertyName("display_value_name")]
    public string? DisplayName { get; init; }
}

/// <summary>
/// Result of getting brand list.
/// </summary>
public sealed record BrandListResult
{
    /// <summary>
    /// Gets the list of brands.
    /// </summary>
    [JsonPropertyName("brand_list")]
    public IReadOnlyList<Brand> Brands { get; init; } = [];

    /// <summary>
    /// Gets whether there are more brands.
    /// </summary>
    [JsonPropertyName("has_next_page")]
    public bool HasNextPage { get; init; }

    /// <summary>
    /// Gets the offset for the next page.
    /// </summary>
    [JsonPropertyName("next_offset")]
    public int? NextOffset { get; init; }

    /// <summary>
    /// Gets whether the category is brand mandatory.
    /// </summary>
    [JsonPropertyName("is_mandatory")]
    public bool IsMandatory { get; init; }
}

/// <summary>
/// Brand information.
/// </summary>
public sealed record Brand
{
    /// <summary>
    /// Gets the brand ID.
    /// </summary>
    [JsonPropertyName("brand_id")]
    public long BrandId { get; init; }

    /// <summary>
    /// Gets the original brand name.
    /// </summary>
    [JsonPropertyName("original_brand_name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the display brand name.
    /// </summary>
    [JsonPropertyName("display_brand_name")]
    public string? DisplayName { get; init; }
}

/// <summary>
/// Result of getting model list.
/// </summary>
public sealed record ModelListResult
{
    /// <summary>
    /// Gets the tier variation.
    /// </summary>
    [JsonPropertyName("tier_variation")]
    public IReadOnlyList<TierVariation>? TierVariation { get; init; }

    /// <summary>
    /// Gets the model list.
    /// </summary>
    [JsonPropertyName("model")]
    public IReadOnlyList<ProductModel>? Models { get; init; }
}

/// <summary>
/// Tier variation information.
/// </summary>
public sealed record TierVariation
{
    /// <summary>
    /// Gets the variation name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the option list.
    /// </summary>
    [JsonPropertyName("option_list")]
    public IReadOnlyList<TierOption>? Options { get; init; }
}

/// <summary>
/// Tier option information.
/// </summary>
public sealed record TierOption
{
    /// <summary>
    /// Gets the option name.
    /// </summary>
    [JsonPropertyName("option")]
    public string Option { get; init; } = string.Empty;

    /// <summary>
    /// Gets the option image.
    /// </summary>
    [JsonPropertyName("image")]
    public TierOptionImage? Image { get; init; }
}

/// <summary>
/// Tier option image.
/// </summary>
public sealed record TierOptionImage
{
    /// <summary>
    /// Gets the image ID.
    /// </summary>
    [JsonPropertyName("image_id")]
    public string? ImageId { get; init; }

    /// <summary>
    /// Gets the image URL.
    /// </summary>
    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; init; }
}

/// <summary>
/// Product model information.
/// </summary>
public sealed record ProductModel
{
    /// <summary>
    /// Gets the model ID.
    /// </summary>
    [JsonPropertyName("model_id")]
    public long ModelId { get; init; }

    /// <summary>
    /// Gets the tier index.
    /// </summary>
    [JsonPropertyName("tier_index")]
    public IReadOnlyList<int>? TierIndex { get; init; }

    /// <summary>
    /// Gets the model SKU.
    /// </summary>
    [JsonPropertyName("model_sku")]
    public string? ModelSku { get; init; }

    /// <summary>
    /// Gets the price info.
    /// </summary>
    [JsonPropertyName("price_info")]
    public IReadOnlyList<PriceInfo>? PriceInfo { get; init; }

    /// <summary>
    /// Gets the stock info.
    /// </summary>
    [JsonPropertyName("stock_info_v2")]
    public StockInfo? StockInfo { get; init; }
}

/// <summary>
/// Result of getting comments.
/// </summary>
public sealed record CommentResult
{
    /// <summary>
    /// Gets the comment list.
    /// </summary>
    [JsonPropertyName("item_comment_list")]
    public IReadOnlyList<ProductComment>? Comments { get; init; }

    /// <summary>
    /// Gets whether there are more comments.
    /// </summary>
    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    /// <summary>
    /// Gets the next cursor.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }
}

/// <summary>
/// Product comment information.
/// </summary>
public sealed record ProductComment
{
    /// <summary>
    /// Gets the comment ID.
    /// </summary>
    [JsonPropertyName("comment_id")]
    public long CommentId { get; init; }

    /// <summary>
    /// Gets the order serial number.
    /// </summary>
    [JsonPropertyName("order_sn")]
    public string? OrderSn { get; init; }

    /// <summary>
    /// Gets the comment content.
    /// </summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    /// <summary>
    /// Gets the rating star (1-5).
    /// </summary>
    [JsonPropertyName("rating_star")]
    public int RatingStar { get; init; }

    /// <summary>
    /// Gets the item ID.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }

    /// <summary>
    /// Gets the buyer username.
    /// </summary>
    [JsonPropertyName("buyer_username")]
    public string? BuyerUsername { get; init; }

    /// <summary>
    /// Gets the create time.
    /// </summary>
    [JsonPropertyName("create_time")]
    public long CreateTimeUnix { get; init; }

    /// <summary>
    /// Gets the reply.
    /// </summary>
    [JsonPropertyName("reply")]
    public string? Reply { get; init; }
}

/// <summary>
/// Result of boosting items.
/// </summary>
public sealed record BoostItemResult
{
    /// <summary>
    /// Gets the failure list.
    /// </summary>
    [JsonPropertyName("failure_list")]
    public IReadOnlyList<BoostFailure>? Failures { get; init; }
}

/// <summary>
/// Boost failure information.
/// </summary>
public sealed record BoostFailure
{
    /// <summary>
    /// Gets the item ID that failed.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }

    /// <summary>
    /// Gets the failed reason.
    /// </summary>
    [JsonPropertyName("failed_reason")]
    public string? FailedReason { get; init; }
}

/// <summary>
/// Result of getting boosted list.
/// </summary>
public sealed record BoostedListResult
{
    /// <summary>
    /// Gets the list of boosted item IDs.
    /// </summary>
    [JsonPropertyName("item_id_list")]
    public IReadOnlyList<long>? ItemIds { get; init; }
}

/// <summary>
/// Result of adding/updating/deleting an item.
/// </summary>
public sealed record ItemResult
{
    /// <summary>
    /// Gets the item ID.
    /// </summary>
    [JsonPropertyName("item_id")]
    public long ItemId { get; init; }
}

/// <summary>
/// Result of replying to comments.
/// </summary>
public sealed record ReplyCommentResult
{
    /// <summary>
    /// Gets the result list.
    /// </summary>
    [JsonPropertyName("result_list")]
    public IReadOnlyList<ReplyResult>? Results { get; init; }
}

/// <summary>
/// Reply result for a single comment.
/// </summary>
public sealed record ReplyResult
{
    /// <summary>
    /// Gets the comment ID.
    /// </summary>
    [JsonPropertyName("comment_id")]
    public long CommentId { get; init; }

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
