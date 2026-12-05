namespace Application.Response;

public class GenericResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public T? Data { get; set; }
    public string Message { get; set; } = null!;
    public List<string> Errors { get; set; } = [];

    public static GenericResponse<T> Ok(T data, string message = "Success", int statusCode = 200)
        => new() { Success = true, StatusCode = statusCode, Data = data, Message = message };

    public static GenericResponse<T> Fail(string error, int statusCode = 400)
        => new() { Success = false,StatusCode = statusCode, Message = "Operation failed", Errors = [error] };
}
