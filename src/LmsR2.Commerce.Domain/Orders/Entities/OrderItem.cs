namespace LmsR2.Commerce.Domain.Orders.Entities;

/// <summary>
/// Un producto dentro de una orden.
/// </summary>
public sealed class OrderItem
{
    /// <summary>
    /// ID del producto.
    /// </summary>
    public Guid ProductId { get; }

    /// <summary>
    /// Cantidad pedida.
    /// </summary>
    public int Quantity { get; }

    /// <summary>
    /// Precio unitario.
    /// </summary>
    public decimal UnitPrice { get; }

    /// <summary>
    /// Solo Order puede crear items.
    /// </summary>
    internal OrderItem(Guid productId, int quantity, decimal unitPrice)
    {
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    /// <summary>
    /// Total de la línea (Cantidad × Precio).
    /// </summary>
    public decimal LineTotal => Quantity * UnitPrice;
}

