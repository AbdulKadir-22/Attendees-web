using attendees.DTOs;
using attendees.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace attendees.Controllers;

public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendanceService;
    private readonly ILectureService    _lectureService;
    private readonly ICourseService     _courseService;

    public AttendanceController(
        IAttendanceService attendanceService, 
        ILectureService lectureService, 
        ICourseService courseService)
    {
        _attendanceService = attendanceService;
        _lectureService    = lectureService;
        _courseService     = courseService;
    }

    // GET: /Attendance/Mark?lectureId=...&courseId=...
    public async Task<IActionResult> Mark(string lectureId, string courseId)
    {
        if (string.IsNullOrWhiteSpace(lectureId) || string.IsNullOrWhiteSpace(courseId))
            return RedirectToAction("Index", "Dashboard");

        var lecture = await _lectureService.GetLectureByIdAsync(lectureId);
        var course  = await _courseService.GetCourseByIdAsync(courseId);

        if (lecture == null || course == null)
            return NotFound();

        var studentAttendanceList = await _attendanceService.GetStudentsWithAttendanceAsync(lectureId, courseId);

        ViewBag.Lecture  = lecture;
        ViewBag.Course   = course;
        ViewBag.LectureId = lectureId;
        ViewBag.CourseId  = courseId;

        return View(studentAttendanceList);
    }

    // POST: /Attendance/Save
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string lectureId, string courseId, List<AttendanceDto> attendanceList)
    {
        if (attendanceList == null || !attendanceList.Any())
            return RedirectToAction("Index", "Lectures", new { courseId });

        foreach (var item in attendanceList)
        {
            // Ensure LectureId is set correctly for all items
            item.LectureId = lectureId;
            await _attendanceService.MarkAttendanceAsync(item);
        }

        return RedirectToAction("Index", "Lectures", new { courseId });
    }
}
