using Minio;
using Minio.DataModel.Args;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.Constants;

namespace Blog.Infrastructure.Services;

/// <summary>
/// Minio 对象存储服务实现 - 图片和文件的上传下载
/// 自动管理 blog-images / blog-files 两个桶
/// - 首次上传时自动创建桶
/// - 文件名用 GUID 防止冲突
/// - 公开访问需在 Minio Console (9001端口) 手动设置 Bucket Policy 为 Public
/// </summary>
public class MinioStorageService : IMinioStorageService
{
    private readonly IMinioClient _client;
    private readonly string _publicEndpoint;

    /// <summary>
    /// 构造函数 - 初始化 Minio 客户端
    /// </summary>
    /// <param name="endpoint">Minio 服务器地址（仅 host:port）</param>
    /// <param name="accessKey">访问密钥</param>
    /// <param name="secretKey">密钥</param>
    /// <param name="publicEndpoint">公开访问 URL 前缀</param>
    public MinioStorageService(string endpoint, string accessKey, string secretKey, string publicEndpoint)
    {
        // WithSSL(false) 强制走 HTTP，因为内网 Minio 不用 HTTPS
        _client = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(false)
            .Build();
        _publicEndpoint = publicEndpoint;
    }

    /// <summary>确保桶存在，不存在则创建</summary>
    private async Task EnsureBucketsAsync()
    {
        var buckets = new[] { AppConstants.MinioBuckets.Images, AppConstants.MinioBuckets.Files };
        foreach (var bucket in buckets)
        {
            var exists = await _client.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucket));
            if (!exists)
                await _client.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucket));
        }
    }

    /// <summary>上传图片到 blog-images，返回访问 URL</summary>
    public async Task<string> UploadImageAsync(Stream stream, string fileName, string contentType)
    {
        await EnsureBucketsAsync();

        // GUID 文件名，避免同名覆盖
        var objectName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";

        await _client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(AppConstants.MinioBuckets.Images)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(stream.Length)
            .WithContentType(contentType));

        return $"{_publicEndpoint}/{AppConstants.MinioBuckets.Images}/{objectName}";
    }

    /// <summary>上传通用文件到 blog-files，返回访问 URL</summary>
    public async Task<string> UploadFileAsync(Stream stream, string fileName, string contentType)
    {
        await EnsureBucketsAsync();
        var objectName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";

        await _client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(AppConstants.MinioBuckets.Files)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(stream.Length)
            .WithContentType(contentType));

        return $"{_publicEndpoint}/{AppConstants.MinioBuckets.Files}/{objectName}";
    }

    /// <summary>从 Minio 下载文件到内存流</summary>
    public async Task<Stream> DownloadAsync(string bucketName, string objectName)
    {
        var ms = new MemoryStream();
        await _client.GetObjectAsync(new GetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithCallbackStream(s => s.CopyTo(ms)));
        ms.Position = 0;
        return ms;
    }

    /// <summary>删除 Minio 上的文件</summary>
    public async Task DeleteAsync(string bucketName, string objectName)
    {
        await _client.RemoveObjectAsync(new RemoveObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName));
    }

    /// <summary>生成预签名临时访问链接（默认1小时有效）</summary>
    public async Task<string> GetPresignedUrlAsync(string bucketName, string objectName, int expirySeconds = 3600)
    {
        return await _client.PresignedGetObjectAsync(new PresignedGetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithExpiry(expirySeconds));
    }
}
