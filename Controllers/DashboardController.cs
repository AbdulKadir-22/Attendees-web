using attendees.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace attendees.Controllers;

public class DashboardController : Controller
{
    private readonly ICourseService _courseService;

    public DashboardController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courseService.GetAllCoursesAsync();
        return View(courses);
    }
}
