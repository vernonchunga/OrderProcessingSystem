using OrderProcessingSystem.Models;

namespace OrderProcessingSystem.Services;

public class PricingService
{
    private const decimal BulkDiscountRate = 0.10m;
    private const decimal LargeOrderDiscountRate = 0.15m;
    private const int BulkQuantityThreshold = 10;
    private const decimal LargeOrderThreshold = 1000m;

    public decimal CalculateSubtotal(Order order)
    {
        return order.Items.Sum(item => item.TotalPrice);
    }

    public decimal CalculateDiscount(Order order)
    {
        decimal subtotal = CalculateSubtotal(order);
        int totalQuantity = order.Items.Sum(item => item.Quantity);

        // Large order discount takes priority.
        if (subtotal >= LargeOrderThreshold)
        {
            return subtotal * LargeOrderDiscountRate;
        }

        // Bulk quantity applies when total quantity is 10 or more.
        if (totalQuantity >= BulkQuantityThreshold)
        {
            return subtotal * BulkDiscountRate;
        }

        return 0m;

    }

    public decimal CalculateTotal(Order order)
    {
        decimal subtotal = CalculateSubtotal(order);

        decimal discount = CalculateDiscount(order);

        return subtotal - discount;

    }
}