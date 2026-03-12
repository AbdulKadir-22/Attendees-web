using attendees.Models;

namespace attendees.Repositories.Interfaces;

public interface ICourseRepository
{
    Task<List<Course>> GetAll();
    Task<Course?> GetById(string id);
    Task Create(Course course);
    Task Update(string id, Course course);
    Task Delete(string id);
}
