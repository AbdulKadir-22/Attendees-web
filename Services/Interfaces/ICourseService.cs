using attendees.DTOs;
using attendees.Models;

namespace attendees.Services.Interfaces;

public interface ICourseService
{
    Task<List<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(string id);
    Task CreateCourseAsync(CourseDto dto, string professorId = "");
    Task<Course> CreateCourseWithResultAsync(CourseDto dto, string professorId = "");
    Task UpdateCourseAsync(string id, CourseDto dto);
    Task DeleteCourseAsync(string id);
}
