using System.Text.Json.Serialization;

namespace Shopee.NET.Models.Media;

/// <summary>
/// Result of getting video info.
/// </summary>
public sealed record VideoInfoResult
{
    [JsonPropertyName("video_info_list")]
    public IReadOnlyList<VideoInfo>? Videos { get; init; }
}

/// <summary>
/// Video information.
/// </summary>
public sealed record VideoInfo
{
    [JsonPropertyName("video_id")]
    public string? VideoId { get; init; }

    [JsonPropertyName("video_url_list")]
    public IReadOnlyList<VideoUrl>? VideoUrls { get; init; }

    [JsonPropertyName("thumbnail_url")]
    public string? ThumbnailUrl { get; init; }

    [JsonPropertyName("duration")]
    public int Duration { get; init; }
}

/// <summary>
/// Video URL.
/// </summary>
public sealed record VideoUrl
{
    [JsonPropertyName("video_url")]
    public string? Url { get; init; }

    [JsonPropertyName("format")]
    public string? Format { get; init; }
}

/// <summary>
/// Result of getting video list.
/// </summary>
public sealed record VideoListResult
{
    [JsonPropertyName("video_info_list")]
    public IReadOnlyList<VideoListItem>? Videos { get; init; }

    [JsonPropertyName("more")]
    public bool HasMore { get; init; }

    [JsonPropertyName("next_offset")]
    public int? NextOffset { get; init; }
}

/// <summary>
/// Video list item.
/// </summary>
public sealed record VideoListItem
{
    [JsonPropertyName("video_id")]
    public string? VideoId { get; init; }

    [JsonPropertyName("upload_time")]
    public long UploadTimeUnix { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }
}
