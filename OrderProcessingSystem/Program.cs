using OrderProcessingSystem.Services;

namespace OrderProcessingSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==================================");
        Console.WriteLine("       ORDER PROCESSING SYSTEM");
        Console.WriteLine("==================================");

        string inputFile = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "orders.json"
        );

        string outputFile = Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "reports",
            "sales-report.json"
        );

        // Initialize services
        var jsonService = new JsonFileService();
        var pricingService = new PricingService();
        var reportService = new ReportService(pricingService);

        // Read orders
        Console.WriteLine("\nReading orders...");

        var orders = jsonService.ReadOrders(inputFile);

        if (orders.Count == 0)
        {
            Console.WriteLine("No valid orders available for processing.");
            return;
        }

        Console.WriteLine($"Successfully loaded {orders.Count} orders.");

        // Display individual order totals
        Console.WriteLine("\nORDER DETAILS");
        Console.WriteLine("----------------------------------");

        foreach (var order in orders)
        {
            decimal subtotal = pricingService.CalculateSubtotal(order);
            decimal discount = pricingService.CalculateDiscount(order);
            decimal total = pricingService.CalculateTotal(order);

            Console.WriteLine($"Order ID: {order.Id}");
            Console.WriteLine($"Customer: {order.Customer!.Name}");
            Console.WriteLine($"Subtotal: K{subtotal:N2}");
            Console.WriteLine($"Discount: K{discount:N2}");
            Console.WriteLine($"Final Total: K{total:N2}");
            Console.WriteLine("----------------------------------");
        }

        // Generate report
        Console.WriteLine("\nGenerating sales report...");

        var report = reportService.GenerateReport(orders);

        // Display summary
        Console.WriteLine("\nSALES SUMMARY");
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Total Orders: {report.TotalOrders}");
        Console.WriteLine($"Total Customers: {report.TotalCustomers}");
        Console.WriteLine($"Total Sales: K{report.TotalSales:N2}");

        // Display top customers
        Console.WriteLine("\nTOP CUSTOMERS");

        foreach (var customer in report.TopCustomers)
        {
            Console.WriteLine(
                $"{customer.CustomerName}: K{customer.TotalSpent:N2}");
        }

        // Display daily sales
        Console.WriteLine("\nSALES PER DAY");

        foreach (var daily in report.SalesPerDay)
        {
            Console.WriteLine(
                $"{daily.Date:yyyy-MM-dd}: K{daily.TotalSales:N2}");
        }

        // Save report
        Console.WriteLine("\nSaving report...");

        jsonService.SaveReport(report, outputFile);

        Console.WriteLine("\nOrder processing completed.");
    }
}