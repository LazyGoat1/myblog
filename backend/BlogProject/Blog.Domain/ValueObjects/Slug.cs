using System.Text;
using System.Text.RegularExpressions;
using hyjiacan.py4n;

namespace Blog.Domain.ValueObjects;

/// <summary>
/// URL 友好标识符值对象
/// 中文自动转拼音，英文转小写，特殊字符替换为连字符
/// 使用 Pinyin4Net 实现完整拼音转换
/// 例如："后端开发" → "hou-duan-kai-fa"、"Hello World" → "hello-world"
/// </summary>
public sealed record Slug
{
    public string Value { get; }

    public Slug(string value) => Value = value;

    /// <summary>
    /// 根据标题创建 Slug
    /// </summary>
    public static Slug Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("标题不能为空", nameof(title));

        var value = title.Trim();

        // 中文转拼音（不带声调）
        value = ConvertChineseToPinyin(value);

        // 转小写，替换特殊字符
        value = value.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "").Replace("\"", "").Replace("?", "").Replace("!", "")
            .Replace(",", "").Replace(".", "").Replace(";", "").Replace(":", "")
            .Replace("(", "").Replace(")", "").Replace("[", "").Replace("]", "")
            .Replace("@", "").Replace("#", "").Replace("$", "").Replace("%", "")
            .Replace("^", "").Replace("&", "").Replace("*", "").Replace("+", "")
            .Replace("=", "").Replace("/", "-").Replace("\\", "-");

        // 去多余连字符
        value = Regex.Replace(value, @"-{2,}", "-").Trim('-');

        if (value.Length > 200) value = value[..200];
        if (string.IsNullOrEmpty(value)) value = Guid.NewGuid().ToString("N")[..8];

        return new Slug(value);
    }

    /// <summary>
    /// 中文转拼音（Pinyin4Net，取第一个读音，不带声调，字间加连字符）
    /// </summary>
    private static string ConvertChineseToPinyin(string text)
    {
        var sb = new StringBuilder();
        bool lastIsChinese = false;
        foreach (var ch in text)
        {
            if (IsChinese(ch))
            {
                if (lastIsChinese) sb.Append('-');
                var pys = Pinyin4Net.GetPinyin(ch, PinyinFormat.WITHOUT_TONE);
                sb.Append(pys.Length > 0 ? pys[0].ToLowerInvariant() : ch.ToString());
                lastIsChinese = true;
            }
            else
            {
                sb.Append(ch);
                lastIsChinese = false;
            }
        }
        return sb.ToString();
    }

    private static bool IsChinese(char ch) => ch >= 0x4e00 && ch <= 0x9fff;

    public override string ToString() => Value;
    public static implicit operator string(Slug slug) => slug.Value;
}
