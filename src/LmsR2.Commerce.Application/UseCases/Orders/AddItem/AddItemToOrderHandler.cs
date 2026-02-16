using LmsR2.Commerce.Application.Common;
using LmsR2.Commerce.Domain.Orders.Repositories;
using LmsR2.Commerce.Domain.Products.Repositories;

namespace LmsR2.Commerce.Application.UseCases.Orders.AddItem;

/// <summary>
/// Agrega productos a órdenes existentes.
/// </summary>
public sealed class AddItemToOrderHandler
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;

    public AddItemToOrderHandler(IOrderRepository orderRepo, IProductRepository productRepo)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
    }

    /// <summary>
    /// Agrega el producto a la orden.
    /// </summary>
    public async Task<Result<string>> Handle(AddItemToOrderCommand command, CancellationToken ct = default)
    {
        var order = await _orderRepo.GetByIdAsync(command.OrderId, ct);
        if (order == null)
            return Result<string>.Fail(Error.Domain.NotFound($"Orden con Id {command.OrderId} no encontrada", command.OrderId));

        var product = await _productRepo.GetByIdAsync(command.ProductId, ct);        // Validar que el producto existe
        if (product == null)
            return Result<string>.Fail(Error.Domain.NotFound($"Producto con Id {command.ProductId} no encontrado", command.ProductId));

        try
        {
            order.AddItem(command.ProductId, command.Quantity, command.UnitPrice); // Agregar ítem a la orden (aplicando reglas de negocio)

            await _orderRepo.UpdateAsync(order, ct);

            return Result<string>.Ok($"Ítem agregado exitosamente a la orden {command.OrderId}");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail(Error.Domain.InvalidOperation(ex.Message));
        }
    }
}