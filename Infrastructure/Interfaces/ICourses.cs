using Domain.Models;
namespace Infrastructure.Interfaces;

public interface ICourses
{
    void AddCourse(Course course);
    List<Course> GetAllCourses();
    Course GetCourseById(int id);
    void UpdateCourse(Course course);
    void DeleteCourse(int id);
}
