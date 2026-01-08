using Shopee.NET.Http;
using Shopee.NET.Models.Media;

namespace Shopee.NET.Resources;

/// <summary>
/// MediaSpace API resource. Provides media (video) information.
/// </summary>
public sealed class MediaSpaceResource
{
    private const string BasePath = "/api/v2/media_space";
    private readonly ShopeeHttpClient _http;

    internal MediaSpaceResource(ShopeeHttpClient http) => _http = http;

    /// <summary>
    /// Gets video information.
    /// </summary>
    public Task<VideoInfoResult> GetVideoInfoAsync(
        string[] videoIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(videoIds);
        if (videoIds.Length == 0)
            throw new ArgumentException("Must provide at least one video ID", nameof(videoIds));

        return _http.GetAsync<VideoInfoResult>(
            $"{BasePath}/get_video_upload_result",
            new { VideoIdList = string.Join(",", videoIds) },
            requiresAuth: true,
            cancellationToken);
    }

    /// <summary>
    /// Gets video list.
    /// </summary>
    public Task<VideoListResult> GetVideoListAsync(
        int offset = 0,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<VideoListResult>(
            $"{BasePath}/get_video_list",
            new { Offset = offset, PageSize = pageSize },
            requiresAuth: true,
            cancellationToken);
    }
}
