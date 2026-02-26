using Npgsql;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class  ProductService :IProduct
{
    private const string connectionString = "Host=localhost;Port=5433;Database=e_commerce;Productname=hacker;Password=200606";

    public void AddProduct(Product product)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(@"
            INSERT INTO products (category_id, name, description, price, quantity) 
            VALUES (@catId, @name, @desc, @price, @qty)", conn);
        cmd.Parameters.AddWithValue("catId", product.CategoryId);
        cmd.Parameters.AddWithValue("name", product.Name);
        cmd.Parameters.AddWithValue("desc", product.Description);
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("qty", product.Quantity);
        cmd.ExecuteNonQuery();
    }



    public List<Product> GetAllProducts()
    {
        var Products = new List<Product>();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM Products ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var use = new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Description = reader.GetString(reader.GetOrdinal("description")),
                Price = reader.GetDecimal(reader.GetOrdinal("price")),
                Quantity = reader.GetInt32(reader.GetOrdinal("quantity"))
            };
            Products.Add(use);
        }

        return Products;
    }

    public Product? GetProductById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM products where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Product
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                Description = reader.GetString(reader.GetOrdinal("description")),
                Price = reader.GetDecimal(reader.GetOrdinal("price")),
                Quantity = reader.GetInt32(reader.GetOrdinal("quantity"))
            };
        }

        return null;
    }

    public void UpdateProduct(Product product)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(@"
            UPDATE products 
            SET category_id = @catId, name = @name, description = @desc, 
                price = @price, quantity = @qty 
            WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", product.Id);
        cmd.Parameters.AddWithValue("catId", product.CategoryId);
        cmd.Parameters.AddWithValue("name", product.Name);
        cmd.Parameters.AddWithValue("desc", product.Description);
        cmd.Parameters.AddWithValue("price", product.Price);
        cmd.Parameters.AddWithValue("qty", product.Quantity);
    }
    public void DeleteProduct(int id)
    {

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
                    "Delete from products where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Delete :");
    }
}
