namespace Domain.Models;

public class Order
{
    public int Id { get;set; }

    public int UserId { get;set; }
    public User? User { get;set; }
    public decimal TotalAmount { get;set; }
    public OrderStatus Status { get;set; }
    public DateTime CreatedAt { get;set; }
    public DateTime? DeliveredAt { get;set; }
}
