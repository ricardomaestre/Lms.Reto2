using LmsR2.Commerce.Domain.Common;

namespace LmsR2.Commerce.Domain.Products.Entities;

/// <summary>
/// Un producto del catálogo.
/// </summary>
public sealed class Product
{
    public Guid Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public bool IsActive { get; }

    public Product(Guid id, string name, decimal price, bool isActive = true)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El ID no puede estar vacío.", nameof(id));

        Guard.NotEmpty(name, nameof(name));
        Guard.GreaterThan(price, 0, nameof(price));

        Id = id;
        Name = name;
        Price = price;
        IsActive = isActive;
    }
}