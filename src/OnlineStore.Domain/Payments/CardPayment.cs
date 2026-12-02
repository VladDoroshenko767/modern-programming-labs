namespace OnlineStore.Domain.Payments;

public class CardPayment : IPaymentMethod
{
    private readonly List<decimal> _transactions = [];

    public string CardNumber { get; }
    public string Name => "Card";
    public IReadOnlyList<decimal> Transactions => _transactions;

    public CardPayment(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Card number cannot be empty.", nameof(cardNumber));

        var digits = cardNumber.Replace(" ", string.Empty);
        if (digits.Length != 16 || !digits.All(char.IsDigit))
            throw new ArgumentException("Card number must contain exactly 16 digits.", nameof(cardNumber));

        CardNumber = digits;
    }

    public void Pay(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount must be greater than zero.");

        _transactions.Add(amount);
    }
}
