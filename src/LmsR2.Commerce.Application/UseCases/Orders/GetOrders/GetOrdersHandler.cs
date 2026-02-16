using LmsR2.Commerce.Application.Common;
using LmsR2.Commerce.Domain.Orders.Repositories;

namespace LmsR2.Commerce.Application.UseCases.Orders.GetOrders;

/// <summary>
/// Handler para obtener todas las órdenes.
/// </summary>
public sealed class GetOrdersHandler
{
    private readonly IOrderRepository _orderRepository;

    public GetOrdersHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    /// <summary>
    /// Ejecuta la consulta de todas las órdenes.
    /// </summary>
    public async Task<Result<IEnumerable<OrderDto>>> Handle(GetOrdersQuery query, CancellationToken ct = default)
    {
        var orders = await _orderRepository.GetAllAsync(ct);

        var orderDtos = orders.Select(order => new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            OrderDate = order.OrderDate,
            Status = order.Status,
            Total = order.Total,
            ItemCount = order.Items.Count,
            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Subtotal = item.Quantity * item.UnitPrice
            })
        });

        return Result<IEnumerable<OrderDto>>.Ok(orderDtos);
    }
}