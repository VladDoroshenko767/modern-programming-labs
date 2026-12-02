using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.ValueObjects;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 3: Modern C# (Online Store) ===\n");

var customer = new Customer
{
    Name = "Olena Shevchenko",
    Email = "olena.shevchenko@example.com",
    Address = new Address("Kyiv", "Khreshchatyk", "22", "01001"),
    PhoneNumber = "+380501234567"
};
var customerWithoutPhone = new Customer
{
    Name = "Dmytro Kovalenko",
    Email = "dmytro.kovalenko@example.com",
    Address = new Address("Lviv", "Svobody Avenue", "7", "79000")
};

Console.WriteLine("--- Customers: required, init, nullable PhoneNumber ---");
foreach (var c in new[] { customer, customerWithoutPhone })
{
    Console.WriteLine($"{c} | {c.Address}");
    Console.WriteLine($"   Phone: {c.PhoneNumber ?? "(not provided)"}");
}

Console.WriteLine("\n--- Records: value equality ---");
var addressA = new Address("Kyiv", "Khreshchatyk", "22", "01001");
var addressB = new Address("Kyiv", "Khreshchatyk", "22", "01001");
Console.WriteLine($"Address == Address: {addressA == addressB}, same object: {ReferenceEquals(addressA, addressB)}");
Console.WriteLine($"Customer addresses equal: {customer.Address == customerWithoutPhone.Address}");

var cable = new Product("USB Cable", 150m);
var mouse = new Product("Mouse", 650m);
var headphones = new Product("Headphones", 2400m);
var laptop = new Product("Laptop", 28500m);
var card = new CardPayment("4111111111111111");

Console.WriteLine("\n--- Order category: relational patterns ---");
(string Name, Product Product, int Quantity)[] samples =
[
    ("one cable", cable, 1),
    ("two mice", mouse, 2),
    ("one laptop", laptop, 1)
];
foreach (var (name, product, quantity) in samples)
{
    var order = new Order(customer);
    order.AddItem(product, quantity);
    Console.WriteLine($"{name,-10} total {order.Total,9:0.00} UAH -> {order.GetOrderCategory()}");
}

Console.WriteLine("\n--- Status lifecycle: switch expression ---");
var lifecycle = new Order(customer);
lifecycle.AddItem(headphones, 1);
PrintStatus(lifecycle);
lifecycle.Pay(card);
PrintStatus(lifecycle);
lifecycle.Ship();
PrintStatus(lifecycle);
lifecycle.Deliver();
PrintStatus(lifecycle);

var cancelled = new Order(customer);
cancelled.AddItem(mouse, 1);
cancelled.Cancel();
PrintStatus(cancelled);

Console.WriteLine("\n--- Delivery option: property pattern (Paid + Total >= 2000) ---");
var big = new Order(customer);
big.AddItem(headphones, 1);
var small = new Order(customer);
small.AddItem(mouse, 1);
Console.WriteLine($"Unpaid, 2400 UAH   -> {big.GetDeliveryDescription()}");
big.Pay(card);
small.Pay(card);
Console.WriteLine($"Paid,   2400 UAH   -> {big.GetDeliveryDescription()} (HasFreeDelivery: {big.HasFreeDelivery})");
Console.WriteLine($"Paid,    650 UAH   -> {small.GetDeliveryDescription()} (HasFreeDelivery: {small.HasFreeDelivery})");
big.Ship();
Console.WriteLine($"Shipped            -> {big.GetDeliveryDescription()}");
Console.WriteLine($"Cancelled          -> {cancelled.GetDeliveryDescription()}");

Console.WriteLine("\n--- Rules ---");
Try(() => big.Cancel());
Try(() => cancelled.Ship());
Try(() => lifecycle.Pay(card));

static void PrintStatus(Order order) =>
    Console.WriteLine($"{order.Status,-9} -> {order.GetStatusDescription()}");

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
