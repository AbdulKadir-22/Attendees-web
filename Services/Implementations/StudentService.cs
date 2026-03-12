using attendees.DTOs;
using attendees.Models;
using attendees.Repositories.Interfaces;
using attendees.Services.Interfaces;

namespace attendees.Services.Implementations;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<List<Student>> GetStudentsByCourseAsync(string courseId)
    {
        return await _studentRepository.GetStudentsByCourse(courseId);
    }

    public async Task<Student?> GetStudentByIdAsync(string id)
    {
        return await _studentRepository.GetById(id);
    }

    public async Task CreateStudentAsync(StudentDto dto)
    {
        var student = new Student
        {
            Name             = dto.Name.Trim(),
            EnrollmentNumber = dto.EnrollmentNumber.Trim(),
            CourseId         = dto.CourseId,
            CreatedAt        = DateTime.UtcNow
        };

        await _studentRepository.Create(student);
    }

    public async Task DeleteStudentAsync(string id)
    {
        await _studentRepository.Delete(id);
    }
}
