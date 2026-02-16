using LmsR2.Commerce.Domain.Products.Entities;

namespace LmsR2.Commerce.Domain.Products.Repositories;

/// <summary>
/// Define el contrato del repositorio de productos.
/// Solo operaciones de consulta.
/// </summary>
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct);
    Task<IEnumerable<Product>> GetActiveAsync(CancellationToken ct);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct);
}