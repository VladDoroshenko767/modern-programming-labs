using OnlineStore.Domain.Entities;

namespace OnlineStore.Domain.Rules;

public static class OrderRules
{
    public const decimal LargeOrderThreshold = 5000m;

    public static readonly Predicate<Order> LargeOrder =
        order => order.Total >= LargeOrderThreshold;
}
