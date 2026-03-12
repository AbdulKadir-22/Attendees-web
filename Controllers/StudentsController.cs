using attendees.DTOs;
using attendees.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace attendees.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentService    _studentService;
    private readonly ICourseService     _courseService;
    private readonly IAttendanceService _attendanceService;

    public StudentsController(
        IStudentService studentService, 
        ICourseService courseService,
        IAttendanceService attendanceService)
    {
        _studentService    = studentService;
        _courseService     = courseService;
        _attendanceService = attendanceService;
    }

    // GET /Students/Index?courseId=...
    public async Task<IActionResult> Index(string courseId)
    {
        if (string.IsNullOrWhiteSpace(courseId))
            return RedirectToAction("Index", "Dashboard");

        var course   = await _courseService.GetCourseByIdAsync(courseId);
        if (course is null) return NotFound();

        var students = await _studentService.GetStudentsByCourseAsync(courseId);
        
        // Calculate percentages
        var studentStats = new Dictionary<string, double>();
        foreach (var student in students)
        {
            var percentage = await _attendanceService.GetStudentAttendancePercentageAsync(student.Id, courseId);
            studentStats[student.Id] = percentage;
        }

        ViewBag.Course   = course;
        ViewBag.CourseId = courseId;
        ViewBag.StudentStats = studentStats;
        
        return View(students);
    }

    // GET /Students/Create?courseId=...
    public async Task<IActionResult> Create(string courseId)
    {
        var course = await _courseService.GetCourseByIdAsync(courseId);
        if (course is null) return NotFound();

        var dto = new StudentDto { CourseId = courseId };
        ViewBag.Course = course;
        return View(dto);
    }

    // POST /Students/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentDto dto)
    {
        if (!ModelState.IsValid)
        {
            var course = await _courseService.GetCourseByIdAsync(dto.CourseId);
            ViewBag.Course = course;
            return View(dto);
        }

        await _studentService.CreateStudentAsync(dto);
        return RedirectToAction("Index", new { courseId = dto.CourseId });
    }

    // POST /Students/Delete/{id}?courseId=...
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, string courseId)
    {
        await _studentService.DeleteStudentAsync(id);
        return RedirectToAction("Index", new { courseId });
    }
}
