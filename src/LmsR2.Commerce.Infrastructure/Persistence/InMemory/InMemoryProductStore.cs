using LmsR2.Commerce.Domain.Products.Entities;
using System.Collections.Concurrent;

namespace LmsR2.Commerce.Infrastructure.Persistence.InMemory;

/// <summary>
/// Almacena productos en memoria.
/// Solo permite consulta y carga inicial.
/// </summary>
public sealed class InMemoryProductStore
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    /// <summary>
    /// Solo para carga inicial de datos de prueba.
    /// </summary>
    public void Add(Product product)
    {
        _products.TryAdd(product.Id, product);
    }

    public Product? GetById(Guid id)
    {
        _products.TryGetValue(id, out var product);
        return product;
    }

    public IEnumerable<Product> GetAll()
    {
        return _products.Values;
    }

    public IEnumerable<Product> GetActive()
    {
        return _products.Values.Where(p => p.IsActive);
    }

    public bool Exists(Guid id)
    {
        return _products.ContainsKey(id);
    }
}