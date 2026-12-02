namespace OnlineStore.Domain.Entities;

public class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; }
    public decimal Total => Product.Price * Quantity;

    public OrderItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        Product = product;
        Quantity = quantity;
    }

    public override string ToString() => $"{Product.Name} x{Quantity} = {Total:0.00} UAH";
}
