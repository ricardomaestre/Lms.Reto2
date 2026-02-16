namespace LmsR2.Commerce.Api.Contracts;

/// <summary>
/// Respuesta estándar de la API que encapsula datos y metadatos.
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }
    public IReadOnlyList<ApiError> Errors { get; init; } = Array.Empty<ApiError>();

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static ApiResponse<T> Fail(IEnumerable<ApiError> errors, string? message = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors.ToArray()
    };
}
