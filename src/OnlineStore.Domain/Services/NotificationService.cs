using OnlineStore.Domain.Events;

namespace OnlineStore.Domain.Services;

public class NotificationService
{
    private readonly Action<string> _output;
    private readonly List<string> _notifications = [];

    public IReadOnlyList<string> Notifications => _notifications;

    public NotificationService(Action<string> output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    public void Handle(object? sender, OrderPaidEventArgs e)
    {
        var message =
            $"Email to {e.Order.Customer.Email}: order #{e.Order.Number} is paid, " +
            $"{e.AmountPaid:0.00} UAH charged ({e.PaymentMethod})";

        _notifications.Add(message);
        _output(message);
    }
}
