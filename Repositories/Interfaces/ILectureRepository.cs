using attendees.Models;

namespace attendees.Repositories.Interfaces;

public interface ILectureRepository
{
    Task<List<Lecture>> GetAll();
    Task<Lecture?> GetById(string id);
    Task Create(Lecture lecture);
    Task Update(string id, Lecture lecture);
    Task Delete(string id);

    Task<List<Lecture>> GetLecturesByCourse(string courseId);
}
