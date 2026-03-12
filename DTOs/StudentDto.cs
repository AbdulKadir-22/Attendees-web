using System.ComponentModel.DataAnnotations;

namespace attendees.DTOs;

public class StudentDto
{
    [Required(ErrorMessage = "Student name is required.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Enrollment number is required.")]
    public string EnrollmentNumber { get; set; } = null!;

    [Required]
    public string CourseId { get; set; } = null!;
}
