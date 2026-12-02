using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Events;
using OnlineStore.Domain.Payments;

namespace OnlineStore.Domain.Services;

public class OrderService
{
    private readonly Action<string> _logger;

    public event EventHandler<OrderPaidEventArgs>? OrderPaid;

    public OrderService(Action<string> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public void AddItem(Order order, Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.AddItem(product, quantity);
        _logger($"Item added to order #{order.Number}: {product.Name} x{quantity}");
    }

    public void PayOrder(Order order, IPaymentMethod method, Func<decimal, decimal> discountPolicy)
    {
        ArgumentNullException.ThrowIfNull(order);

        try
        {
            order.Pay(method, discountPolicy);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            _logger($"Payment of order #{order.Number} failed: {ex.Message}");
            throw;
        }

        var amount = order.AmountPaid.GetValueOrDefault();
        _logger($"Order #{order.Number} paid with {method.Name}: {amount:0.00} UAH");

        OnOrderPaid(new OrderPaidEventArgs(order, amount, method.Name));
    }

    public void CancelOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.Cancel();
        _logger($"Order #{order.Number} cancelled");
    }

    public void ShipOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.Ship();
        _logger($"Order #{order.Number} shipped");
    }

    public void DeliverOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        order.Deliver();
        _logger($"Order #{order.Number} delivered");
    }

    protected virtual void OnOrderPaid(OrderPaidEventArgs e) =>
        OrderPaid?.Invoke(this, e);
}
