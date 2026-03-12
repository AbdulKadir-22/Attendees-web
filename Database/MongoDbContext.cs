using Microsoft.Extensions.Options;
using MongoDB.Driver;
using attendees.Models;

namespace attendees.Database;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoSettings> settings)
    {
        var config = settings.Value;
        var client = new MongoClient(config.ConnectionString);
        _database = client.GetDatabase(config.DatabaseName);

        Professors = _database.GetCollection<Professor>(config.ProfessorsCollection);
        Courses    = _database.GetCollection<Course>(config.CoursesCollection);
        Students   = _database.GetCollection<Student>(config.StudentsCollection);
        Lectures   = _database.GetCollection<Lecture>(config.LecturesCollection);
        Attendance = _database.GetCollection<Attendance>(config.AttendanceCollection);
    }

    public IMongoCollection<Professor> Professors { get; }
    public IMongoCollection<Course>    Courses    { get; }
    public IMongoCollection<Student>   Students   { get; }
    public IMongoCollection<Lecture>   Lectures   { get; }
    public IMongoCollection<Attendance> Attendance { get; }
}
