using LmsR2.Commerce.Domain.Products.Entities;
using LmsR2.Commerce.Domain.Products.Repositories;

namespace LmsR2.Commerce.Infrastructure.Persistence.InMemory;

/// <summary>
/// Maneja productos en memoria.
/// Solo operaciones de consulta.
/// </summary>
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly InMemoryProductStore _store;

    public InMemoryProductRepository(InMemoryProductStore store)
    {
        _store = store;
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var product = _store.GetById(id);
        return Task.FromResult(product);
    }

    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct)
    {
        var products = _store.GetAll();
        return Task.FromResult(products);
    }

    public Task<IEnumerable<Product>> GetActiveAsync(CancellationToken ct)
    {
        var products = _store.GetActive();
        return Task.FromResult(products);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct)
    {
        var exists = _store.Exists(id);
        return Task.FromResult(exists);
    }
}