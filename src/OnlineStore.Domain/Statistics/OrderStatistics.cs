using OnlineStore.Domain.Entities;
using OnlineStore.Domain.ValueObjects;

namespace OnlineStore.Domain.Statistics;

public record CustomerOrders(string CustomerName, int OrdersCount);

public record ProductSales(string ProductName, int UnitsSold);

public record CustomerSpending(CustomerId CustomerId, string CustomerName, decimal TotalSpent);

public static class OrderStatistics
{
    public static IReadOnlyList<Order> GetOrdersAbove(IEnumerable<Order> orders, decimal threshold = 1000m) =>
        orders
            .Where(o => o.Total > threshold)
            .OrderByDescending(o => o.Total)
            .ToList();

    public static IReadOnlyList<Order> GetTopByTotal(IEnumerable<Order> orders, int count = 5) =>
        orders
            .OrderByDescending(o => o.Total)
            .Take(count)
            .ToList();

    public static decimal GetTotalSales(IEnumerable<Order> orders) =>
        GetSales(orders).Sum(o => o.Total);

    public static decimal GetAverageOrderValue(IEnumerable<Order> orders)
    {
        var sales = GetSales(orders).ToList();
        return sales.Count == 0 ? 0m : sales.Average(o => o.Total);
    }

    public static IReadOnlyList<CustomerOrders> GetOrdersCountByCustomer(IEnumerable<Order> orders) =>
        orders
            .GroupBy(o => o.Customer.Id)
            .Select(group => new CustomerOrders(group.First().Customer.Name, group.Count()))
            .OrderByDescending(x => x.OrdersCount)
            .ThenBy(x => x.CustomerName)
            .ToList();

    public static IReadOnlyList<Product> GetProductsInOrders(IEnumerable<Order> orders) =>
        orders
            .SelectMany(o => o.Items)
            .Select(item => item.Product)
            .Distinct()
            .OrderBy(p => p.Name)
            .ToList();

    public static IReadOnlyList<ProductSales> GetTopProductsByQuantity(IEnumerable<Order> orders, int count = 3) =>
        GetSales(orders)
            .SelectMany(o => o.Items)
            .GroupBy(item => item.Product)
            .Select(group => new ProductSales(group.Key.Name, group.Sum(item => item.Quantity)))
            .OrderByDescending(x => x.UnitsSold)
            .ThenBy(x => x.ProductName)
            .Take(count)
            .ToList();

    public static IReadOnlyList<CustomerSpending> GetCustomersWhoSpentMoreThan(IEnumerable<Order> orders, decimal amount = 5000m) =>
        GetSpendingByCustomer(orders)
            .Where(s => s.TotalSpent > amount)
            .OrderByDescending(s => s.TotalSpent)
            .ToList();

    public static bool HasOrderAbove(IEnumerable<Order> orders, decimal amount = 10000m) =>
        orders.Any(o => o.Total > amount);

    public static bool AllOrdersHaveItems(IEnumerable<Order> orders) =>
        orders.All(o => o.Items.Count > 0);

    public static Dictionary<CustomerId, decimal> GetTotalSpentByCustomer(IEnumerable<Order> orders) =>
        GetSpendingByCustomer(orders)
            .ToDictionary(s => s.CustomerId, s => s.TotalSpent);

    private static IEnumerable<Order> GetSales(IEnumerable<Order> orders) =>
        orders.Where(o => o.Status is OrderStatus.Paid or OrderStatus.Shipped or OrderStatus.Delivered);

    private static IEnumerable<CustomerSpending> GetSpendingByCustomer(IEnumerable<Order> orders) =>
        GetSales(orders)
            .GroupBy(o => o.Customer.Id)
            .Select(group => new CustomerSpending(group.Key, group.First().Customer.Name, group.Sum(o => o.Total)));
}
