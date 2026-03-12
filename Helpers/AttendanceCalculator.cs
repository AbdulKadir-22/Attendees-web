using attendees.Models;

namespace attendees.Helpers;

public static class AttendanceCalculator
{
    public static double CalculateStudentAttendancePercentage(int presentCount, int totalLectures)
    {
        if (totalLectures == 0) return 0;
        return Math.Round((double)presentCount / totalLectures * 100, 1);
    }

    public static double CalculateLectureAttendancePercentage(int presentCount, int totalStudents)
    {
        if (totalStudents == 0) return 0;
        return Math.Round((double)presentCount / totalStudents * 100, 1);
    }

    public static double CalculateCourseAverageAttendance(List<double> lecturePercentages)
    {
        if (lecturePercentages == null || !lecturePercentages.Any()) return 0;
        return Math.Round(lecturePercentages.Average(), 1);
    }
}
