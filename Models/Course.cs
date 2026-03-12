using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace attendees.Models;

public class Course
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("courseName")]
    public string CourseName { get; set; } = null!;

    [BsonElement("courseCode")]
    public string CourseCode { get; set; } = null!;

    [BsonElement("professorId")]
    public string? ProfessorId { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
