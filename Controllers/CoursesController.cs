using attendees.DTOs;
using attendees.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace attendees.Controllers;

public class CoursesController : Controller
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    // GET /Courses
    public async Task<IActionResult> Index()
    {
        var courses = await _courseService.GetAllCoursesAsync();
        return View(courses);
    }

    // GET /Courses/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST /Courses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CourseDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var course = await _courseService.CreateCourseWithResultAsync(dto);
        return RedirectToAction("Index", "Lectures", new { courseId = course.Id });
    }

    // GET /Courses/Details/{id}
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var course = await _courseService.GetCourseByIdAsync(id);
        if (course is null) return NotFound();

        return View(course);
    }

    // POST /Courses/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        await _courseService.DeleteCourseAsync(id);
        return RedirectToAction("Index", "Dashboard");
    }
}
