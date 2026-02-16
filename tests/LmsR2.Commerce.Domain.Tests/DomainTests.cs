using LmsR2.Commerce.Domain.Orders.Entities;
using LmsR2.Commerce.Domain.Products.Entities;

namespace LmsR2.Commerce.Domain.Tests;

public class OrderTests
{
    [Fact]
    public void Order_ShouldInitializeWithActiveStatus()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var orderDate = DateTime.UtcNow;
        
        // Act
        var order = new Order(orderId, customerId, orderDate);
        
        // Assert
        Assert.Equal(orderId, order.Id);
        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal(orderDate, order.OrderDate);
        Assert.Equal(OrderStatus.Active, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(0, order.Total);
    }

    [Fact]
    public void AddItem_ShouldAddItemToOrder_WhenValidData()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow);
        var productId = Guid.NewGuid();
        const int quantity = 2;
        const decimal unitPrice = 10.50m;

        // Act
        order.AddItem(productId, quantity, unitPrice);

        // Assert
        Assert.Single(order.Items);
        Assert.Equal(21.00m, order.Total);
        
        var item = order.Items.First();
        Assert.Equal(productId, item.ProductId);
        Assert.Equal(quantity, item.Quantity);
        Assert.Equal(unitPrice, item.UnitPrice);
    }

    [Fact]
    public void AddItem_ShouldThrowException_WhenProductAlreadyExists()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow);
        var productId = Guid.NewGuid();

        order.AddItem(productId, 1, 10.00m);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(
            () => order.AddItem(productId, 2, 15.00m));
        
        Assert.Contains("ya está en la orden", exception.Message);
    }
}

 