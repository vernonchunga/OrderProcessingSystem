using OrderProcessingSystem.Models;
using OrderProcessingSystem.Services;

namespace OrderProcessingSystem.Tests.Services;

public class ReportServiceTests
{
    private readonly PricingService _pricingService = new();

    private readonly ReportService _reportService;

    public ReportServiceTests()
    {
        _reportService = new ReportService(_pricingService);
    }

    private List<Order> GetSampleOrders()
    {
        return new List<Order>
        {
            new()
            {
                Id = 1,
                Customer = new Customer
                {
                    Id = 1,
                    Name = "John Banda",
                    Email = "john@example.com"
                },
                OrderDate = new DateTime(2026, 12, 1),
                Items = new List<OrderItem>
                {
                    new()
                    {
                        ProductName = "Laptop",
                        UnitPrice = 750m,
                        Quantity = 1
                    }
                }
            },

            new()
            {
                Id = 2,
                Customer = new Customer
                {
                    Id = 2,
                    Name = "Mary Phiri",
                    Email = "mary@example.com"
                },
                OrderDate = new DateTime(2026, 12, 1),
                Items = new List<OrderItem>
                {
                    new()
                    {
                        ProductName = "Keyboard",
                        UnitPrice = 80m,
                        Quantity = 10
                    }
                }
            },

            new()
            {
                Id = 3,
                Customer = new Customer
                {
                    Id = 1,
                    Name = "John Banda",
                    Email = "john@example.com"
                },
                OrderDate = new DateTime(2026, 12, 2),
                Items = new List<OrderItem>
                {
                    new()
                    {
                        ProductName = "Monitor",
                        UnitPrice = 1200m,
                        Quantity = 1
                    }
                }
            }
        };
    }

    [Fact]
    public void GenerateReport_ReturnsCorrectTotalOrders()
    {
        // Arrange
        var orders = GetSampleOrders();

        // Act
        var report = _reportService.GenerateReport(orders);

        // Assert
        Assert.Equal(3, report.TotalOrders);
    }

    [Fact]
    public void GenerateReport_ReturnsCorrectUniqueCustomerCount()
    {
        // Arrange
        var orders = GetSampleOrders();

        // Act
        var report = _reportService.GenerateReport(orders);

        // Assert
        Assert.Equal(2, report.TotalCustomers);
    }

    [Fact]
    public void GenerateReport_ReturnsCorrectTotalSales()
    {
        // Arrange
        var orders = GetSampleOrders();

        // Act
        var report = _reportService.GenerateReport(orders);

        // Assert
        Assert.Equal(2490m, report.TotalSales);
    }

    [Fact]
    public void GenerateReport_ReturnsTopCustomersInDescendingOrder()
    {
        // Arrange
        var orders = GetSampleOrders();

        // Act
        var report = _reportService.GenerateReport(orders);

        // Assert
        Assert.Equal(2, report.TopCustomers.Count);

        Assert.Equal("John Banda", report.TopCustomers[0].CustomerName);
        Assert.Equal(1770m, report.TopCustomers[0].TotalSpent);

        Assert.Equal("Mary Phiri", report.TopCustomers[1].CustomerName);
        Assert.Equal(720m, report.TopCustomers[1].TotalSpent);
    }

    [Fact]
    public void GenerateReport_GroupsSalesByDate()
    {
        // Arrange
        var orders = GetSampleOrders();

        // Act
        var report = _reportService.GenerateReport(orders);

        // Assert
        Assert.Equal(2, report.SalesPerDay.Count);

        Assert.Equal(new DateTime(2026, 12, 1),
            report.SalesPerDay[0].Date);

        Assert.Equal(1470m,
            report.SalesPerDay[0].TotalSales);

        Assert.Equal(new DateTime(2026, 12, 2),
            report.SalesPerDay[1].Date);

        Assert.Equal(1020m,
            report.SalesPerDay[1].TotalSales);
    }
}