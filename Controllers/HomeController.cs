using GymManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
public class HomeController : Controller
{
    private readonly IAnalyticsService _analytics;

    public HomeController(IAnalyticsService analytics)
    {
        _analytics = analytics;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _analytics.GetDashboardAsync());
    }
}
