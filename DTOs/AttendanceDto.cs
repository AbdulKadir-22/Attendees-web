using attendees.Models;

namespace attendees.DTOs;

public class AttendanceDto
{
    public string LectureId { get; set; } = null!;
    public string StudentId { get; set; } = null!;
    public AttendanceStatus Status { get; set; }
}
