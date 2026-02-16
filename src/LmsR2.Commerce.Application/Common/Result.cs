namespace LmsR2.Commerce.Application.Common;

/// <summary>
/// Representa el resultado de una operación de aplicación.
/// Permite manejar éxito o errores sin lanzar excepciones.
/// </summary>
public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public IReadOnlyList<Error> Errors { get; }

    private Result(bool isSuccess, T? value, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        Errors = errors;
    }

    /// <summary>
    /// Crea un resultado exitoso.
    /// </summary>
    public static Result<T> Ok(T value) =>
        new(true, value, Array.Empty<Error>());

    /// <summary>
    /// Crea un resultado fallido.
    /// </summary>
    public static Result<T> Fail(params Error[] errors) =>
        new(false, default, errors);
}
