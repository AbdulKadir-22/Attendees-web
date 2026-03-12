using System.ComponentModel.DataAnnotations;

namespace attendees.DTOs;

public class CourseDto
{
    [Required(ErrorMessage = "Course name is required.")]
    public string CourseName { get; set; } = null!;

    public string? CourseCode { get; set; }
}
