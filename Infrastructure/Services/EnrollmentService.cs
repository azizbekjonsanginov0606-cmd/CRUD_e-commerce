using Domain.Models;
using Infrastructure.Interfaces;
using Npgsql;
using System.Data;

namespace Infrastructure.Service;

public class EnrollmentService : IEnrollments
{
    private const string connectionString = "Host=localhost;Port=5433;Database=education_center;Username=hacker;Password=200606";

    public void EnrollStudent(int studentId, int courseId,bool ispaid)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "INSERT INTO enrollments (student_id, course_id, enrolled_at, is_paid) VALUES (@s, @c, NOW(), @b)", conn);
        cmd.Parameters.AddWithValue("s", studentId);
        cmd.Parameters.AddWithValue("c", courseId);
        cmd.Parameters.AddWithValue("b", ispaid);
        cmd.ExecuteNonQuery();
    }
    public List<Enrollment> GetAllEnrollments()
    {
        var enrollments = new List<Enrollment>();

        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("SELECT * FROM enrollments ORDER BY id", conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var enrollment = new Enrollment
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                StudentId = reader.GetInt32(reader.GetOrdinal("student_id")),
                CourseId = reader.GetInt32(reader.GetOrdinal("course_id")),
                EnrolledAt = reader.GetDateTime(reader.GetOrdinal("enrolled_at")),
                IsPaid = reader.GetBoolean(reader.GetOrdinal("is_paid"))
            };
            enrollments.Add(enrollment);
        }

        return enrollments;
    }

    public void DeleteEnrollment(int id)
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();

        var cmd = new NpgsqlCommand("DELETE FROM enrollments WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
    }

    // ------------------------------
    public DataTable GetMostExpensiveCourse()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            "SELECT * FROM courses WHERE price = (SELECT MAX(price) FROM courses)", conn);
        var dt = new DataTable();
        dt.Load(cmd.ExecuteReader());
        return dt;
    }

    public DataTable GetStudentCountPerCourse()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            @"SELECT c.title, COUNT(e.student_id) AS count
              FROM courses c
              LEFT JOIN enrollments e ON c.id = e.course_id
              GROUP BY c.id", conn);
        var dt = new DataTable();
        dt.Load(cmd.ExecuteReader());
        return dt;
    }

    public DataTable GetAveragePriceOfEnrolledCourses()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            @"SELECT AVG(c.price) AS avg
              FROM courses c
              JOIN enrollments e ON c.id = e.course_id", conn);
        var dt = new DataTable();
        dt.Load(cmd.ExecuteReader());
        return dt;
    }

    public DataTable GetStudentsWithoutCourses()
    {
        using var conn = new NpgsqlConnection(connectionString);
        conn.Open();
        var cmd = new NpgsqlCommand(
            @"SELECT s.*
              FROM students s
              LEFT JOIN enrollments e ON s.id = e.student_id
              WHERE e.id IS NULL", conn);
        var dt = new DataTable();
        dt.Load(cmd.ExecuteReader());
        return dt;
    }

}