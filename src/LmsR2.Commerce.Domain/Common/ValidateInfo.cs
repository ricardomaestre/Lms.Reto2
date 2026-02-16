namespace LmsR2.Commerce.Domain.Common;

public static class Guard
{
    public static void NotNull(object? value, string name)
    {
        if (value is null) throw new ArgumentNullException(name);
    }

    public static void NotEmpty(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException($"{name} no puede estar vacío.", name);
    }

    public static void GreaterThan(decimal value, decimal min, string name)
    {
        if (value <= min) throw new ArgumentOutOfRangeException(name, $"{name} debe ser mayor que {min}.");
    }

    public static void GreaterThan(int value, int min, string name)
    {
        if (value <= min) throw new ArgumentOutOfRangeException(name, $"{name} debe ser mayor que {min}.");
    }
}
