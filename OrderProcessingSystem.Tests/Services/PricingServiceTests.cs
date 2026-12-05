using OrderProcessingSystem.Models;
using OrderProcessingSystem.Services;

namespace OrderProcessingSystem.Tests.Services;

public class PricingServiceTests
{
    private readonly PricingService _pricingService = new();

    [Fact]
    public void CalculateSubtotal_ReturnsCorrectSubtotal()
    {
        // Arrange
        var order = new Order
        {
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    UnitPrice = 750m,
                    Quantity = 1
                },
                new()
                {
                    ProductName = "Mouse",
                    UnitPrice = 25m,
                    Quantity = 2
                }
            }
        };

        // Act
        decimal result = _pricingService.CalculateSubtotal(order);

        // Assert
        Assert.Equal(800m, result);
    }

    [Fact]
    public void CalculateDiscount_AppliesBulkDiscount()
    {
        // Arrange
        var order = new Order
        {
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Keyboard",
                    UnitPrice = 80m,
                    Quantity = 10
                }
            }
        };

        // Act
        decimal result = _pricingService.CalculateDiscount(order);

        // Assert
        Assert.Equal(80m, result);
    }

    [Fact]
    public void CalculateDiscount_AppliesLargeOrderDiscount()
    {
        // Arrange
        var order = new Order
        {
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Monitor",
                    UnitPrice = 1200m,
                    Quantity = 1
                }
            }
        };

        // Act
        decimal result = _pricingService.CalculateDiscount(order);

        // Assert
        Assert.Equal(180m, result);
    }

    [Fact]
    public void CalculateDiscount_LargeOrderTakesPriorityOverBulkDiscount()
    {
        // Arrange
        var order = new Order
        {
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    UnitPrice = 120m,
                    Quantity = 10
                }
            }
        };

        // Act
        decimal result = _pricingService.CalculateDiscount(order);

        // Assert
        Assert.Equal(180m, result);
    }

    [Fact]
    public void CalculateDiscount_ReturnsZero_WhenNoDiscountApplies()
    {
        // Arrange
        var order = new Order
        {
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Mouse",
                    UnitPrice = 25m,
                    Quantity = 2
                }
            }
        };

        // Act
        decimal result = _pricingService.CalculateDiscount(order);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculateTotal_ReturnsCorrectFinalAmount()
    {
        // Arrange
        var order = new Order
        {
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Monitor",
                    UnitPrice = 1200m,
                    Quantity = 1
                }
            }
        };

        // Act
        decimal result = _pricingService.CalculateTotal(order);

        // Assert
        Assert.Equal(1020m, result);
    }
}