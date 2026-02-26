using Npgsql;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class AnalyticsService : IAnalyticsService
{
    private const string connectionString = "Host=localhost;Port=5433;Database=e_commerce;Username=hacker;Password=200606";

    public void GetTop5Products()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        var cmd = new NpgsqlCommand(@"
            SELECT 
                p.id as product_id,
                p.name,
                COALESCE(SUM(oi.quantity), 0) as total_sold
            FROM products p
            JOIN orderItems oi ON p.id = oi.product_id
            JOIN orders o ON oi.order_id = o.id
            WHERE o.status = 2  -- delivered only
            GROUP BY p.id, p.name
            ORDER BY total_sold DESC
            LIMIT 5", conn);

        Console.WriteLine("\n=== ТОП-5 ПРОДАВАЕМЫХ ТОВАРОВ ===");
        Console.WriteLine($"{"ID",-5} {"Название",-20} {"Продано",-10}");
        Console.WriteLine(new string('-', 40));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0),-5} {reader.GetString(1),-20} {reader.GetInt64(2),-10}");
        }
    }

    public void GetTotalRevenue()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        var cmd = new NpgsqlCommand(@"
            SELECT COALESCE(SUM(total_amount), 0) as total_revenue
            FROM orders
            WHERE status = 2", conn);

        var result = cmd.ExecuteScalar();
        Console.WriteLine($"\n=== ОБЩАЯ ВЫРУЧКА МАГАЗИНА ===");
        Console.WriteLine($"Всего: {Convert.ToDecimal(result):C}");
    }

    public void GetTopUsers()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        var cmd = new NpgsqlCommand(@"
            SELECT 
                u.id as user_id,
                u.fullname,
                COUNT(o.id) as orders_count
            FROM users u
            LEFT JOIN orders o ON u.id = o.user_id
            GROUP BY u.id, u.fullname
            ORDER BY orders_count DESC
            LIMIT 10", conn);

        Console.WriteLine("\n=== ТОП ПОЛЬЗОВАТЕЛЕЙ ПО КОЛИЧЕСТВУ ЗАКАЗОВ ===");
        Console.WriteLine($"{"ID",-5} {"ФИО",-25} {"Заказов",-10}");
        Console.WriteLine(new string('-', 45));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0),-5} {reader.GetString(1),-25} {reader.GetInt64(2),-10}");
        }
    }

    public void GetTopCategories()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        var cmd = new NpgsqlCommand(@"
            SELECT 
                c.id as category_id,
                c.name,
                COALESCE(SUM(oi.amount), 0) as revenue
            FROM categories c
            JOIN products p ON c.id = p.category_id
            JOIN orderItems oi ON p.id = oi.product_id
            JOIN orders o ON oi.order_id = o.id
            WHERE o.status = 2
            GROUP BY c.id, c.name
            ORDER BY revenue DESC", conn);

        Console.WriteLine("\n=== КАТЕГОРИИ ПО ДОХОДУ ===");
        Console.WriteLine($"{"ID",-5} {"Название",-20} {"Доход",-15}");
        Console.WriteLine(new string('-', 45));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0),-5} {reader.GetString(1),-20} {reader.GetDecimal(2),-15:C}");
        }
    }

    public void GetLowStockProducts()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        
        var cmd = new NpgsqlCommand(@"
            SELECT 
                id as product_id,
                name,
                quantity
            FROM products
            WHERE quantity <= 5
            ORDER BY quantity ASC", conn);

        Console.WriteLine("\n=== ТОВАРЫ С КРИТИЧЕСКИМ ОСТАТКОМ (<= 5) ===");
        Console.WriteLine($"{"ID",-5} {"Название",-25} {"Остаток",-10}");
        Console.WriteLine(new string('-', 45));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"{reader.GetInt32(0),-5} {reader.GetString(1),-25} {reader.GetInt32(2),-10}");
        }
    }
}