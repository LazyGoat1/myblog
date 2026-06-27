namespace Blog.Infrastructure.Services.Interfaces;

/// <summary>
/// Minio 对象存储服务接口
/// 提供图片和文件的上传、下载、删除能力
/// 自动管理 blog-images 和 blog-files 两个存储桶
/// </summary>
public interface IMinioStorageService
{
    /// <summary>上传图片到 blog-images 存储桶，返回公开访问 URL</summary>
    Task<string> UploadImageAsync(Stream stream, string fileName, string contentType);

    /// <summary>上传文件到 blog-files 存储桶，返回公开访问 URL</summary>
    Task<string> UploadFileAsync(Stream stream, string fileName, string contentType);

    /// <summary>下载文件流</summary>
    Task<Stream> DownloadAsync(string bucketName, string objectName);

    /// <summary>删除文件</summary>
    Task DeleteAsync(string bucketName, string objectName);

    /// <summary>获取文件的预签名临时访问 URL</summary>
    /// <param name="bucketName">存储桶名称</param>
    /// <param name="objectName">对象名称</param>
    /// <param name="expirySeconds">有效期秒数，默认3600（1小时）</param>
    Task<string> GetPresignedUrlAsync(string bucketName, string objectName, int expirySeconds = 3600);
}
