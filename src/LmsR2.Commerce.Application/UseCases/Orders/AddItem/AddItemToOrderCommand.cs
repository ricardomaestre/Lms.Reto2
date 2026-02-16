namespace LmsR2.Commerce.Application.UseCases.Orders.AddItem;

/// <summary>
/// Comando para agregar un ítem a una orden existente.
/// </summary>
public sealed class AddItemToOrderCommand
{
    public Guid OrderId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}