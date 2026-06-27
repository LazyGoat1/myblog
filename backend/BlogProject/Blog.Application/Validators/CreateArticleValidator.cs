using FluentValidation;
using Blog.Shared.Requests;

namespace Blog.Application.Validators;

/// <summary>
/// 创建文章请求验证器
/// 规则：标题必填且≤200字符、内容必填、摘要≤500字符、分类必选
/// </summary>
public class CreateArticleValidator : AbstractValidator<CreateArticleRequest>
{
    public CreateArticleValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("文章标题不能为空")
            .MaximumLength(200).WithMessage("文章标题不能超过200个字符");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("文章内容不能为空");

        RuleFor(x => x.Excerpt)
            .MaximumLength(500).WithMessage("文章摘要不能超过500个字符");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("请选择文章分类");
    }
}

/// <summary>
/// 更新文章请求验证器
/// 与创建规则相同，确保更新时数据完整性
/// </summary>
public class UpdateArticleValidator : AbstractValidator<UpdateArticleRequest>
{
    public UpdateArticleValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("文章标题不能为空")
            .MaximumLength(200).WithMessage("文章标题不能超过200个字符");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("文章内容不能为空");

        RuleFor(x => x.Excerpt)
            .MaximumLength(500).WithMessage("文章摘要不能超过500个字符");
    }
}
