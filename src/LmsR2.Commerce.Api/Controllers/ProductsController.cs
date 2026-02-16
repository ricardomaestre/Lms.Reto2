using Microsoft.AspNetCore.Mvc;
using LmsR2.Commerce.Application.UseCases.Products.GetProducts;
using LmsR2.Commerce.Api.Contracts;

namespace LmsR2.Commerce.Api.Controllers;

/// <summary>
/// Consulta productos disponibles.
/// </summary>
[ApiController]
[Route("api/Commerce/[controller]")]
[Produces("application/json")]
public sealed class ProductsController : ControllerBase
{
    private readonly GetProductsHandler _getHandler;

    public ProductsController(GetProductsHandler getHandler)
    {
        _getHandler = getHandler;
    }

    /// <summary>
    /// Obtiene la lista de productos.
    /// Los productos son precargados automáticamente al iniciar la aplicación.
    /// </summary> 
    [HttpGet] 
    public async Task<IActionResult> GetAll()
    { 
        var result = await _getHandler.Handle(new GetProductsQuery()); 
        return Ok(ApiResponse<IEnumerable<ProductDto>>.Ok(result.Value!, "Productos obtenidos exitosamente"));
    }
}