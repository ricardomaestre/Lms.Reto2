namespace LmsR2.Commerce.Api.Contracts;

/// <summary>
/// Representa un error en la respuesta de la API.
/// </summary>
public sealed class ApiError
{
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;

    public ApiError() { }

    public ApiError(string code, string message)
    {
        Code = code;
        Message = message;
    }

    /// <summary>
    /// Convierte errores internos a formato de respuesta HTTP.
    /// </summary>
    public static ApiError FromApplicationError(LmsR2.Commerce.Application.Common.Error error) 
        => new(error.Code, error.Message);
}