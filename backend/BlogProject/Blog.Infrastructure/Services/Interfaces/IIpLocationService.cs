namespace Blog.Infrastructure.Services.Interfaces;

/// <summary>
/// IP 地理位置解析服务接口
/// 通过免费 API 将 IP 地址解析为省/市/国家
/// </summary>
public interface IIpLocationService
{
    /// <summary>解析 IP 地址，返回省/市/国家</summary>
    /// <param name="ip">IP 地址（IPv4 或 IPv6）</param>
    /// <returns>省份名称，解析失败返回 null</returns>
    Task<string?> ResolveIpAsync(string ip);
}
