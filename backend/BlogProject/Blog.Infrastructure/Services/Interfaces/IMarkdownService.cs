namespace Blog.Infrastructure.Services.Interfaces;

/// <summary>
/// Markdown 处理服务接口
/// 基于 Markdig 解析 + HtmlSanitizer XSS防护
/// </summary>
public interface IMarkdownService
{
    /// <summary>将 Markdown 文本转换为安全的 HTML（自动过滤 XSS 攻击代码）</summary>
    string ToHtml(string markdown);

    /// <summary>对 HTML 字符串进行 XSS 安全清洗</summary>
    string Sanitize(string html);

    /// <summary>从 Markdown 文本中提取纯文本摘要（去除所有标记语法）</summary>
    /// <param name="markdown">Markdown 原始文本</param>
    /// <param name="maxLength">最大字符数，默认200</param>
    string ExtractExcerpt(string markdown, int maxLength = 200);
}
