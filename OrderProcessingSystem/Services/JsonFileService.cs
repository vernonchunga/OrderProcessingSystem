using System.Text.Json;
using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class JsonFileService
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public List<Order> ReadOrders(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: File not found at {filePath}");
            return new List<Order>();
        }

        try
        {
            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("Warning: JSON file is empty.");
                return new List<Order>();
            }

            List<Order>? orders = JsonSerializer.Deserialize<List<Order>>(
                json, _options);

            if (orders == null)
            {
                Console.WriteLine("Warning: No orders found in JSON file.");
                return new List<Order>();
            }

            return ValidateOrders(orders);
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON parsing error: {ex.Message}");
            return new List<Order>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"File reading error: {ex.Message}");
            return new List<Order>();
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"File access error: {ex.Message}");
            return new List<Order>();
        }
    }

    private List<Order> ValidateOrders(List<Order> orders)
    {
        var validOrders = new List<Order>();

        foreach (var order in orders)
        {
            if (order == null)
            {
                Console.WriteLine("Skipping invalid order: Order is null.");
                continue;
            }

            if (order.Id <= 0)
            {
                Console.WriteLine("Skipping order with invalid ID.");
                continue;
            }

            if (order.Customer == null ||
                order.Customer.Id <= 0 ||
                string.IsNullOrWhiteSpace(order.Customer.Name))
            {
                Console.WriteLine($"Skipping order {order.Id}: Invalid customer.");
                continue;
            }

            if (order.OrderDate == default)
            {
                Console.WriteLine($"Skipping order {order.Id}: Invalid date.");
                continue;
            }

            if (order.Items == null || order.Items.Count == 0)
            {
                Console.WriteLine($"Skipping order {order.Id}: No items found.");
                continue;
            }

            bool hasInvalidItems = order.Items.Any(item =>
                item == null ||
                string.IsNullOrWhiteSpace(item.ProductName) ||
                item.UnitPrice <= 0 ||
                item.Quantity <= 0);

            if (hasInvalidItems)
            {
                Console.WriteLine($"Skipping order {order.Id}: Invalid order items.");
                continue;
            }

            validOrders.Add(order);
        }

        return validOrders;
    }

    public void SaveReport(OrderReport report, string filePath)
    {
        try
        {
            string? directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(report, _options);

            File.WriteAllText(filePath, json);

            Console.WriteLine($"Report successfully saved to: {filePath}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error saving report: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Permission error saving report: {ex.Message}");
        }
    }
}