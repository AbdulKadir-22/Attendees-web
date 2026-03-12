using attendees.Models;

namespace attendees.Repositories.Interfaces;

public interface IStudentRepository
{
    Task<List<Student>> GetAll();
    Task<Student?> GetById(string id);
    Task Create(Student student);
    Task Update(string id, Student student);
    Task Delete(string id);

    Task<List<Student>> GetStudentsByCourse(string courseId);
}
