using System.Text.Json;
using OrderProcessingSystem.Models;
using OrderProcessingSystem.Services;

namespace OrderProcessingSystem.Tests.Services;

public class JsonFileServiceTests
{
    private readonly JsonFileService _jsonService = new();

    [Fact]
    public void ReadOrders_ReturnsOrders_WhenJsonIsValid()
    {
        // Arrange
        string filePath = Path.GetTempFileName();

        string json = """
        [
            {
                "id": 1,
                "customer": {
                    "id": 1,
                    "name": "John Banda",
                    "email": "john@example.com"
                },
                "orderDate": "2026-12-01T10:30:00",
                "items": [
                    {
                        "productName": "Laptop",
                        "unitPrice": 750,
                        "quantity": 1
                    }
                ]
            }
        ]
        """;

        File.WriteAllText(filePath, json);

        try
        {
            // Act
            var orders = _jsonService.ReadOrders(filePath);

            // Assert
            Assert.Single(orders);
            Assert.Equal(1, orders[0].Id);
            Assert.Equal("John Banda", orders[0].Customer!.Name);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ReadOrders_ReturnsEmptyList_WhenFileDoesNotExist()
    {
        // Arrange
        string filePath = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".json");

        // Act
        var orders = _jsonService.ReadOrders(filePath);

        // Assert
        Assert.Empty(orders);
    }

    [Fact]
    public void ReadOrders_ReturnsEmptyList_WhenJsonIsMalformed()
    {
        // Arrange
        string filePath = Path.GetTempFileName();

        File.WriteAllText(filePath, "{ invalid json }");

        try
        {
            // Act
            var orders = _jsonService.ReadOrders(filePath);

            // Assert
            Assert.Empty(orders);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void ReadOrders_SkipsOrdersWithInvalidItems()
    {
        // Arrange
        string filePath = Path.GetTempFileName();

        string json = """
        [
            {
                "id": 1,
                "customer": {
                    "id": 1,
                    "name": "John Banda",
                    "email": "john@example.com"
                },
                "orderDate": "2026-12-01T10:30:00",
                "items": [
                    {
                        "productName": "Laptop",
                        "unitPrice": -750,
                        "quantity": 1
                    }
                ]
            }
        ]
        """;

        File.WriteAllText(filePath, json);

        try
        {
            // Act
            var orders = _jsonService.ReadOrders(filePath);

            // Assert
            Assert.Empty(orders);
        }
        finally
        {
            File.Delete(filePath);
        }
    }

    [Fact]
    public void SaveReport_CreatesJsonReportSuccessfully()
    {
        // Arrange
        string directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        string filePath = Path.Combine(directory, "report.json");

        var report = new OrderReport
        {
            TotalOrders = 5,
            TotalCustomers = 3,
            TotalSales = 3627.50m
        };

        try
        {
            // Act
            _jsonService.SaveReport(report, filePath);

            // Assert
            Assert.True(File.Exists(filePath));

            string json = File.ReadAllText(filePath);

            var savedReport = JsonSerializer.Deserialize<OrderReport>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            Assert.NotNull(savedReport);
            Assert.Equal(5, savedReport.TotalOrders);
            Assert.Equal(3, savedReport.TotalCustomers);
            Assert.Equal(3627.50m, savedReport.TotalSales);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }
}