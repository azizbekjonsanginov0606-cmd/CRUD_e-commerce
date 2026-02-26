using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;
using System.Data;

namespace Infrastructure.Service;

public class StudentService : IStudents
{
    private const string connectionString = "Host=localhost;Port=5433;Database=education_center;Username=hacker;Password=200606";

    public void AddStudent(Student student)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "INSERT INTO students (full_name, email, birth_date, created_at) VALUES (@name, @mail, @birth, NOW())", conn);
        cmd.Parameters.AddWithValue("name", student.FullName);
        cmd.Parameters.AddWithValue("mail", student.Email);
        cmd.Parameters.AddWithValue("birth", student.BirthDate);
        cmd.ExecuteNonQuery();
    }

        public List<Student> GetAllStudents()
    {
        var students = new List<Student>();

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM students ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            var student = new Student
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                FullName = reader.GetString(reader.GetOrdinal("full_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                BirthDate = reader.GetDateTime(reader.GetOrdinal("birth_date"))
            };
            students.Add(student);
        }

        return students;
    }

    public Student? GetStudentById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM students WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Student
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                FullName = reader.GetString(reader.GetOrdinal("full_name")),
                Email = reader.GetString(reader.GetOrdinal("email")),
                BirthDate = reader.GetDateTime(reader.GetOrdinal("birth_date"))
            };
        }

        return null;
    }
    public void UpdateStudent(Student student)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "UPDATE students SET full_name=@name, email=@mail, birth_date=@birth WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", student.Id);
        cmd.Parameters.AddWithValue("name", student.FullName);
        cmd.Parameters.AddWithValue("mail", student.Email);
        cmd.Parameters.AddWithValue("birth", student.BirthDate);
        cmd.ExecuteNonQuery();
    }

    public void DeleteStudent(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("DELETE FROM students WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }
}