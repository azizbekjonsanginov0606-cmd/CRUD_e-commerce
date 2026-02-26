using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IOrderItem
{
    void AddOrderItem(OrderItem orderItem);
    List<OrderItem> GetAllOrderItems();
    OrderItem GetOrderItemById(int id);
    void UpdateOrderItem(OrderItem orderItem);
    void DeleteOrderItem(int id);
}
