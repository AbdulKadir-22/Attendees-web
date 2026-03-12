namespace attendees.Database;

public class MongoSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string CoursesCollection { get; set; } = null!;
    public string StudentsCollection { get; set; } = null!;
    public string LecturesCollection { get; set; } = null!;
    public string AttendanceCollection { get; set; } = null!;
    public string ProfessorsCollection { get; set; } = null!;
}
