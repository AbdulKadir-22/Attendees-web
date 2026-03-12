using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace attendees.Models;

public enum AttendanceStatus
{
    Present,
    Absent
}

public class Attendance
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("lectureId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string LectureId { get; set; } = null!;

    [BsonElement("studentId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string StudentId { get; set; } = null!;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public AttendanceStatus Status { get; set; }

    [BsonElement("markedAt")]
    public DateTime MarkedAt { get; set; } = DateTime.UtcNow;
}
