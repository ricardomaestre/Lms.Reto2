using Microsoft.AspNetCore.Mvc;
using LmsR2.Commerce.Application.UseCases.Orders.AddItem;
using LmsR2.Commerce.Api.Contracts;

namespace LmsR2.Commerce.Api.Controllers;

/// <summary>
/// Agrega productos a órdenes existentes.
/// </summary>
[ApiController]
[Route("api/Commerce/orders")]
[Produces("application/json")]
public sealed class AddItemToOrderController : ControllerBase
{
    private readonly AddItemToOrderHandler _addItemHandler;

    public AddItemToOrderController(AddItemToOrderHandler addItemHandler)
    {
        _addItemHandler = addItemHandler;
    }

    /// <summary>
    /// Agrega un producto a la orden.
    /// </summary>
    [HttpPost("add-item")] 
    public async Task<IActionResult> AddItem([FromBody] AddItemToOrderCommand request)
    { 
        var result = await _addItemHandler.Handle(request);

        if (result.IsSuccess)
        {
            return Ok(ApiResponse<string>.Ok(result.Value!, "Ítem agregado exitosamente"));
        } 

        return BadRequest(ApiResponse<object>.Fail(result.Errors.Select(ApiError.FromApplicationError), "Error al agregar el ítem"));
    }
}