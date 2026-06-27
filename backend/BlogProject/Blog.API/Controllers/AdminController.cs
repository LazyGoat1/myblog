using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/admin")]
[Authorize(Policy = AppConstants.Policies.RequireAdmin)]
public class AdminController : ControllerBase
{
    private readonly IArticleService _articleService;
    private readonly ICategoryService _categoryService;
    private readonly ITagService _tagService;
    private readonly IFriendLinkService _linkService;
    private readonly IAboutService _aboutService;
    private readonly IMessageService _messageService;

    public AdminController(
        IArticleService articleService,
        ICategoryService categoryService,
        ITagService tagService,
        IFriendLinkService linkService,
        IAboutService aboutService,
        IMessageService messageService)
    {
        _articleService = articleService;
        _categoryService = categoryService;
        _tagService = tagService;
        _linkService = linkService;
        _aboutService = aboutService;
        _messageService = messageService;
    }

    // ==================== 文章管理 ====================

    /// <summary>管理员获取文章（不增加浏览量）</summary>
    [HttpGet("articles/{id}")]
    public async Task<ActionResult<ApiResponse<ArticleDto>>> GetArticle(string id)
    {
        var article = await _articleService.GetByIdAdminAsync(id);
        return article == null ? NotFound(ApiResponse<ArticleDto>.Fail("文章不存在")) : Ok(ApiResponse<ArticleDto>.Ok(article));
    }

    /// <summary>
    /// 创建文章
    /// </summary>
    [HttpPost("articles")]
    public async Task<ActionResult<ApiResponse<ArticleDto>>> CreateArticle([FromBody] CreateArticleRequest request)
    {
        var authorName = User.Identity?.Name ?? "管理员";
        var article = await _articleService.CreateAsync(request, authorName);
        return CreatedAtAction(nameof(CreateArticle), ApiResponse<ArticleDto>.Ok(article, "文章创建成功"));
    }

    /// <summary>
    /// 更新文章
    /// </summary>
    [HttpPut("articles/{id}")]
    public async Task<ActionResult<ApiResponse<ArticleDto>>> UpdateArticle(string id, [FromBody] UpdateArticleRequest request)
    {
        var article = await _articleService.UpdateAsync(id, request);
        return Ok(ApiResponse<ArticleDto>.Ok(article, "文章更新成功"));
    }

    /// <summary>
    /// 软删除文章（移入回收站，可恢复）
    /// </summary>
    [HttpDelete("articles/{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteArticle(string id)
    {
        await _articleService.SoftDeleteAsync(id);
        return Ok(ApiResponse.Ok("文章已移入回收站"));
    }

    /// <summary>
    /// 从回收站恢复文章
    /// </summary>
    [HttpPost("articles/{id}/restore")]
    public async Task<ActionResult<ApiResponse>> RestoreArticle(string id)
    {
        await _articleService.RestoreAsync(id);
        return Ok(ApiResponse.Ok("文章已恢复"));
    }

    /// <summary>
    /// 永久删除文章（从数据库彻底删除，不可恢复）
    /// </summary>
    [HttpDelete("articles/{id}/permanent")]
    public async Task<ActionResult<ApiResponse>> PermanentDeleteArticle(string id)
    {
        await _articleService.PermanentDeleteAsync(id);
        return Ok(ApiResponse.Ok("文章已永久删除"));
    }

    /// <summary>
    /// 获取回收站文章列表（仅已删除文章）
    /// </summary>
    [HttpGet("articles/trash")]
    public async Task<ActionResult<ApiResponse<PagedResult<ArticleListDto>>>> GetTrash([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _articleService.GetTrashAsync(page, pageSize);
        return Ok(ApiResponse<PagedResult<ArticleListDto>>.Ok(result));
    }

    // ==================== 分类管理 ====================

    /// <summary>
    /// 创建分类
    /// </summary>
    [HttpPost("categories")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var category = await _categoryService.CreateAsync(request);
        return CreatedAtAction(nameof(CreateCategory), ApiResponse<CategoryDto>.Ok(category, "分类创建成功"));
    }

    /// <summary>
    /// 更新分类
    /// </summary>
    [HttpPut("categories/{id}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(string id, [FromBody] CreateCategoryRequest request)
    {
        var category = await _categoryService.UpdateAsync(id, request);
        return Ok(ApiResponse<CategoryDto>.Ok(category, "分类更新成功"));
    }

    /// <summary>
    /// 删除分类
    /// </summary>
    [HttpDelete("categories/{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteCategory(string id)
    {
        await _categoryService.DeleteAsync(id);
        return Ok(ApiResponse.Ok("分类已删除"));
    }

    // ==================== 标签管理 ====================

    /// <summary>
    /// 创建标签
    /// </summary>
    [HttpPost("tags")]
    public async Task<ActionResult<ApiResponse<TagDto>>> CreateTag([FromBody] CreateTagRequest request)
    {
        var tag = await _tagService.CreateAsync(request);
        return CreatedAtAction(nameof(CreateTag), ApiResponse<TagDto>.Ok(tag, "标签创建成功"));
    }

    /// <summary>
    /// 更新标签
    /// </summary>
    [HttpPut("tags/{id}")]
    public async Task<ActionResult<ApiResponse<TagDto>>> UpdateTag(string id, [FromBody] CreateTagRequest request)
    {
        var tag = await _tagService.UpdateAsync(id, request);
        return Ok(ApiResponse<TagDto>.Ok(tag, "标签更新成功"));
    }

    /// <summary>
    /// 删除标签
    /// </summary>
    [HttpDelete("tags/{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteTag(string id)
    {
        await _tagService.DeleteAsync(id);
        return Ok(ApiResponse.Ok("标签已删除"));
    }

    // ==================== 友情链接管理 ====================

    /// <summary>
    /// 添加友链
    /// </summary>
    [HttpPost("links")]
    public async Task<ActionResult<ApiResponse<FriendLinkDto>>> CreateLink([FromBody] CreateFriendLinkRequest request)
    {
        var link = await _linkService.CreateAsync(request);
        return CreatedAtAction(nameof(CreateLink), ApiResponse<FriendLinkDto>.Ok(link, "友链添加成功"));
    }

    /// <summary>
    /// 更新友链
    /// </summary>
    [HttpPut("links/{id}")]
    public async Task<ActionResult<ApiResponse<FriendLinkDto>>> UpdateLink(string id, [FromBody] CreateFriendLinkRequest request)
    {
        var link = await _linkService.UpdateAsync(id, request);
        return Ok(ApiResponse<FriendLinkDto>.Ok(link, "友链更新成功"));
    }

    /// <summary>
    /// 删除友链
    /// </summary>
    [HttpDelete("links/{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteLink(string id)
    {
        await _linkService.DeleteAsync(id);
        return Ok(ApiResponse.Ok("友链已删除"));
    }

    // ==================== 关于页管理 ====================

    /// <summary>
    /// 保存"关于我"信息
    /// </summary>
    [HttpPost("about")]
    public async Task<ActionResult<ApiResponse<AboutDto>>> SaveAbout([FromBody] SaveAboutRequest request)
    {
        var about = await _aboutService.SaveAsync(request);
        return Ok(ApiResponse<AboutDto>.Ok(about, "关于信息保存成功"));
    }

    // ==================== 碎碎念管理 ====================

    /// <summary>
    /// 发布新说说
    /// </summary>
    [HttpPost("messages")]
    public async Task<ActionResult<ApiResponse<MessageDto>>> CreateMessage([FromBody] CreateMessageRequest request)
    {
        var message = await _messageService.CreateAsync(request.Content, request.Mood, request.Images);
        return CreatedAtAction(nameof(CreateMessage), ApiResponse<MessageDto>.Ok(message, "说说发布成功"));
    }

    /// <summary>
    /// 删除说说
    /// </summary>
    [HttpDelete("messages/{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteMessage(string id)
    {
        await _messageService.DeleteAsync(id);
        return Ok(ApiResponse.Ok("说说已删除"));
    }
}
