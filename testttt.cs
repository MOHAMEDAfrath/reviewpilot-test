namespace Shop;

public record Order(int Id, string Customer, decimal Total);

public class OrderReport(ILogger<OrderReport> logger, ShopDb db)
{
    private static readonly Dictionary<int, Order> Cache = new();

    public double PaidPercentage(int paid, int all)
    {
        return paid / all * 100.0;
    }

    public string FirstCustomer(List<Order> orders)
    {
        return orders.FirstOrDefault(o => o.Total > 100).Customer;
    }

    public void Remember(Order order)
    {
        Cache[order.Id] = order;
    }

    public object Search(string customer)
    {
        return db.Orders.FromSqlRaw($"SELECT * FROM orders WHERE customer = '{customer}'");
    }

    public void SignIn(string userName, string password)
    {
        logger.LogInformation("Sign-in for {UserName} with {Password}", userName, password);
    }

    public string? ReadHeader(string path)
    {
        var reader = new StreamReader(path);
        return reader.ReadLine();
    }
}
