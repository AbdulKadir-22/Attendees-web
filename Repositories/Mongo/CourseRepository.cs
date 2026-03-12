using attendees.Database;
using attendees.Models;
using attendees.Repositories.Interfaces;
using MongoDB.Driver;

namespace attendees.Repositories.Mongo;

public class CourseRepository : ICourseRepository
{
    private readonly IMongoCollection<Course> _courses;

    public CourseRepository(MongoDbContext context)
    {
        _courses = context.Courses;
    }

    public async Task<List<Course>> GetAll()
    {
        return await (await _courses.FindAsync(_ => true)).ToListAsync();
    }

    public async Task<Course?> GetById(string id)
    {
        return await (await _courses.FindAsync(c => c.Id == id)).FirstOrDefaultAsync();
    }

    public async Task Create(Course course)
    {
        course.CreatedAt = DateTime.UtcNow;
        await _courses.InsertOneAsync(course);
    }

    public async Task Update(string id, Course course)
    {
        await _courses.ReplaceOneAsync(c => c.Id == id, course);
    }

    public async Task Delete(string id)
    {
        await _courses.DeleteOneAsync(c => c.Id == id);
    }
}
