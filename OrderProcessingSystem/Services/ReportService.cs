using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class ReportService
{
    private readonly PricingService _pricingService;

    public ReportService(PricingService pricingService)
    {
        _pricingService = pricingService;
    }

    public OrderReport GenerateReport(List<Order> orders)
    {
        var report = new OrderReport
        {
            TotalOrders = orders.Count,

            TotalCustomers = orders
                .Select(o => o.Customer!.Id)
                .Distinct()
                .Count(),

            TotalSales = orders.Sum(o =>
                _pricingService.CalculateTotal(o)),

            TopCustomers = GetTopCustomers(orders),

            SalesPerDay = GetSalesPerDay(orders)
        };

        return report;
    }

    private List<CustomerSales> GetTopCustomers(List<Order> orders)
    {
        return orders
            .GroupBy(o => o.Customer!.Id)
            .Select(group => new CustomerSales
            {
                CustomerName = group.First().Customer!.Name,

                TotalSpent = group.Sum(o =>
                    _pricingService.CalculateTotal(o))
            })
            .OrderByDescending(c => c.TotalSpent)
            .Take(5)
            .ToList();
    }

    private List<DailySales> GetSalesPerDay(List<Order> orders)
    {
        return orders
            .GroupBy(o => o.OrderDate.Date)
            .Select(group => new DailySales
            {
                Date = group.Key,

                TotalSales = group.Sum(o =>
                    _pricingService.CalculateTotal(o))
            })
            .OrderBy(d => d.Date)
            .ToList();
    }
}