using attendees.Database;
using attendees.Models;
using attendees.Repositories.Interfaces;
using MongoDB.Driver;

namespace attendees.Repositories.Mongo;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly IMongoCollection<Attendance> _attendance;

    public AttendanceRepository(MongoDbContext context)
    {
        _attendance = context.Attendance;
    }

    public async Task<List<Attendance>> GetAll()
    {
        return await (await _attendance.FindAsync(_ => true)).ToListAsync();
    }

    public async Task<Attendance?> GetById(string id)
    {
        return await (await _attendance.FindAsync(a => a.Id == id)).FirstOrDefaultAsync();
    }

    public async Task Create(Attendance attendance)
    {
        attendance.MarkedAt = DateTime.UtcNow;
        await _attendance.InsertOneAsync(attendance);
    }

    public async Task Update(string id, Attendance attendance)
    {
        await _attendance.ReplaceOneAsync(a => a.Id == id, attendance);
    }

    public async Task Delete(string id)
    {
        await _attendance.DeleteOneAsync(a => a.Id == id);
    }

    public async Task<List<Attendance>> GetAttendanceByLecture(string lectureId)
    {
        return await (await _attendance.FindAsync(a => a.LectureId == lectureId)).ToListAsync();
    }

    public async Task<List<Attendance>> GetAttendanceByStudent(string studentId)
    {
        return await (await _attendance.FindAsync(a => a.StudentId == studentId)).ToListAsync();
    }
}
