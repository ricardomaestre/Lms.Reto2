namespace LmsR2.Commerce.Application.UseCases.Orders.CreateOrder;

/// <summary>
/// Comando para crear una nueva orden.
/// </summary>
public sealed class CreateOrderCommand
{
    public Guid CustomerId { get; init; }
    public ICollection<CreateOrderItemRequest> Items { get; init; } = new List<CreateOrderItemRequest>();
}

/// <summary>
/// Representa un ítem dentro del comando de creación.
/// </summary>
public sealed class CreateOrderItemRequest
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}