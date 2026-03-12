using attendees.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace attendees.Controllers;

public class DashboardController : Controller
{
    private readonly ICourseService     _courseService;
    private readonly IStudentService    _studentService;
    private readonly ILectureService    _lectureService;
    private readonly IAttendanceService _attendanceService;

    public DashboardController(
        ICourseService courseService,
        IStudentService studentService,
        ILectureService lectureService,
        IAttendanceService attendanceService)
    {
        _courseService     = courseService;
        _studentService    = studentService;
        _lectureService    = lectureService;
        _attendanceService = attendanceService;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courseService.GetAllCoursesAsync();
        int totalStudents = 0;
        int totalLectures = 0;
        var courseAvgPercentages = new List<double>();
        var courseStudentCounts  = new Dictionary<string, int>();
        var courseAvgStats       = new Dictionary<string, double>();

        foreach (var course in courses)
        {
            var students = await _studentService.GetStudentsByCourseAsync(course.Id);
            var lectures = await _lectureService.GetLecturesByCourseAsync(course.Id);
            
            totalStudents += students.Count;
            totalLectures += lectures.Count;

            var avg = await _attendanceService.GetCourseAverageAttendanceAsync(course.Id);
            courseAvgPercentages.Add(avg);

            courseStudentCounts[course.Id] = students.Count;
            courseAvgStats[course.Id]       = avg;
        }

        ViewBag.TotalCourses  = courses.Count;
        ViewBag.TotalStudents = totalStudents;
        ViewBag.TotalLectures = totalLectures;
        ViewBag.AvgAttendance = courseAvgPercentages.Any() ? Math.Round(courseAvgPercentages.Average(), 1) : 0;
        
        ViewBag.CourseStudentCounts = courseStudentCounts;
        ViewBag.CourseAvgStats       = courseAvgStats;

        return View(courses);
    }
}
