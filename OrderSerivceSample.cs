using System;
using System.Collections.Generic;
using System.Linq;

public class OrderService
{
    private readonly List<Order> _orders;

    public OrderService(List<Order> orders)
    {
        _orders = orders;
    }

    public Order GetOrderById(int orderId)
    {
        return _orders.FirstOrDefault(o => o.Id == orderId);
    }

    public decimal CalculateTotal(int orderId)
    {
        var order = GetOrderById(orderId);

        if (order == null)
        {
            return 0;
        }

        decimal total = 0;

        foreach (var item in order.Items)
        {
            total += item.Price * item.Quantity;
        }

        return total + 5;
    }

    public void UpdateOrderStatus(int orderId, string status)
    {
        var order = GetOrderById(orderId);

        if (order != null)
        {
            order.Status = status;
        }
    }

    public List<Order> GetPendingOrders()
    {
        return _orders
            .Where(o => o.Status == "Pending")
            .ToList();
    }

    public void AddOrder(Order order)
    {
        if (order != null)
        {
            _orders.Add(order);
        }
    }
}

public class Order
{
    public int Id { get; set; }
    public string Status { get; set; }
    public List<OrderItem> Items { get; set; }
}

public class OrderItem
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
