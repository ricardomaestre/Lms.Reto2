using LmsR2.Commerce.Application.Common;
using LmsR2.Commerce.Domain.Orders.Entities;
using LmsR2.Commerce.Domain.Orders.Repositories;
using LmsR2.Commerce.Domain.Products.Repositories;

namespace LmsR2.Commerce.Application.UseCases.Orders.CreateOrder;

/// <summary>
/// Maneja la creación de órdenes nuevas.
/// </summary>
public sealed class CreateOrderHandler
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;

    public CreateOrderHandler(IOrderRepository orderRepo, IProductRepository productRepo)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
    }

    /// <summary>
    /// Crea la orden con sus productos.
    /// </summary>
    public async Task<Result<CreateOrderResponse>> Handle(CreateOrderCommand command, CancellationToken ct = default)
    {
        var order = new Order(Guid.NewGuid(), command.CustomerId, DateTime.UtcNow);

        foreach (var item in command.Items)
        {
            try
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId, ct);
                if (product == null)
                {
                    return Result<CreateOrderResponse>.Fail(
                        Error.Domain.NotFound("Producto", item.ProductId));
                }

                // Validar que el producto está activo
                if (!product.IsActive)
                {
                    return Result<CreateOrderResponse>.Fail(
                        Error.Domain.InvalidOperation($"El producto {product.Name} no está activo"));
                }

                order.AddItem(item.ProductId, item.Quantity, item.UnitPrice);
            }
            catch (Exception ex)
            {
                return Result<CreateOrderResponse>.Fail(
                    Error.Domain.InvalidOperation(ex.Message));
            }
        }

        await _orderRepo.AddAsync(order, ct);

        return Result<CreateOrderResponse>.Ok(
            new CreateOrderResponse(order.Id, order.CustomerId, order.OrderDate, order.Total, order.Items.Count));
    }
}
