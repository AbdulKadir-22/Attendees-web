using attendees.DTOs;
using attendees.Models;

namespace attendees.Services.Interfaces;

public interface ILectureService
{
    Task<List<Lecture>> GetLecturesByCourseAsync(string courseId);
    Task<Lecture?> GetLectureByIdAsync(string id);
    Task CreateLectureAsync(LectureDto dto);
    Task DeleteLectureAsync(string id);
}
