namespace Blog.Shared.Responses;

/// <summary>
/// 统一 API 响应包装类（泛型版本）
/// </summary>
/// <typeparam name="T">响应数据的类型</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// 请求是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 响应消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 响应数据
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// 创建成功响应
    /// </summary>
    public static ApiResponse<T> Ok(T data, string message = "操作成功")
        => new() { Success = true, Message = message, Data = data };

    /// <summary>
    /// 创建失败响应
    /// </summary>
    public static ApiResponse<T> Fail(string message)
        => new() { Success = false, Message = message };
}

/// <summary>
/// 统一 API 响应包装类（非泛型版本，用于无返回数据的场景）
/// </summary>
public class ApiResponse
{
    /// <summary>
    /// 请求是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 响应消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 创建成功响应
    /// </summary>
    public static ApiResponse Ok(string message = "操作成功")
        => new() { Success = true, Message = message };

    /// <summary>
    /// 创建失败响应
    /// </summary>
    public static ApiResponse Fail(string message)
        => new() { Success = false, Message = message };
}

/// <summary>
/// 分页结果封装
/// </summary>
/// <typeparam name="T">列表项类型</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// 当前页数据列表
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// 总记录数
    /// </summary>
    public long Total { get; set; }

    /// <summary>
    /// 当前页码
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// 每页记录数
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总页数（计算属性）
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);

    /// <summary>
    /// 根据数据创建分页结果
    /// </summary>
    public static PagedResult<T> From(List<T> items, long total, int page, int pageSize)
        => new() { Items = items, Total = total, Page = page, PageSize = pageSize };
}
