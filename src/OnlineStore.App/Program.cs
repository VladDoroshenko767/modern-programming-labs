using OnlineStore.App.Data;
using OnlineStore.App.Input;
using OnlineStore.Domain.Discounts;
using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Exceptions;
using OnlineStore.Domain.Extensions;
using OnlineStore.Domain.Payments;
using OnlineStore.Domain.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 6: Validation and Exceptions (Online Store) ===\n");

Action<string> logger = message => Console.WriteLine($"   [{DateTime.Now:HH:mm:ss}] {message}");

var orderService = new OrderService(logger);
var orderPaidCount = 0;
orderService.OrderPaid += (_, _) => orderPaidCount++;

var products = StoreTestData.CreateProducts();
var customer = StoreTestData.CreateCustomers()[0];
var mouse = products[3];
var cable = products[5];
var card = new CardPayment("4111111111111111");

var order = new Order(customer);

Console.WriteLine("--- Scripted operations: valid and invalid ---\n");

Execute(order, "AddItem(Mouse, quantity = 1)  [valid]",
    () => orderService.AddItem(order, mouse, 1));

Execute(order, "AddItem(USB Cable, quantity = 2)  [valid]",
    () => orderService.AddItem(order, cable, 2));

Execute(order, "AddItem(Mouse, quantity = -2)  [negative quantity]",
    () => orderService.AddItem(order, mouse, -2));

Execute(order, "Create Product with an empty name  [empty value]",
    () => _ = new Product("   ", 100m));

Execute(order, "Create Product(\"Cable\", price = 0)  [price must be positive]",
    () => _ = new Product("Cable", 0m));

Execute(order, "Create CardPayment(\"1234\")  [invalid card number]",
    () => _ = new CardPayment("1234"));

Execute(order, "PayOrder(card, 10% discount)  [valid]",
    () => orderService.PayOrder(order, card, DiscountPolicies.TenPercentDiscount));

Execute(order, "PayOrder(card)  [repeated payment]",
    () => orderService.PayOrder(order, card, DiscountPolicies.NoDiscount));

Execute(order, "AddItem(Mouse, quantity = 1)  [changing a paid order]",
    () => orderService.AddItem(order, mouse, 1));

var cancelledOrder = new Order(customer);
cancelledOrder.AddItem(mouse, 1);

Execute(cancelledOrder, "CancelOrder()  [valid]",
    () => orderService.CancelOrder(cancelledOrder));

Execute(cancelledOrder, "PayOrder(card)  [paying a cancelled order]",
    () => orderService.PayOrder(cancelledOrder, card, DiscountPolicies.NoDiscount));

var emptyOrder = new Order(customer);

Execute(emptyOrder, "PayOrder(card)  [paying an empty order]",
    () => orderService.PayOrder(emptyOrder, card, DiscountPolicies.NoDiscount));

Console.WriteLine("--- TryParse: parsing text input without exceptions ---\n");
(string? Product, string? Quantity)[] inputs = [("2", "3"), ("abc", "3"), ("2", ""), ("2", "-1"), ("99", "1"), ("1", "2.5")];
foreach (var (productText, quantityText) in inputs)
{
    var productOk = InputParser.TryParseProductNumber(productText, products.Count, out var productIndex, out var productError);
    var quantityOk = InputParser.TryParseQuantity(quantityText, out var quantity, out var quantityError);

    var result = (productOk, quantityOk) switch
    {
        (true, true) => $"OK: {products[productIndex].Name} x{quantity}",
        (false, _) => $"Error: {productError}",
        _ => $"Error: {quantityError}"
    };
    Console.WriteLine($"Input product='{productText}', quantity='{quantityText}' -> {result}");
}

Console.WriteLine("\n--- Price input with TryParse ---\n");
foreach (var priceText in new[] { "199.90", "199,90", "abc", "-5" })
{
    var ok = InputParser.TryParsePrice(priceText, out var price, out var priceError);
    Console.WriteLine($"Input '{priceText}' -> {(ok ? $"OK: {price:0.00} UAH" : $"Error: {priceError}")}");
}

Console.WriteLine("\n--- Interactive cart (press Enter on an empty product number to exit) ---\n");
for (var i = 0; i < 5; i++)
    Console.WriteLine($"   {i + 1}. {products[i]}");
Console.WriteLine();

var cart = new Order(customer);
while (true)
{
    Console.Write("Product number: ");
    var productInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(productInput))
        break;

    Console.Write("Quantity: ");
    var quantityInput = Console.ReadLine();

    if (!InputParser.TryParseProductNumber(productInput, 5, out var productIndex, out var productError))
    {
        Console.WriteLine($"Input error: {productError}\n");
        continue;
    }

    if (!InputParser.TryParseQuantity(quantityInput, out var quantity, out var quantityError))
    {
        Console.WriteLine($"Input error: {quantityError}\n");
        continue;
    }

    Execute(cart, $"AddItem({products[productIndex].Name}, quantity = {quantity})",
        () => orderService.AddItem(cart, products[productIndex], quantity));
}

Console.WriteLine($"Cart: {cart.GetSummary()}");
Console.WriteLine("Goodbye.");

void Execute(Order target, string operation, Action action)
{
    Console.WriteLine($"Operation: {operation}");
    var paidBefore = orderPaidCount;

    try
    {
        action();
        Console.WriteLine("Result: success");
    }
    catch (DomainRuleViolationException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}, rule {ex.RuleName}): {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
    }
    finally
    {
        Console.WriteLine($"Order status: {target.Status}");
        Console.WriteLine($"Order items count: {target.Items.Count}");
        Console.WriteLine($"OrderPaid raised: {orderPaidCount - paidBefore} time(s)\n");
    }
}
