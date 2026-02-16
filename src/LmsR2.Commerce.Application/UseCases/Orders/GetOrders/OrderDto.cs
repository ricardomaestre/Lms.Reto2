using LmsR2.Commerce.Domain.Orders.Entities;

namespace LmsR2.Commerce.Application.UseCases.Orders.GetOrders;

/// <summary>
/// DTO para representar una orden en las consultas.
/// </summary>
public sealed class OrderDto
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public DateTime OrderDate { get; init; }
    public OrderStatus Status { get; init; }
    public decimal Total { get; init; }
    public int ItemCount { get; init; }
    public IEnumerable<OrderItemDto> Items { get; init; } = new List<OrderItemDto>();
}

/// <summary>
/// DTO para representar un ítem de orden.
/// </summary>
public sealed class OrderItemDto
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal Subtotal { get; init; }
}