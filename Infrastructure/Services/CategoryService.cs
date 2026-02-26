using Npgsql;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CategoryService : ICategory
{
    private const string connectionString = "Host=localhost;Port=5433;Database=e_commerce;Username=hacker;Password=200606";

    public void AddCategory(Category Category)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
                    "INSERT INTO categories (name,isActive) VALUES (@n,@isA)", conn);
        cmd.Parameters.AddWithValue("n", Category.Name);
        cmd.Parameters.AddWithValue("isA", Category.IsActive);
        cmd.ExecuteNonQuery();
    }

    public void DeleteCategory(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "DELETE FROM categories WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Delete :");
    }

    public List<Category> GetAllCategorys()
    {
        var categories = new List<Category>();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM categories ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var categorie = new Category
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("isActive"))
            };
            categories.Add(categorie);
        }
        return categories;
    }

    public Category? GetCategoryById(int id)
    {
        var categories = new List<Category>();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM categories ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Category
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Name = reader.GetString(reader.GetOrdinal("name")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("isActive"))
            };
        }
        return null;
    }

    public void UpdateCategory(Category Category)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(@"Update categories set name=@n, isActive=@isA WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", Category.Id);
        cmd.Parameters.AddWithValue("n", Category.Name);
        cmd.Parameters.AddWithValue("isA", Category.IsActive);
        cmd.ExecuteNonQuery();
    }
}
