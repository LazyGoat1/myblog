using Microsoft.AspNetCore.Mvc;
using Blog.Infrastructure.Services.Interfaces;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/files")]
public class FileController : ControllerBase
{
    private readonly IMinioStorageService _minio;

    public FileController(IMinioStorageService minio) => _minio = minio;

    /// <summary>
    /// 代理访问 Minio 文件（浏览器无法直连 Minio 服务器时使用）
    /// GET /api/files/{bucket}/{key}
    /// </summary>
    [HttpGet("{bucket}/{key}")]
    public async Task<IActionResult> Get(string bucket, string key)
    {
        try
        {
            var stream = await _minio.DownloadAsync(bucket, key);
            var contentType = GetContentType(key);
            return File(stream, contentType);
        }
        catch
        {
            return NotFound();
        }
    }

    /// <summary>
    /// 代理访问 Minio 文件（支持子路径）
    /// GET /api/files/{bucket}/{*path}
    /// </summary>
    [HttpGet("{bucket}/{**path}")]
    public async Task<IActionResult> GetWithPath(string bucket, string path)
    {
        try
        {
            var stream = await _minio.DownloadAsync(bucket, path);
            var contentType = GetContentType(path);
            return File(stream, contentType);
        }
        catch
        {
            return NotFound();
        }
    }

    private static string GetContentType(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return ext switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".svg" => "image/svg+xml",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream"
        };
    }
}
