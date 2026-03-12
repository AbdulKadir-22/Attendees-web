using attendees.DTOs;
using attendees.Models;

namespace attendees.Services.Interfaces;

public interface IStudentService
{
    Task<List<Student>> GetStudentsByCourseAsync(string courseId);
    Task<Student?> GetStudentByIdAsync(string id);
    Task CreateStudentAsync(StudentDto dto);
    Task DeleteStudentAsync(string id);
}
