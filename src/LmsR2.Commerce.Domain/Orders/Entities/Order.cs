using LmsR2.Commerce.Domain.Common;

namespace LmsR2.Commerce.Domain.Orders.Entities;

/// <summary>
/// Una orden con sus productos.
/// </summary>
public sealed class Order
{
    private readonly List<OrderItem> _items = new();

    /// <summary>
    /// Identificador único de la orden.
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Identificador del cliente que hizo la orden.
    /// </summary>
    public Guid CustomerId { get; }

    /// <summary>
    /// Fecha en que se creó la orden.
    /// </summary>
    public DateTime OrderDate { get; }

    /// <summary>
    /// Estado actual de la orden.
    /// </summary>
    public OrderStatus Status { get; private set; }

    /// <summary>
    /// Productos de la orden (solo lectura).
    /// </summary>
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    /// <summary>
    /// Crea una orden nueva en estado Active.
    /// </summary>
    public Order(Guid id, Guid customerId, DateTime orderDate)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El Id no puede estar vacío.", nameof(id));
        if (customerId == Guid.Empty)
            throw new ArgumentException("El Id del cliente no puede estar vacío.", nameof(customerId));
        if (orderDate == default)
            throw new ArgumentException("La fecha no puede ser por defecto.", nameof(orderDate));

        Id = id;
        CustomerId = customerId;
        OrderDate = orderDate;
        Status = OrderStatus.Active;
    }

    /// <summary>
    /// Agrega un producto a la orden.
    /// </summary>
    public void AddItem(Guid productId, int quantity, decimal unitPrice)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("El producto no puede estar vacío.", nameof(productId));

        Guard.GreaterThan(quantity, 0, nameof(quantity));
        Guard.GreaterThan(unitPrice, 0, nameof(unitPrice));

        var exists = _items.Any(i => i.ProductId == productId);
        if (exists)
            throw new InvalidOperationException("Ese producto ya está en la orden.");

        _items.Add(new OrderItem(productId, quantity, unitPrice));
    }

    /// <summary>
    /// Precio total de la orden.
    /// </summary>
    public decimal Total => _items.Sum(i => i.LineTotal);
}
