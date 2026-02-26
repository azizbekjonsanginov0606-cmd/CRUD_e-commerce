using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;

namespace Infrastructure.Service;

public class CourseService : ICourses
{
    private const string connectionString = "Host=localhost;Port=5433;Database=education_center;Username=hacker;Password=200606";

    public void AddCourse(Course course)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "INSERT INTO courses (title, price, duration_weeks, created_at) VALUES (@title, @price, @dur, NOW())", conn);
        cmd.Parameters.AddWithValue("title", course.Title);
        cmd.Parameters.AddWithValue("price", course.Price);
        cmd.Parameters.AddWithValue("dur", course.DurationWeeks);
        cmd.ExecuteNonQuery();
    }

    public void UpdateCourse(Course course)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "UPDATE courses SET title=@title, price=@price, duration_weeks=@dur WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", course.Id);
        cmd.Parameters.AddWithValue("title", course.Title);
        cmd.Parameters.AddWithValue("price", course.Price);
        cmd.Parameters.AddWithValue("dur", course.DurationWeeks);
        cmd.ExecuteNonQuery();
    }


    public List<Course> GetAllCourses()
    {
        var courses = new List<Course>();

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM courses ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            var course = new Course
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Title = reader.GetString(reader.GetOrdinal("title")),
                Price = reader.GetDecimal(reader.GetOrdinal("price")),
                DurationWeeks = reader.GetInt32(reader.GetOrdinal("duration_weeks"))
            };
            courses.Add(course);
        }

        return courses;
    }

    public Course? GetCourseById(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM courses WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Course
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Title = reader.GetString(reader.GetOrdinal("title")),
                Price = reader.GetDecimal(reader.GetOrdinal("price")),
                DurationWeeks = reader.GetInt32(reader.GetOrdinal("duration_weeks"))
            };
        }

        return null;
    }
    public void DeleteCourse(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand("DELETE FROM courses WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }
}