namespace Blog.Infrastructure.Services.Interfaces;

/// <summary>
/// 图片处理服务接口
/// 基于 SixLabors.ImageSharp，提供压缩、尺寸调整、格式验证
/// </summary>
public interface IImageService
{
    /// <summary>调整图片尺寸到指定宽高</summary>
    Task<Stream> ResizeAsync(Stream imageStream, int width, int height);

    /// <summary>压缩图片为 JPEG 格式（可调质量）</summary>
    /// <param name="imageStream">原始图片流</param>
    /// <param name="quality">压缩质量 1-100，默认80</param>
    Task<Stream> CompressAsync(Stream imageStream, int quality = 80);

    /// <summary>获取图片的实际宽高尺寸</summary>
    (int width, int height) GetImageDimensions(Stream imageStream);

    /// <summary>验证上传文件是否为有效图片格式</summary>
    /// <param name="stream">文件流</param>
    /// <param name="format">输出：MIME类型字符串</param>
    /// <returns>true=有效图片</returns>
    bool IsValidImage(Stream stream, out string format);
}
