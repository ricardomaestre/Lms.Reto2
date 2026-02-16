using Microsoft.AspNetCore.Mvc;
using LmsR2.Commerce.Application.UseCases.Orders.CreateOrder;
using LmsR2.Commerce.Api.Contracts;

namespace LmsR2.Commerce.Api.Controllers;

/// <summary>
/// Maneja la creación de órdenes.
/// </summary>
[ApiController]
[Route("api/Commerce/orders")]
[Produces("application/json")]
public sealed class CreateOrderController : ControllerBase
{
    private readonly CreateOrderHandler _createHandler;

    public CreateOrderController(CreateOrderHandler createHandler)
    {
        _createHandler = createHandler;
    }

    /// <summary>
    /// Crea una orden nueva.
    /// </summary>
    [HttpPost] 
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        var result = await _createHandler.Handle(command);

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<CreateOrderResponse>.Ok(result.Value!, "Orden creada exitosamente"));
        } 
        return BadRequest(ApiResponse<object>.Fail(result.Errors.Select(ApiError.FromApplicationError), "Error al crear la orden"));
    }
}