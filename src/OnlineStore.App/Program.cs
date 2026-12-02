using OnlineStore.App.Data;
using OnlineStore.Domain.Discounts;
using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Extensions;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.Rules;
using OnlineStore.Domain.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 5: Delegates, Lambda, Events and Extensions (Online Store) ===\n");

Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

Console.WriteLine("--- Func<decimal, decimal>: discount policies for a 5000 UAH order ---");
var policies = new Dictionary<string, Func<decimal, decimal>>
{
    ["NoDiscount"] = DiscountPolicies.NoDiscount,
    ["10PercentDiscount"] = DiscountPolicies.TenPercentDiscount,
    ["20PercentDiscount"] = DiscountPolicies.TwentyPercentDiscount,
    ["Black Friday (-500 UAH)"] = total => total - 500m
};
foreach (var (name, policy) in policies)
    Console.WriteLine($"{name,-25} {policy(5000m),9:0.00} UAH");

var orderService = new OrderService(logger);
var notifications = new NotificationService(text => Console.WriteLine($"   {text}"));
var auditLog = new LoggingService(text => Console.WriteLine($"   {text}"));

orderService.OrderPaid += notifications.Handle;
orderService.OrderPaid += auditLog.Handle;

var products = StoreTestData.CreateProducts();
var customer = StoreTestData.CreateCustomers()[0];
var laptop = products[0];
var mouse = products[3];
var cable = products[5];
var card = new CardPayment("4111111111111111");
var transfer = new BankTransferPayment("UA213223130000026007233566001");

Console.WriteLine("\n--- Action<string> logger inside domain operations ---");
var firstOrder = new Order(customer);
orderService.AddItem(firstOrder, laptop, 1);
orderService.AddItem(firstOrder, mouse, 2);

Console.WriteLine("\n--- Event OrderPaid: two subscribers (NotificationService, LoggingService) ---");
orderService.PayOrder(firstOrder, card, DiscountPolicies.TenPercentDiscount);

var secondOrder = new Order(customer);
orderService.AddItem(secondOrder, cable, 3);
orderService.PayOrder(secondOrder, transfer, DiscountPolicies.NoDiscount);

Console.WriteLine($"\nNotifications sent: {notifications.Notifications.Count}, audit entries: {auditLog.Entries.Count}");

Console.WriteLine("\n--- A discount policy that returns an invalid amount is rejected, no event is raised ---");
var thirdOrder = new Order(customer);
orderService.AddItem(thirdOrder, mouse, 1);
Try(() => orderService.PayOrder(thirdOrder, card, total => 0m));
Console.WriteLine($"Order status: {thirdOrder.Status}, notifications: {notifications.Notifications.Count}");

Console.WriteLine("\n--- Unsubscribe with -= ---");
orderService.OrderPaid -= auditLog.Handle;
orderService.PayOrder(thirdOrder, card, DiscountPolicies.TwentyPercentDiscount);
Console.WriteLine($"Notifications sent: {notifications.Notifications.Count}, audit entries: {auditLog.Entries.Count} (audit no longer notified)");

Console.WriteLine("\n--- Lifecycle operations with logger ---");
orderService.ShipOrder(firstOrder);
orderService.DeliverOrder(firstOrder);
orderService.CancelOrder(new Order(customer));
Try(() => orderService.CancelOrder(firstOrder));

Console.WriteLine("\n--- Extension methods and extension block ---");
foreach (var order in new[] { firstOrder, secondOrder, thirdOrder })
{
    Console.WriteLine(order.GetSummary());
    Console.WriteLine($"   IsLargeOrder: {order.IsLargeOrder()}, total units (C# 14 extension property): {order.TotalUnits}, amount paid: {order.AmountPaid:0.00} UAH");
}

Console.WriteLine("\n--- Predicate<Order>: List.FindAll with the lab 4 test data ---");
var allOrders = StoreTestData.CreateOrders(products, StoreTestData.CreateCustomers()).ToList();
var largeOrders = allOrders.FindAll(OrderRules.LargeOrder);
Console.WriteLine($"Large orders (Total >= 5000): {largeOrders.Count} of {allOrders.Count}");
foreach (var order in largeOrders)
    Console.WriteLine($"   {order.GetSummary()}");
Console.WriteLine($"Same count via LINQ and extension method: {allOrders.Count(order => order.IsLargeOrder())}");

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
