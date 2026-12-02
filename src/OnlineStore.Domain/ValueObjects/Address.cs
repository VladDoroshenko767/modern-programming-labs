namespace OnlineStore.Domain.ValueObjects;

public record Address(string City, string Street, string Building, string PostalCode)
{
    public override string ToString() => $"{City}, {Street} {Building}, {PostalCode}";
}
