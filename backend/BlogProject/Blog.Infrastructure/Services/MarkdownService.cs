using Ganss.Xss;
using Markdig;
using Blog.Infrastructure.Services.Interfaces;

namespace Blog.Infrastructure.Services;

/// <summary>
/// Markdown 处理服务 - 基于 Markdig 解析 + HtmlSanitizer 安全清洗
/// </summary>
public class MarkdownService : IMarkdownService
{
    private readonly MarkdownPipeline _pipeline;
    private readonly HtmlSanitizer _sanitizer;

    public MarkdownService()
    {
        // 配置 Markdig 管道：启用高级扩展、Emoji、软换行转硬换行
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseEmojiAndSmiley()
            .UseSoftlineBreakAsHardlineBreak()
            .Build();

        // 配置 HTML 清洗器：白名单机制，防止 XSS 攻击
        _sanitizer = new HtmlSanitizer();
        _sanitizer.AllowedTags.Clear();
        _sanitizer.AllowedTags.UnionWith(new[]
        {
            "h1", "h2", "h3", "h4", "h5", "h6",
            "p", "br", "hr",
            "strong", "em", "b", "i", "u", "s", "del", "ins", "sub", "sup",
            "a", "img",
            "ul", "ol", "li",
            "blockquote", "pre", "code",
            "table", "thead", "tbody", "tr", "th", "td",
            "div", "span",
            "details", "summary",
            "input", "label"
        });
        _sanitizer.AllowedAttributes.UnionWith(new[]
        {
            "href", "src", "alt", "title", "class", "id", "target", "rel",
            "width", "height", "type", "checked", "disabled"
        });
        _sanitizer.AllowedCssProperties.UnionWith(new[]
        {
            "color", "background-color", "font-weight", "font-style",
            "text-decoration", "text-align", "width", "height"
        });
    }

    /// <summary>
    /// 将 Markdown 文本转换为安全、干净的 HTML
    /// </summary>
    public string ToHtml(string markdown)
    {
        if (string.IsNullOrEmpty(markdown))
            return string.Empty;

        var html = Markdown.ToHtml(markdown, _pipeline);
        return Sanitize(html);
    }

    /// <summary>
    /// 对 HTML 进行 XSS 安全清洗
    /// </summary>
    public string Sanitize(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        return _sanitizer.Sanitize(html);
    }

    /// <summary>
    /// 从 Markdown 提取纯文本摘要，去除所有标记语法
    /// </summary>
    public string ExtractExcerpt(string markdown, int maxLength = 200)
    {
        if (string.IsNullOrEmpty(markdown))
            return string.Empty;

        var plainText = markdown
            .Replace("#", "")
            .Replace("*", "")
            .Replace("`", "")
            .Replace(">", "")
            .Replace("![", "")
            .Replace("[", "")
            .Replace("]", "")
            .Replace("(", "")
            .Replace(")", "")
            .Replace("~", "")
            .Replace("|", "")
            .Replace("\\", "")
            .Trim();

        if (plainText.Length <= maxLength)
            return plainText;

        return plainText[..maxLength] + "...";
    }
}
