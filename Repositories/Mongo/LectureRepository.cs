using attendees.Database;
using attendees.Models;
using attendees.Repositories.Interfaces;
using MongoDB.Driver;

namespace attendees.Repositories.Mongo;

public class LectureRepository : ILectureRepository
{
    private readonly IMongoCollection<Lecture> _lectures;

    public LectureRepository(MongoDbContext context)
    {
        _lectures = context.Lectures;
    }

    public async Task<List<Lecture>> GetAll()
    {
        return await (await _lectures.FindAsync(_ => true)).ToListAsync();
    }

    public async Task<Lecture?> GetById(string id)
    {
        return await (await _lectures.FindAsync(l => l.Id == id)).FirstOrDefaultAsync();
    }

    public async Task Create(Lecture lecture)
    {
        lecture.CreatedAt = DateTime.UtcNow;
        await _lectures.InsertOneAsync(lecture);
    }

    public async Task Update(string id, Lecture lecture)
    {
        await _lectures.ReplaceOneAsync(l => l.Id == id, lecture);
    }

    public async Task Delete(string id)
    {
        await _lectures.DeleteOneAsync(l => l.Id == id);
    }

    public async Task<List<Lecture>> GetLecturesByCourse(string courseId)
    {
        return await (await _lectures.FindAsync(l => l.CourseId == courseId)).ToListAsync();
    }
}
