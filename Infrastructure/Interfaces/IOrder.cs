using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IOrder
{
    void CreateOrder(Order order, List<OrderItem> items);
    void UpdateOrderStatus(int orderId, int status);
    void DeleteOrder(int id);
    Order? GetOrderById(int id);
    List<Order> GetAllOrders();
}