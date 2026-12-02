namespace OnlineStore.Domain.ValueObjects;

public record Address(string City, string Street, string Building, string PostalCode)
{
    public string City { get; } = Required(City, nameof(City));

    public string Street { get; } = Required(Street, nameof(Street));

    public string Building { get; } = Required(Building, nameof(Building));

    public string PostalCode { get; } = ValidatePostalCode(PostalCode);

    public override string ToString() => $"{City}, {Street} {Building}, {PostalCode}";

    private static string Required(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{name} cannot be empty.", name);

        return value.Trim();
    }

    private static string ValidatePostalCode(string value)
    {
        var postalCode = Required(value, nameof(PostalCode));
        if (postalCode.Length != 5 || !postalCode.All(char.IsDigit))
            throw new ArgumentException("Postal code must contain exactly 5 digits.", nameof(PostalCode));

        return postalCode;
    }
}
