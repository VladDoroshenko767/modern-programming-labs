namespace OnlineStore.Domain.Payments;

public class BankTransferPayment : IPaymentMethod
{
    private readonly List<decimal> _transactions = [];

    public string Iban { get; }
    public string Name => "Bank transfer";
    public IReadOnlyList<decimal> Transactions => _transactions;

    public BankTransferPayment(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
            throw new ArgumentException("IBAN cannot be empty.", nameof(iban));

        var normalized = iban.Replace(" ", string.Empty).ToUpperInvariant();
        if (normalized.Length != 29 || !normalized.StartsWith("UA", StringComparison.Ordinal))
            throw new ArgumentException("IBAN must start with UA and contain 29 characters.", nameof(iban));

        Iban = normalized;
    }

    public void Pay(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount must be greater than zero.");

        _transactions.Add(amount);
    }
}
