using attendees.Database;
using attendees.Models;
using attendees.Repositories.Interfaces;
using MongoDB.Driver;

namespace attendees.Repositories.Mongo;

public class StudentRepository : IStudentRepository
{
    private readonly IMongoCollection<Student> _students;

    public StudentRepository(MongoDbContext context)
    {
        _students = context.Students;
    }

    public async Task<List<Student>> GetAll()
    {
        return await (await _students.FindAsync(_ => true)).ToListAsync();
    }

    public async Task<Student?> GetById(string id)
    {
        return await (await _students.FindAsync(s => s.Id == id)).FirstOrDefaultAsync();
    }

    public async Task Create(Student student)
    {
        student.CreatedAt = DateTime.UtcNow;
        await _students.InsertOneAsync(student);
    }

    public async Task Update(string id, Student student)
    {
        await _students.ReplaceOneAsync(s => s.Id == id, student);
    }

    public async Task Delete(string id)
    {
        await _students.DeleteOneAsync(s => s.Id == id);
    }

    public async Task<List<Student>> GetStudentsByCourse(string courseId)
    {
        return await (await _students.FindAsync(s => s.CourseId == courseId)).ToListAsync();
    }
}
