using LmsR2.Commerce.Application.Common;
using LmsR2.Commerce.Domain.Products.Repositories;

namespace LmsR2.Commerce.Application.UseCases.Products.GetProducts;

/// <summary>
/// Handler para obtener todos los productos.
/// </summary>
public sealed class GetProductsHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductsHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<IEnumerable<ProductDto>>> Handle(GetProductsQuery query, CancellationToken ct = default)
    {
        var products = await _productRepository.GetAllAsync(ct);

        var productDtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            IsActive = p.IsActive
        });

        return Result<IEnumerable<ProductDto>>.Ok(productDtos);
    }
}