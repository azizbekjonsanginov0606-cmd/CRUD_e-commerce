using Npgsql;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class OrderService : IOrder
{
    private const string connectionString = "Host=localhost;Port=5433;Database=e_commerce;Username=hacker;Password=200606";

    public void CreateOrder(Order order, List<OrderItem> items)
    {
        if (items == null || items.Count == 0)
            throw new Exception("Фармоиш бе маҳсулот эҷод карда намешавад!");
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        using var transaction = conn.BeginTransaction();

        try
        {
            var checkCmd = new NpgsqlCommand("SELECT COUNT(*) FROM users WHERE id = @userId", conn, transaction);
            checkCmd.Parameters.AddWithValue("userId", order.UserId);
            if ((long)checkCmd.ExecuteScalar()! == 0)
                throw new Exception("Истифодабаранда ёфт нашуд!");
            decimal totalAmount = 0;
            foreach (var item in items)
            {
                var productCmd = new NpgsqlCommand("SELECT price, quantity FROM products WHERE id = @prodId FOR UPDATE", conn, transaction);
                productCmd.Parameters.AddWithValue("prodId", item.ProductId);

                using var reader = productCmd.ExecuteReader();
                if (!reader.Read())
                    throw new Exception($"Товар с ID {item.ProductId} ёфт нашуд!");

                var price = reader.GetDecimal(0);
                var stockQty = reader.GetInt32(1);
                reader.Close();

                if (stockQty < item.Quantity)
                    throw new Exception($"Маҳсулоти {item.ProductId} дар анбор кофӣ нест! Дастрас: {stockQty}, талабшаванда: {item.Quantity}");
                item.Amount = price * item.Quantity;
                totalAmount += item.Amount;
            }

            var orderCmd = new NpgsqlCommand(@"
                INSERT INTO orders (user_id, total_amount, status, created_at) 
                VALUES (@userId, @total, @status, @createdAt) 
                RETURNING id", conn, transaction);
            orderCmd.Parameters.AddWithValue("userId", order.UserId);
            orderCmd.Parameters.AddWithValue("total", totalAmount);
            orderCmd.Parameters.AddWithValue("status", (int)OrderStatus.Pending);
            orderCmd.Parameters.AddWithValue("createdAt", DateTime.Now);

            var orderId = (int)orderCmd.ExecuteScalar()!;

            foreach (var item in items)
            {
                var itemCmd = new NpgsqlCommand(@"
                    INSERT INTO orderItems (product_id, order_id, quantity, amount) 
                    VALUES (@prodId, @orderId, @qty, @amount)", conn, transaction);
                itemCmd.Parameters.AddWithValue("prodId", item.ProductId);
                itemCmd.Parameters.AddWithValue("orderId", orderId);
                itemCmd.Parameters.AddWithValue("qty", item.Quantity);
                itemCmd.Parameters.AddWithValue("amount", item.Amount);
                itemCmd.ExecuteNonQuery();

                var updateStockCmd = new NpgsqlCommand(@"
                    UPDATE products SET quantity = quantity - @qty WHERE id = @prodId", conn, transaction);
                updateStockCmd.Parameters.AddWithValue("qty", item.Quantity);
                updateStockCmd.Parameters.AddWithValue("prodId", item.ProductId);
                updateStockCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            Console.WriteLine($"Фармоиш #{orderId} бо муваффақият эҷод шуд! Маблағ: {totalAmount:C}");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            throw new Exception($"Хатогӣ ҳангоми эҷоди фармоиш: {ex.Message}");
        }
    }

    public void UpdateOrderStatus(int orderId, int status)
    {
        if (status < 0 || status > 2)
            throw new Exception("Ҳолати фармоиш нодуруст аст!");
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        DateTime? deliveredAt = null;
        if (status == 2) // Delivered
            deliveredAt = DateTime.Now;

        var cmd = new NpgsqlCommand(@"
            UPDATE orders 
            SET status = @status, delivered_at = @deliveredAt 
            WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", orderId);
        cmd.Parameters.AddWithValue("status", status);
        cmd.Parameters.AddWithValue("deliveredAt", deliveredAt ?? (object)DBNull.Value);

        if (cmd.ExecuteNonQuery() == 0)
            throw new Exception("Заказ ёфт нашуд!");

        Console.WriteLine("обновит заказ!");
    }

    public void DeleteOrder(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        using var transaction = conn.BeginTransaction();

        try
        {
            var itemsCmd = new NpgsqlCommand("SELECT product_id, quantity FROM orderItems WHERE order_id = @id", conn, transaction);
            itemsCmd.Parameters.AddWithValue("id", id);

            using var reader = itemsCmd.ExecuteReader();
            var itemsToRestore = new List<(int productId, int qty)>();
            while (reader.Read())
            {
                itemsToRestore.Add((reader.GetInt32(0), reader.GetInt32(1)));
            }
            reader.Close();

            foreach (var (productId, qty) in itemsToRestore)
            {
                var restoreCmd = new NpgsqlCommand(@"
                    UPDATE products SET quantity = quantity + @qty WHERE id = @prodId", conn, transaction);
                restoreCmd.Parameters.AddWithValue("qty", qty);
                restoreCmd.Parameters.AddWithValue("prodId", productId);
                restoreCmd.ExecuteNonQuery();
            }

            var deleteItemsCmd = new NpgsqlCommand("DELETE FROM orderItems WHERE order_id = @id", conn, transaction);
            deleteItemsCmd.Parameters.AddWithValue("id", id);
            deleteItemsCmd.ExecuteNonQuery();

            var deleteOrderCmd = new NpgsqlCommand("DELETE FROM orders WHERE id = @id", conn, transaction);
            deleteOrderCmd.Parameters.AddWithValue("id", id);

            if (deleteOrderCmd.ExecuteNonQuery() == 0)
                throw new Exception("!");

            transaction.Commit();
            Console.WriteLine("Фармоиш нест карда шуд, маҳсулот ба анбор баргардонида шуд!");
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public Order? GetOrderById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM orders WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Order
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("total_amount")),
                Status = (OrderStatus)reader.GetInt32(reader.GetOrdinal("status")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                DeliveredAt = reader.IsDBNull(reader.GetOrdinal("delivered_at"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("delivered_at"))
            };
        }
        return null;
    }

    public List<Order> GetAllOrders()
    {
        var orders = new List<Order>();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM orders ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("total_amount")),
                Status = (OrderStatus)reader.GetInt32(reader.GetOrdinal("status")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                DeliveredAt = reader.IsDBNull(reader.GetOrdinal("delivered_at"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("delivered_at"))
            });
        }
        return orders;
    }
}