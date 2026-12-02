namespace OnlineStore.Domain.Entities;

public class Customer
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Email { get; }

    public Customer(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Customer email is not valid.", nameof(email));

        Name = name.Trim();
        Email = email.Trim();
    }

    public override string ToString() => $"{Name} <{Email}>";
}
