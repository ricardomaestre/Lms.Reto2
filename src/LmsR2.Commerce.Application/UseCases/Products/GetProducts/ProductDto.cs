namespace LmsR2.Commerce.Application.UseCases.Products.GetProducts;

/// <summary>
/// Info de un producto.
/// </summary>
public sealed class ProductDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsActive { get; init; }
}
