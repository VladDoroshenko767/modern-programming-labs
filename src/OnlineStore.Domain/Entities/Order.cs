using OnlineStore.Domain.Discounts;
using OnlineStore.Domain.Exceptions;
using OnlineStore.Domain.Payments;

namespace OnlineStore.Domain.Entities;

public class Order
{
    private static int _lastNumber;

    private readonly List<OrderItem> _items = [];

    public Guid Id { get; } = Guid.NewGuid();
    public int Number { get; } = Interlocked.Increment(ref _lastNumber);
    public Customer Customer { get; }
    public OrderStatus Status { get; private set; } = OrderStatus.Created;
    public decimal? AmountPaid { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;

    public decimal Total => _items.Sum(item => item.Total);

    public Order(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        Customer = customer;
    }

    public void AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        EnsureItemsCanBeChanged();

        var index = _items.FindIndex(item => item.Product == product);
        if (index >= 0)
            _items[index] = new OrderItem(product, _items[index].Quantity + quantity);
        else
            _items.Add(new OrderItem(product, quantity));
    }

    public void RemoveItem(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        EnsureItemsCanBeChanged();

        var index = _items.FindIndex(item => item.Product == product);
        if (index < 0)
            throw new InvalidOperationException($"Product '{product.Name}' is not in the order.");

        _items.RemoveAt(index);
    }

    public void Pay(IPaymentMethod method) =>
        Pay(method, DiscountPolicies.NoDiscount);

    public void Pay(IPaymentMethod method, Func<decimal, decimal> discountPolicy)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(discountPolicy);

        if (Status is OrderStatus.Paid or OrderStatus.Shipped or OrderStatus.Delivered)
            throw new DomainRuleViolationException(DomainRuleNames.OrderAlreadyPaid, "Order is already paid.");
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cancelled order cannot be paid.");
        if (_items.Count == 0)
            throw new InvalidOperationException("Cannot pay an empty order.");

        var amount = discountPolicy(Total);
        if (amount <= 0 || amount > Total)
            throw new ArgumentOutOfRangeException(nameof(discountPolicy), "Discount policy returned an invalid amount.");

        method.Pay(amount);
        AmountPaid = amount;
        Status = OrderStatus.Paid;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Paid)
            throw new InvalidOperationException($"Only a paid order can be shipped, but the order is {Status}.");

        Status = OrderStatus.Shipped;
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new InvalidOperationException($"Only a shipped order can be delivered, but the order is {Status}.");

        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        if (Status is not (OrderStatus.Created or OrderStatus.Paid))
            throw new InvalidOperationException($"Cannot cancel an order in status {Status}.");

        Status = OrderStatus.Cancelled;
    }

    private void EnsureItemsCanBeChanged()
    {
        if (Status != OrderStatus.Created)
            throw new InvalidOperationException("Items can be changed only in a new order.");
    }

    public bool HasFreeDelivery => this is { Status: OrderStatus.Paid, Total: >= 2000m };

    public string GetStatusDescription() => Status switch
    {
        OrderStatus.Created => "Order is created and waiting for payment",
        OrderStatus.Paid => "Order is paid and waiting for shipment",
        OrderStatus.Shipped => "Order has been shipped",
        OrderStatus.Delivered => "Order has been delivered",
        OrderStatus.Cancelled => "Order was cancelled",
        _ => "Unknown status"
    };

    public OrderCategory GetOrderCategory() => Total switch
    {
        < 500m => OrderCategory.Small,
        < 5000m => OrderCategory.Medium,
        _ => OrderCategory.Large
    };

    public string GetDeliveryDescription() => this switch
    {
        { Status: OrderStatus.Paid, Total: >= 2000m } => "Free Delivery",
        { Status: OrderStatus.Paid } => "Paid Delivery",
        { Status: OrderStatus.Shipped or OrderStatus.Delivered } => "Delivery is already arranged",
        { Status: OrderStatus.Cancelled } => "No delivery for a cancelled order",
        _ => "Delivery is available after payment"
    };

    public override string ToString() => $"Order #{Number} | {Customer.Name} | {Status} | {Total:0.00} UAH";
}
