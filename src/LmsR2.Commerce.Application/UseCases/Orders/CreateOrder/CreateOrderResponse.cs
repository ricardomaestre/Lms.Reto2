namespace LmsR2.Commerce.Application.UseCases.Orders.CreateOrder;

/// <summary>
/// Datos de la orden creada.
/// </summary>
public sealed class CreateOrderResponse
{
    public Guid OrderId { get; }
    public Guid CustomerId { get; }
    public DateTime OrderDate { get; }
    public decimal Total { get; }
    public int TotalItems { get; }

    public CreateOrderResponse(Guid orderId, Guid customerId, DateTime orderDate, decimal total, int totalItems)
    {
        OrderId = orderId;
        CustomerId = customerId;
        OrderDate = orderDate;
        Total = total;
        TotalItems = totalItems;
    }
}