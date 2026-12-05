namespace OrderProcessingSystem.Models;

public class OrderReport
{
    public decimal TotalSales { get; set; }

    public int TotalOrders { get; set; }

    public int TotalCustomers { get; set; }

    public List<CustomerSales> TopCustomers { get; set; } = new();

    public List<DailySales> SalesPerDay { get; set; } = new();
}

public class CustomerSales
{
    public string CustomerName { get; set; } = string.Empty;

    public decimal TotalSpent { get; set; }
}

public class DailySales
{
    public DateTime Date { get; set; }

    public decimal TotalSales { get; set; }
}