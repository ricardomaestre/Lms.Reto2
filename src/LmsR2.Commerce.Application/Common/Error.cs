namespace LmsR2.Commerce.Application.Common;

/// <summary>
/// Representa un error de aplicación.
/// Permite encapsular información de errores sin usar excepciones.
/// </summary>
public sealed class Error
{
    public string Code { get; }
    public string Message { get; }

    public Error(string code, string message)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>
    /// Crea un nuevo error.
    /// </summary>
    public static Error Create(string code, string message) => new(code, message);

    /// <summary>
    /// Errores comunes de validación.
    /// </summary>
    public static class Validation
    {
        public static Error Required(string fieldName) => 
            Create("VALIDATION.REQUIRED", $"El campo {fieldName} es requerido.");
        
        public static Error InvalidFormat(string fieldName) => 
            Create("VALIDATION.INVALID_FORMAT", $"El campo {fieldName} tiene un formato inválido.");
    }

    /// <summary>
    /// Errores de negocio.
    /// </summary>
    public static class Domain
    {
        public static Error NotFound(string entityName, object id) => 
            Create("DOMAIN.NOT_FOUND", $"{entityName} con ID {id} no fue encontrado.");
        
        public static Error InvalidOperation(string operation) => 
            Create("DOMAIN.INVALID_OPERATION", $"Operación inválida: {operation}");
    }
}