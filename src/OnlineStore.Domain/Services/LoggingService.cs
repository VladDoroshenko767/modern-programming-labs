using OnlineStore.Domain.Events;

namespace OnlineStore.Domain.Services;

public class LoggingService
{
    private readonly Action<string> _output;
    private readonly List<string> _entries = [];

    public IReadOnlyList<string> Entries => _entries;

    public LoggingService(Action<string> output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    public void Handle(object? sender, OrderPaidEventArgs e)
    {
        var entry = $"AUDIT: order #{e.Order.Number}, customer {e.Order.Customer.Name}, paid {e.AmountPaid:0.00} UAH via {e.PaymentMethod}";

        _entries.Add(entry);
        _output(entry);
    }
}
