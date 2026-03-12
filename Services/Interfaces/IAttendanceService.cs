using attendees.DTOs;
using attendees.Models;

namespace attendees.Services.Interfaces;

public interface IAttendanceService
{
    Task MarkAttendanceAsync(AttendanceDto attendance);
    Task<List<Attendance>> GetAttendanceByLectureAsync(string lectureId);
    Task<List<Attendance>> GetAttendanceByStudentAsync(string studentId);
    Task<List<StudentAttendanceMetadataDto>> GetStudentsWithAttendanceAsync(string lectureId, string courseId);
    Task<double> GetStudentAttendancePercentageAsync(string studentId, string courseId);
    Task<double> GetLectureAttendancePercentageAsync(string lectureId, string courseId);
    Task<double> GetCourseAverageAttendanceAsync(string courseId);
}
