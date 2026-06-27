using System.Text.Json;
using Blog.Infrastructure.Services.Interfaces;

namespace Blog.Infrastructure.Services;

/// <summary>
/// IP 地理位置解析 — 使用 ip-api.com 免费 API
/// 限制：每分钟最多 45 次请求（免费版）
/// 返回：country, regionName（省份）, city
/// 对于内网 IP（127.x, 192.168.x, 10.x），直接返回 "本地" 省去 API 调用
/// </summary>
public class IpLocationService : IIpLocationService
{
    private readonly HttpClient _http;
    private readonly HashSet<string> _localIps = new(StringComparer.Ordinal);

    public IpLocationService(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("ipApi");
        _http.Timeout = TimeSpan.FromSeconds(3); // 超时 3 秒，不阻塞请求
    }

    /// <summary>
    /// 解析 IP → 省份
    /// 内网 IP 直接返回 "本地"
    /// </summary>
    public async Task<string?> ResolveIpAsync(string ip)
    {
        if (string.IsNullOrEmpty(ip) || ip == "unknown") return null;

        // 内网 IP 不调用外部 API
        if (IsPrivateIp(ip))
        {
            _localIps.Add(ip);
            return "本地";
        }

        try
        {
            // ip-api.com 免费 API（无需 API Key，非商业用途）
            var json = await _http.GetStringAsync($"http://ip-api.com/json/{ip}?fields=country,regionName,city,status&lang=zh-CN");
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.GetProperty("status").GetString() == "success")
            {
                var region = root.GetProperty("regionName").GetString() ?? "";
                var city = root.GetProperty("city").GetString() ?? "";
                // 优先省份，没有则用城市
                return !string.IsNullOrEmpty(region) ? region : (!string.IsNullOrEmpty(city) ? city : null);
            }
        }
        catch
        {
            // API 调用失败，记录 IP 但无法解析位置（返回 null）
        }

        return null;
    }

    /// <summary>判断是否为内网 IP</summary>
    private static bool IsPrivateIp(string ip)
    {
        if (ip.StartsWith("127.") || ip.StartsWith("10.") || ip.StartsWith("172.16.") || ip == "::1") return true;
        if (ip.StartsWith("192.168.")) return true;
        return false;
    }
}
