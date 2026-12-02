using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Rules;

namespace OnlineStore.Domain.Extensions;

public static class OrderExtensions
{
    public static bool IsLargeOrder(this Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return OrderRules.LargeOrder(order);
    }

    public static string GetSummary(this Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return $"Order #{order.Number} | {order.Customer.Name} | {order.Status} | " +
               $"{order.Items.Count} item(s) | {order.Total:0.00} UAH | {order.GetOrderCategory()}";
    }

    extension(Order order)
    {
        public int TotalUnits => order.Items.Sum(item => item.Quantity);
    }
}
