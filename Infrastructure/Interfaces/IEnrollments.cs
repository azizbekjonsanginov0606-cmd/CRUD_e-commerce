using Domain.Models;
namespace Infrastructure.Interfaces;

public interface IEnrollments
{
    void EnrollStudent(int studentId, int courseId,bool ispaid);
    List<Enrollment> GetAllEnrollments();
    void DeleteEnrollment(int id);
}
