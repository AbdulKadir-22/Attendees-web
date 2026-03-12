using System.ComponentModel.DataAnnotations;

namespace attendees.DTOs;

public class LectureDto
{
    [Required(ErrorMessage = "Lecture title is required.")]
    public string LectureTitle { get; set; } = null!;

    [Required(ErrorMessage = "Date is required.")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Time is required.")]
    public string Time { get; set; } = null!;

    public string? Location { get; set; }

    [Required]
    public string CourseId { get; set; } = null!;
}
