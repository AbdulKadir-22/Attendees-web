using attendees.DTOs;
using attendees.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace attendees.Controllers;

public class LecturesController : Controller
{
    private readonly ILectureService    _lectureService;
    private readonly ICourseService     _courseService;
    private readonly IAttendanceService _attendanceService;

    public LecturesController(
        ILectureService lectureService, 
        ICourseService courseService,
        IAttendanceService attendanceService)
    {
        _lectureService    = lectureService;
        _courseService     = courseService;
        _attendanceService = attendanceService;
    }

    // GET /Lectures/Index?courseId=...
    public async Task<IActionResult> Index(string courseId)
    {
        if (string.IsNullOrWhiteSpace(courseId))
            return RedirectToAction("Index", "Dashboard");

        var course   = await _courseService.GetCourseByIdAsync(courseId);
        if (course is null) return NotFound();

        var lectures = await _lectureService.GetLecturesByCourseAsync(courseId);

        // Calculate percentages
        var lectureStats = new Dictionary<string, double>();
        foreach (var lecture in lectures)
        {
            var percentage = await _attendanceService.GetLectureAttendancePercentageAsync(lecture.Id, courseId);
            lectureStats[lecture.Id] = percentage;
        }

        ViewBag.Course   = course;
        ViewBag.CourseId = courseId;
        ViewBag.LectureStats = lectureStats;
        
        return View(lectures);
    }

    // GET /Lectures/Create?courseId=...
    public async Task<IActionResult> Create(string courseId)
    {
        var course = await _courseService.GetCourseByIdAsync(courseId);
        if (course is null) return NotFound();

        var dto = new LectureDto
        {
            CourseId = courseId,
            Date     = DateTime.Today
        };

        ViewBag.Course = course;
        return View(dto);
    }

    // POST /Lectures/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LectureDto dto)
    {
        if (!ModelState.IsValid)
        {
            var course = await _courseService.GetCourseByIdAsync(dto.CourseId);
            ViewBag.Course = course;
            return View(dto);
        }

        await _lectureService.CreateLectureAsync(dto);
        return RedirectToAction("Index", new { courseId = dto.CourseId });
    }

    // POST /Lectures/Delete/{id}?courseId=...
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, string courseId)
    {
        await _lectureService.DeleteLectureAsync(id);
        return RedirectToAction("Index", new { courseId });
    }
}
