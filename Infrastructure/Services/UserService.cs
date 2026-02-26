using Npgsql;
using Domain.Models;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class UserService : IUser
{
    private const string connectionString = "Host=localhost;Port=5433;Database=e_commerce;Username=hacker;Password=200606";

    public void AddUser(User user)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
                    "INSERT INTO users (fullname,email,phone,address) VALUES (@fulln,@e,@ph,@addr)", conn);
        cmd.Parameters.AddWithValue("fulln", user.FullName);
        cmd.Parameters.AddWithValue("e", user.Email);
        cmd.Parameters.AddWithValue("@ph", user.Phone);
        cmd.Parameters.AddWithValue("@addr", user.Address);
        cmd.ExecuteNonQuery();
    }



    public List<User> GetAllUsers()
    {
        var users = new List<User>();
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM users ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var use = new User
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                FullName = reader.GetString(reader.GetOrdinal("fullname")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                Phone = reader.GetString(reader.GetOrdinal("phone")),
                Address = reader.GetString(reader.GetOrdinal("address"))
            };
            users.Add(use);
        }

        return users;
    }

    public User? GetUserById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("SELECT * FROM users where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                FullName = reader.GetString(reader.GetOrdinal("fullname")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                Phone = reader.GetString(reader.GetOrdinal("phone")),
                Address = reader.GetString(reader.GetOrdinal("address"))
            };
        }

        return null;
    }

    public void UpdateUser(User user)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(@"Update users set fullname=@fulln,email=@e,phone=@ph,address=@addr WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", user.Id);
        cmd.Parameters.AddWithValue("fulln", user.FullName);
        cmd.Parameters.AddWithValue("e", user.Email);
        cmd.Parameters.AddWithValue("ph", user.Phone);
        cmd.Parameters.AddWithValue("addr", user.Address);
        cmd.ExecuteNonQuery();
    }
    public void DeleteUser(int id)
    {

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
                    "Delete from users where id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Delete :");
    }
}
