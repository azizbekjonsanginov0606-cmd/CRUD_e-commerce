using Domain.Models;
namespace Infrastructure.Interfaces;

public interface IStudents
{
    void AddStudent(Student student);
    List<Student> GetAllStudents();
    Student GetStudentById(int id);
    void UpdateStudent(Student student);
    void DeleteStudent(int id);
}
