using OnlineStore.Domain.Entities;

namespace OnlineStore.Domain.Events;

public class OrderPaidEventArgs : EventArgs
{
    public Order Order { get; }
    public decimal AmountPaid { get; }
    public string PaymentMethod { get; }

    public OrderPaidEventArgs(Order order, decimal amountPaid, string paymentMethod)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentException.ThrowIfNullOrWhiteSpace(paymentMethod);

        Order = order;
        AmountPaid = amountPaid;
        PaymentMethod = paymentMethod;
    }
}
