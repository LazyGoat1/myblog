using Blog.Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly IMinioStorageService _minioService;
    private readonly IImageService _imageService;

    public UploadController(IMinioStorageService minioService, IImageService imageService)
    {
        _minioService = minioService;
        _imageService = imageService;
    }

    /// <summary>
    /// 上传图片（需要认证）
    /// 自动压缩大于 500KB 的图片，限制最大 10MB
    /// </summary>
    [Authorize]
    [HttpPost("image")]
    [RequestSizeLimit(10_000_000)] // 10MB 限制
    public async Task<ActionResult<ApiResponse<object>>> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse.Fail("未上传任何文件"));

        using var stream = file.OpenReadStream();
        var isValid = _imageService.IsValidImage(stream, out var format);
        if (!isValid)
            return BadRequest(ApiResponse.Fail("无效的图片格式"));

        stream.Position = 0;

        // 大于 500KB 的图片自动压缩
        Stream uploadStream;
        if (file.Length > 500_000)
        {
            uploadStream = await _imageService.CompressAsync(stream, 80);
        }
        else
        {
            uploadStream = stream;
        }

        var minioUrl = await _minioService.UploadImageAsync(uploadStream, file.FileName, file.ContentType);
        // 转为后端代理 URL，前端通过 API 代理访问 Minio
        var proxyUrl = ConvertToProxyUrl(minioUrl);

        return Ok(ApiResponse<object>.Ok(new { Url = proxyUrl, FileName = file.FileName, Size = file.Length }));
    }

    /// <summary>
    /// 上传通用文件（需要认证），限制最大 50MB
    /// </summary>
    [Authorize]
    [HttpPost("file")]
    [RequestSizeLimit(50_000_000)] // 50MB 限制
    public async Task<ActionResult<ApiResponse<object>>> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse.Fail("未上传任何文件"));

        using var stream = file.OpenReadStream();
        var minioUrl = await _minioService.UploadFileAsync(stream, file.FileName, file.ContentType);
        var proxyUrl = ConvertToProxyUrl(minioUrl);

        return Ok(ApiResponse<object>.Ok(new { Url = proxyUrl, FileName = file.FileName, Size = file.Length }));
    }

    /// <summary>
    /// 将 Minio 直连 URL 转为后端代理 URL
    /// </summary>
    private static string ConvertToProxyUrl(string minioUrl)
    {
        // 提取 bucket/objectKey 部分
        var uri = new Uri(minioUrl);
        var path = uri.AbsolutePath.TrimStart('/'); // blog-images/xxx.jpg
        return $"/api/files/{path}";
    }
}
