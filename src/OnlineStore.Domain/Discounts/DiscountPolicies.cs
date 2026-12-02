namespace OnlineStore.Domain.Discounts;

public static class DiscountPolicies
{
    public static readonly Func<decimal, decimal> NoDiscount = total => total;

    public static readonly Func<decimal, decimal> TenPercentDiscount = total => Math.Round(total * 0.90m, 2);

    public static readonly Func<decimal, decimal> TwentyPercentDiscount = total => Math.Round(total * 0.80m, 2);
}
