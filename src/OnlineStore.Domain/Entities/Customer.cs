using OnlineStore.Domain.ValueObjects;

namespace OnlineStore.Domain.Entities;

public class Customer
{
    private string _name = string.Empty;
    private string _email = string.Empty;
    private Address _address = null!;

    public CustomerId Id { get; } = CustomerId.New();

    public required string Name
    {
        get => _name;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Customer name cannot be empty.", nameof(value));

            _name = value.Trim();
        }
    }

    public required string Email
    {
        get => _email;
        init
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Customer email is not valid.", nameof(value));

            _email = value.Trim();
        }
    }

    public required Address Address
    {
        get => _address;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            _address = value;
        }
    }

    public string? PhoneNumber { get; init; }

    public override string ToString() => $"{Name} <{Email}>";
}
