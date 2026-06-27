using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using Blog.Infrastructure.Services.Interfaces;

namespace Blog.Infrastructure.Services;

/// <summary>
/// 图片处理服务 - 基于 SixLabors.ImageSharp
/// 提供图片压缩、尺寸调整、格式验证等功能
/// 上传时自动压缩大于 500KB 的图片，减小存储和带宽成本
/// </summary>
public class ImageService : IImageService
{
    /// <summary>
    /// 调整图片尺寸到指定宽高
    /// 保持原始格式输出（PNG→PNG, JPEG→JPEG 等）
    /// </summary>
    /// <param name="imageStream">原始图片流</param>
    /// <param name="width">目标宽度（像素）</param>
    /// <param name="height">目标高度（像素）</param>
    /// <returns>调整后的图片流</returns>
    public async Task<Stream> ResizeAsync(Stream imageStream, int width, int height)
    {
        imageStream.Position = 0;
        using var image = await Image.LoadAsync(imageStream);
        image.Mutate(x => x.Resize(width, height));
        var ms = new MemoryStream();
        await image.SaveAsync(ms, image.Metadata.DecodedImageFormat!);
        ms.Position = 0;
        return ms;
    }

    /// <summary>
    /// 压缩图片（转换为 JPEG 格式）
    /// 上传时自动调用：图片超过 500KB 压缩至 80% 质量
    /// </summary>
    /// <param name="imageStream">原始图片流</param>
    /// <param name="quality">压缩质量 1-100，默认 80</param>
    /// <returns>压缩后的 JPEG 图片流</returns>
    public async Task<Stream> CompressAsync(Stream imageStream, int quality = 80)
    {
        imageStream.Position = 0;
        using var image = await Image.LoadAsync(imageStream);
        var ms = new MemoryStream();
        var encoder = new JpegEncoder { Quality = quality };
        await image.SaveAsync(ms, encoder);
        ms.Position = 0;
        return ms;
    }

    /// <summary>
    /// 获取图片的实际宽高尺寸
    /// </summary>
    /// <param name="imageStream">图片流</param>
    /// <returns>(宽, 高) 元组</returns>
    public (int width, int height) GetImageDimensions(Stream imageStream)
    {
        imageStream.Position = 0;
        using var image = Image.Load(imageStream);
        return (image.Width, image.Height);
    }

    /// <summary>
    /// 验证上传文件是否为有效图片格式
    /// 通过 ImageSharp 的 Identify 方法检测真实格式，
    /// 防止伪造扩展名的文件上传
    /// </summary>
    /// <param name="stream">上传的文件流</param>
    /// <param name="format">输出：MIME 类型字符串（如 "image/png"）</param>
    /// <returns>true 表示是有效图片</returns>
    public bool IsValidImage(Stream stream, out string format)
    {
        format = string.Empty;
        try
        {
            stream.Position = 0;
            var info = Image.Identify(stream);
            format = info?.Metadata.DecodedImageFormat?.DefaultMimeType ?? string.Empty;
            return !string.IsNullOrEmpty(format);
        }
        catch { return false; }
    }
}
