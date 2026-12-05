using Application.Response;

namespace Application.PagedResult;

public class PagedResponse<T> : GenericResponse<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalRecords / (double)PageSize);

    public static PagedResponse<T> Ok(T data, int page, int pageSize, int totalRecords, string message = "Success", int statusCode = 200)
        => new()
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Data = data,
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords
        };
    
    public static new PagedResponse<T> Fail(string error, int statusCode = 400)
        => new()
        {
            Success = false,
            StatusCode = statusCode,
            Message = "Operation failed",
            Errors = [error]
        };
}
