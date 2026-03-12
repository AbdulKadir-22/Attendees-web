using attendees.DTOs;
using attendees.Models;
using attendees.Repositories.Interfaces;
using attendees.Services.Interfaces;

namespace attendees.Services.Implementations;

public class LectureService : ILectureService
{
    private readonly ILectureRepository _lectureRepository;

    public LectureService(ILectureRepository lectureRepository)
    {
        _lectureRepository = lectureRepository;
    }

    public async Task<List<Lecture>> GetLecturesByCourseAsync(string courseId)
    {
        return await _lectureRepository.GetLecturesByCourse(courseId);
    }

    public async Task<Lecture?> GetLectureByIdAsync(string id)
    {
        return await _lectureRepository.GetById(id);
    }

    public async Task CreateLectureAsync(LectureDto dto)
    {
        var lecture = new Lecture
        {
            CourseId     = dto.CourseId,
            LectureTitle = dto.LectureTitle.Trim(),
            Date         = dto.Date,
            Time         = dto.Time.Trim(),
            Location     = dto.Location?.Trim() ?? string.Empty,
            CreatedAt    = DateTime.UtcNow
        };

        await _lectureRepository.Create(lecture);
    }

    public async Task DeleteLectureAsync(string id)
    {
        await _lectureRepository.Delete(id);
    }
}
