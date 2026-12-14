using GymManagement.Data;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    private readonly GymDbContext _context;

    public PlanController(GymDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var plans = _context.Plans.OrderBy(p => p.DurationDays).ToList();
        return View(plans);
    }
}
