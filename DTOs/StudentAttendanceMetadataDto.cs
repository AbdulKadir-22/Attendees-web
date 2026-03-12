using attendees.Models;

namespace attendees.DTOs;

public class StudentAttendanceMetadataDto
{
    public string StudentId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string EnrollmentNumber { get; set; } = null!;
    public AttendanceStatus? Status { get; set; } // Null if not marked yet
}
