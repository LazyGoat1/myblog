using FluentValidation;
using Blog.Shared.Requests;

namespace Blog.Application.Validators;

/// <summary>
/// 创建评论请求验证器
/// 规则：文章ID必填、作者≤50字符、内容1-2000字符
/// </summary>
public class CreateCommentValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentValidator()
    {
        RuleFor(x => x.ArticleId)
            .NotEmpty().WithMessage("文章ID不能为空");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("评论者昵称不能为空")
            .MaximumLength(50).WithMessage("昵称不能超过50个字符");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("评论内容不能为空")
            .MaximumLength(2000).WithMessage("评论内容不能超过2000个字符");
    }
}
