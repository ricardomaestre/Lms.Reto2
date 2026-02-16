using Microsoft.AspNetCore.Mvc;
using LmsR2.Commerce.Application.UseCases.Orders.GetOrders;
using LmsR2.Commerce.Api.Contracts;

namespace LmsR2.Commerce.Api.Controllers;

/// <summary>
/// Maneja las consultas de órdenes.
/// </summary>
[ApiController]
[Route("api/Commerce/orders")]
[Produces("application/json")]
public sealed class OrderQueriesController : ControllerBase
{
    private readonly GetOrdersHandler _getOrdersHandler;

    public OrderQueriesController(GetOrdersHandler getOrdersHandler)
    {
        _getOrdersHandler = getOrdersHandler;
    }

    /// <summary>
    /// Obtiene todas las órdenes creadas.
    /// </summary>
    [HttpGet] 
    public async Task<IActionResult> GetAllOrders()
    { 
        var result = await _getOrdersHandler.Handle(new GetOrdersQuery());

        return Ok(ApiResponse<IEnumerable<OrderDto>>.Ok(result.Value!, "Todas las órdenes obtenidas exitosamente"));
    }
}