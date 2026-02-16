namespace LmsR2.Commerce.Domain.Orders.Entities;

/// <summary>
/// Define el estado de una orden en su ciclo de vida.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Estado de una orden activa.
    /// Permite modificaciones como agregar o quitar ítems.
    /// </summary>
    Active = 0
}