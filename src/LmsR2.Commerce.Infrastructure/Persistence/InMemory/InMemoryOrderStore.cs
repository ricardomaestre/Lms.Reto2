using LmsR2.Commerce.Domain.Orders.Entities;
using System.Collections.Concurrent;

namespace LmsR2.Commerce.Infrastructure.Persistence.InMemory;

/// <summary>
/// Almacena órdenes en memoria.
/// Singleton para mantener estado entre requests.
/// </summary>
public sealed class InMemoryOrderStore
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public void Add(Order order)
    {
        _orders.TryAdd(order.Id, order);
    }

    public Order? GetById(Guid id)
    {
        _orders.TryGetValue(id, out var order);
        return order;
    }

    public void Update(Order order)
    {
        _orders.AddOrUpdate(order.Id, order, (key, oldValue) => order);
    }

    public IEnumerable<Order> GetAll()
    {
        return _orders.Values;
    }
}