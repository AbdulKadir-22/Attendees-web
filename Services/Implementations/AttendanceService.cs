using attendees.DTOs;
using attendees.Helpers;
using attendees.Models;
using attendees.Repositories.Interfaces;
using attendees.Services.Interfaces;

namespace attendees.Services.Implementations;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly IStudentRepository    _studentRepository;
    private readonly ILectureRepository    _lectureRepository;

    public AttendanceService(
        IAttendanceRepository attendanceRepository, 
        IStudentRepository studentRepository,
        ILectureRepository lectureRepository)
    {
        _attendanceRepository = attendanceRepository;
        _studentRepository    = studentRepository;
        _lectureRepository    = lectureRepository;
    }

    public async Task MarkAttendanceAsync(AttendanceDto dto)
    {
        // Check if record exists for this student and lecture
        var records = await _attendanceRepository.GetAttendanceByLecture(dto.LectureId);
        var existing = records.FirstOrDefault(a => a.StudentId == dto.StudentId);

        if (existing != null)
        {
            // Update status
            existing.Status = dto.Status;
            existing.MarkedAt = DateTime.UtcNow;
            await _attendanceRepository.Update(existing.Id, existing);
        }
        else
        {
            // Create new
            var attendance = new Attendance
            {
                LectureId = dto.LectureId,
                StudentId = dto.StudentId,
                Status    = dto.Status,
                MarkedAt  = DateTime.UtcNow
            };
            await _attendanceRepository.Create(attendance);
        }
    }

    public async Task<List<Attendance>> GetAttendanceByLectureAsync(string lectureId)
    {
        return await _attendanceRepository.GetAttendanceByLecture(lectureId);
    }

    public async Task<List<Attendance>> GetAttendanceByStudentAsync(string studentId)
    {
        return await _attendanceRepository.GetAttendanceByStudent(studentId);
    }

    public async Task<List<StudentAttendanceMetadataDto>> GetStudentsWithAttendanceAsync(string lectureId, string courseId)
    {
        // Get all students enrolled in the course
        var students = await _studentRepository.GetStudentsByCourse(courseId);
        
        // Get all attendance records for this lecture
        var attendanceRecords = await _attendanceRepository.GetAttendanceByLecture(lectureId);

        // Map students to metadata with their status
        return students.Select(s => new StudentAttendanceMetadataDto
        {
            StudentId = s.Id,
            Name = s.Name,
            EnrollmentNumber = s.EnrollmentNumber,
            Status = attendanceRecords.FirstOrDefault(a => a.StudentId == s.Id)?.Status
        }).ToList();
    }

    public async Task<double> GetStudentAttendancePercentageAsync(string studentId, string courseId)
    {
        var lectures = await _lectureRepository.GetLecturesByCourse(courseId);
        if (!lectures.Any()) return 0;

        var attendances = await _attendanceRepository.GetAttendanceByStudent(studentId);
        
        // Only count attendances for lectures belonging to this course
        var courseLectureIds = lectures.Select(l => l.Id).ToHashSet();
        var presentCount = attendances.Count(a => courseLectureIds.Contains(a.LectureId) && a.Status == AttendanceStatus.Present);

        return AttendanceCalculator.CalculateStudentAttendancePercentage(presentCount, lectures.Count);
    }

    public async Task<double> GetLectureAttendancePercentageAsync(string lectureId, string courseId)
    {
        var students = await _studentRepository.GetStudentsByCourse(courseId);
        if (!students.Any()) return 0;

        var attendances = await _attendanceRepository.GetAttendanceByLecture(lectureId);
        var presentCount = attendances.Count(a => a.Status == AttendanceStatus.Present);

        return AttendanceCalculator.CalculateLectureAttendancePercentage(presentCount, students.Count);
    }

    public async Task<double> GetCourseAverageAttendanceAsync(string courseId)
    {
        var lectures = await _lectureRepository.GetLecturesByCourse(courseId);
        if (!lectures.Any()) return 0;

        var percentages = new List<double>();
        foreach (var lecture in lectures)
        {
            percentages.Add(await GetLectureAttendancePercentageAsync(lecture.Id, courseId));
        }

        return AttendanceCalculator.CalculateCourseAverageAttendance(percentages);
    }
}
