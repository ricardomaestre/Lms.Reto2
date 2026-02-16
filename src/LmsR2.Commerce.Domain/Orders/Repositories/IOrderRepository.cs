using LmsR2.Commerce.Domain.Orders.Entities;

namespace LmsR2.Commerce.Domain.Orders.Repositories;

/// <summary>
/// Contrato para manejar órdenes.
/// </summary>
public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct);
    Task UpdateAsync(Order order, CancellationToken ct);
}