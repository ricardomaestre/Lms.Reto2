using LmsR2.Commerce.Domain.Orders.Entities;
using LmsR2.Commerce.Domain.Orders.Repositories;

namespace LmsR2.Commerce.Infrastructure.Persistence.InMemory;

/// <summary>
/// Maneja órdenes en memoria.
/// Scoped para evitar problemas de concurrencia.
/// </summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly InMemoryOrderStore _store;

    public InMemoryOrderRepository(InMemoryOrderStore store)
    {
        _store = store;
    }

    public Task AddAsync(Order order, CancellationToken ct)
    {
        _store.Add(order);
        return Task.CompletedTask;
    }

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var order = _store.GetById(id);
        return Task.FromResult(order);
    }

    public Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct)
    {
        var orders = _store.GetAll();
        return Task.FromResult(orders);
    }

    public Task UpdateAsync(Order order, CancellationToken ct)
    {
        _store.Update(order);
        return Task.CompletedTask;
    }
}
