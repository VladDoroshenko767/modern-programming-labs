namespace OnlineStore.Domain.Payments;

public interface IPaymentMethod
{
    string Name { get; }
    void Pay(decimal amount);
}
