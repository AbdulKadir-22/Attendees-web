using attendees.DTOs;
using attendees.Models;
using attendees.Repositories.Interfaces;
using attendees.Services.Interfaces;

namespace attendees.Services.Implementations;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<List<Course>> GetAllCoursesAsync()
    {
        return await _courseRepository.GetAll();
    }

    public async Task<Course?> GetCourseByIdAsync(string id)
    {
        return await _courseRepository.GetById(id);
    }

    public async Task CreateCourseAsync(CourseDto dto, string professorId = "")
    {
        await CreateCourseWithResultAsync(dto, professorId);
    }

    public async Task<Course> CreateCourseWithResultAsync(CourseDto dto, string professorId = "")
    {
        var course = new Course
        {
            CourseName   = dto.CourseName.Trim(),
            CourseCode   = dto.CourseCode?.Trim() ?? string.Empty,
            ProfessorId  = professorId,
            CreatedAt    = DateTime.UtcNow
        };

        await _courseRepository.Create(course);
        return course;
    }

    public async Task UpdateCourseAsync(string id, CourseDto dto)
    {
        var existing = await _courseRepository.GetById(id);
        if (existing is null) return;

        existing.CourseName  = dto.CourseName.Trim();
        existing.CourseCode  = dto.CourseCode?.Trim() ?? string.Empty;

        await _courseRepository.Update(id, existing);
    }

    public async Task DeleteCourseAsync(string id)
    {
        await _courseRepository.Delete(id);
    }
}
