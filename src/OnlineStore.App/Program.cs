using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 2: Online Store (OOP) ===\n");

var customer = new Customer
{
    Name = "Olena Shevchenko",
    Email = "olena.shevchenko@example.com",
    Address = new Address("Kyiv", "Khreshchatyk", "22", "01001"),
    PhoneNumber = "+380501234567"
};
var laptop = new Product("Laptop", 28500m);
var mouse = new Product("Mouse", 650m);
var cable = new Product("USB Cable", 150m);

var firstOrder = new Order(customer);
firstOrder.AddItem(laptop, 1);
firstOrder.AddItem(mouse, 2);
firstOrder.AddItem(cable, 3);
Console.WriteLine($"Created: {firstOrder}");
foreach (var item in firstOrder.Items)
    Console.WriteLine($"   {item}");

firstOrder.RemoveItem(cable);
Console.WriteLine($"\nAfter removing the cable: {firstOrder}");

var secondOrder = new Order(customer);
secondOrder.AddItem(cable, 4);
secondOrder.AddItem(mouse, 1);
Console.WriteLine($"Created: {secondOrder}");

Console.WriteLine("\n--- Polymorphism: different payment methods ---");
IPaymentMethod[] methods =
[
    new CardPayment("4111111111111111"),
    new BankTransferPayment("UA213223130000026007233566001")
];
Order[] orders = [firstOrder, secondOrder];

for (var i = 0; i < orders.Length; i++)
{
    IPaymentMethod method = methods[i];
    orders[i].Pay(method);
    Console.WriteLine($"{method.Name,-13} -> {orders[i]}");
}

Console.WriteLine("\n--- Business rules ---");
Try(() => firstOrder.Pay(methods[0]));

var thirdOrder = new Order(customer);
thirdOrder.AddItem(mouse, 1);
thirdOrder.Cancel();
Try(() => thirdOrder.Pay(methods[1]));
Try(() => firstOrder.AddItem(cable, 1));
Try(() => thirdOrder.AddItem(cable, -1));

IReadOnlyCollection<OrderItem> readOnlyItems = firstOrder.Items;
Console.WriteLine($"\nItems are exposed as IReadOnlyCollection: {readOnlyItems.Count} items can be read, but there is no Add or Remove.");

static void Try(Action action)
{
    try
    {
        action();
        Console.WriteLine("Unexpected: operation was allowed.");
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
    {
        Console.WriteLine($"Rejected: {ex.Message}");
    }
}
