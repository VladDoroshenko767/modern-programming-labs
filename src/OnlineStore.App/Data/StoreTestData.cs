using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.ValueObjects;

namespace OnlineStore.App.Data;

public static class StoreTestData
{
    public static IReadOnlyList<Product> CreateProducts() =>
    [
        new Product("Laptop", 28500m),
        new Product("Smartphone", 17200m),
        new Product("Headphones", 2400m),
        new Product("Mouse", 650m),
        new Product("Keyboard", 1800m),
        new Product("USB Cable", 150m),
        new Product("Monitor", 6900m),
        new Product("Backpack", 1250m),
        new Product("Notebook", 85m),
        new Product("Pen Set", 240m)
    ];

    public static IReadOnlyList<Customer> CreateCustomers() =>
    [
        new Customer { Name = "Olena Shevchenko", Email = "olena.shevchenko@example.com", Address = new Address("Kyiv", "Khreshchatyk", "22", "01001"), PhoneNumber = "+380501110001" },
        new Customer { Name = "Dmytro Kovalenko", Email = "dmytro.kovalenko@example.com", Address = new Address("Lviv", "Svobody Avenue", "7", "79000") },
        new Customer { Name = "Iryna Bondar", Email = "iryna.bondar@example.com", Address = new Address("Odesa", "Derybasivska", "14", "65026"), PhoneNumber = "+380501110003" },
        new Customer { Name = "Andrii Melnyk", Email = "andrii.melnyk@example.com", Address = new Address("Kharkiv", "Sumska", "31", "61002") },
        new Customer { Name = "Maria Tkachenko", Email = "maria.tkachenko@example.com", Address = new Address("Dnipro", "Yavornytskoho", "5", "49000"), PhoneNumber = "+380501110005" },
        new Customer { Name = "Oleh Savchenko", Email = "oleh.savchenko@example.com", Address = new Address("Zaporizhzhia", "Sobornyi", "90", "69001") }
    ];

    public static IReadOnlyList<Order> CreateOrders(IReadOnlyList<Product> products, IReadOnlyList<Customer> customers)
    {
        (int Customer, (int Product, int Quantity)[] Items, OrderStatus Status)[] seeds =
        [
            (0, [(5, 2), (8, 3)], OrderStatus.Delivered),
            (0, [(0, 1)], OrderStatus.Paid),
            (1, [(2, 1), (3, 1)], OrderStatus.Shipped),
            (1, [(4, 1)], OrderStatus.Delivered),
            (2, [(1, 1)], OrderStatus.Delivered),
            (2, [(9, 2)], OrderStatus.Created),
            (3, [(6, 1), (3, 2)], OrderStatus.Paid),
            (3, [(7, 1)], OrderStatus.Cancelled),
            (4, [(5, 5)], OrderStatus.Delivered),
            (4, [(2, 2)], OrderStatus.Paid),
            (5, [(8, 10)], OrderStatus.Delivered),
            (5, [(0, 1), (2, 1)], OrderStatus.Shipped),
            (0, [(3, 1)], OrderStatus.Delivered),
            (1, [(6, 2)], OrderStatus.Paid),
            (2, [(4, 2), (9, 1)], OrderStatus.Cancelled),
            (3, [(1, 1), (2, 1)], OrderStatus.Delivered),
            (4, [(7, 2)], OrderStatus.Created),
            (5, [(9, 5)], OrderStatus.Delivered),
            (0, [(6, 1)], OrderStatus.Shipped),
            (3, [(5, 3), (8, 4)], OrderStatus.Delivered)
        ];

        var card = new CardPayment("4111111111111111");
        var transfer = new BankTransferPayment("UA213223130000026007233566001");

        return seeds
            .Select((seed, index) => Build(
                customers[seed.Customer],
                seed.Items.Select(item => (products[item.Product], item.Quantity)),
                seed.Status,
                index % 2 == 0 ? card : transfer))
            .ToList();
    }

    private static Order Build(Customer customer, IEnumerable<(Product Product, int Quantity)> items, OrderStatus finalStatus, IPaymentMethod payment)
    {
        var order = new Order(customer);
        foreach (var (product, quantity) in items)
            order.AddItem(product, quantity);

        switch (finalStatus)
        {
            case OrderStatus.Cancelled:
                order.Cancel();
                break;
            case OrderStatus.Paid:
                order.Pay(payment);
                break;
            case OrderStatus.Shipped:
                order.Pay(payment);
                order.Ship();
                break;
            case OrderStatus.Delivered:
                order.Pay(payment);
                order.Ship();
                order.Deliver();
                break;
        }

        return order;
    }
}
