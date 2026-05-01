namespace Jathagam.Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; private set; }
    public T? Data { get; private set; }
    public ApiError? Error { get; private set; }

    private ApiResponse() { }

    public static ApiResponse<T> Ok(T data) =>
        new() { Success = true, Data = data };

    public static ApiResponse<T> Fail(string code, string message, IList<string>? details = null) =>
        new() { Success = false, Error = new ApiError(code, message, details) };
}

public record ApiError(string Code, string Message, IList<string>? Details = null);
