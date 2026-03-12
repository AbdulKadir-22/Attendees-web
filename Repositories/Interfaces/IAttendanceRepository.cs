using attendees.Models;

namespace attendees.Repositories.Interfaces;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetAll();
    Task<Attendance?> GetById(string id);
    Task Create(Attendance attendance);
    Task Update(string id, Attendance attendance);
    Task Delete(string id);

    Task<List<Attendance>> GetAttendanceByLecture(string lectureId);
    Task<List<Attendance>> GetAttendanceByStudent(string studentId);
}
