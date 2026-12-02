using OnlineStore.App.Data;
using OnlineStore.Domain.Entities;
using OnlineStore.Domain.Repositories;
using OnlineStore.Domain.Statistics;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Lab 4: Collections, Generics and LINQ (Online Store) ===\n");

var products = new InMemoryRepository<Product>();
foreach (var product in StoreTestData.CreateProducts())
    products.Add(product);

var customers = new InMemoryRepository<Customer>();
foreach (var customer in StoreTestData.CreateCustomers())
    customers.Add(customer);

var orders = new InMemoryRepository<Order>();
foreach (var order in StoreTestData.CreateOrders(products.GetAll().ToList(), customers.GetAll().ToList()))
    orders.Add(order);

Console.WriteLine($"Products in repository: {products.Count}");
Console.WriteLine($"Customers in repository: {customers.Count}");
Console.WriteLine($"Orders in repository: {orders.Count}");

var all = orders.GetAll();

Console.WriteLine("\n1. Orders with Total > 1000 (Where):");
foreach (var order in OrderStatistics.GetOrdersAbove(all, 1000m))
    Console.WriteLine($"   {Describe(order)}");

Console.WriteLine("\n2. Top 5 most expensive orders (OrderByDescending + Take):");
foreach (var order in OrderStatistics.GetTopByTotal(all, 5))
    Console.WriteLine($"   {Describe(order)}");

Console.WriteLine($"\n3. Total sales of paid, shipped and delivered orders (Sum): {OrderStatistics.GetTotalSales(all):0.00} UAH");

Console.WriteLine($"\n4. Average order value of the same orders (Average): {OrderStatistics.GetAverageOrderValue(all):0.00} UAH");

Console.WriteLine("\n5. Orders count per customer (GroupBy):");
foreach (var item in OrderStatistics.GetOrdersCountByCustomer(all))
    Console.WriteLine($"   {item.CustomerName,-18} {item.OrdersCount,3}");

var productsInOrders = OrderStatistics.GetProductsInOrders(all);
Console.WriteLine($"\n6. Products used in all orders (SelectMany): {productsInOrders.Count}");
Console.WriteLine($"   {string.Join(", ", productsInOrders.Select(p => p.Name))}");

Console.WriteLine("\n7. Top 3 products by sold quantity:");
foreach (var item in OrderStatistics.GetTopProductsByQuantity(all, 3))
    Console.WriteLine($"   {item.ProductName,-12} {item.UnitsSold,4} units");

Console.WriteLine("\n8. Customers who spent more than 5000 UAH:");
foreach (var item in OrderStatistics.GetCustomersWhoSpentMoreThan(all, 5000m))
    Console.WriteLine($"   {item.CustomerName,-18} {item.TotalSpent,10:0.00} UAH");

Console.WriteLine($"\n9. Is there an order above 10000 UAH? (Any): {OrderStatistics.HasOrderAbove(all, 10000m)}");
Console.WriteLine($"   Do all orders have items? (All): {OrderStatistics.AllOrdersHaveItems(all)}");

Console.WriteLine("\n10. Dictionary CustomerId -> total spent (ToDictionary):");
var spentByCustomer = OrderStatistics.GetTotalSpentByCustomer(all);
foreach (var (customerId, total) in spentByCustomer.OrderByDescending(pair => pair.Value))
{
    var name = customers.GetAll().First(c => c.Id == customerId).Name;
    Console.WriteLine($"   [{customerId}] {name,-18} = {total,10:0.00} UAH");
}

Console.WriteLine("\n--- Repository.Remove ---");
var created = all.First(o => o.Status == OrderStatus.Created);
Console.WriteLine($"Before: {orders.Count} orders");
Console.WriteLine($"Removed order #{created.Number} ({created.Status}): {orders.Remove(created)}");
Console.WriteLine($"After: {orders.Count} orders");

Console.WriteLine("\n--- Deferred execution ---");
var cancelledOrders = orders.GetAll().Where(o => o.Status == OrderStatus.Cancelled);
Console.WriteLine($"Cancelled orders when the query was created: {cancelledOrders.Count()}");
var extra = new Order(customers.GetAll().First());
extra.AddItem(products.GetAll().First(), 1);
extra.Cancel();
orders.Add(extra);
Console.WriteLine($"Cancelled orders after adding one more: {cancelledOrders.Count()}");

static string Describe(Order order) =>
    $"#{order.Number,-3} {order.Customer.Name,-18} | {order.Status,-9} | {order.Items.Count} item(s) | {order.Total,9:0.00} UAH";
