using Microsoft.AspNetCore.Authorization;
using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
public class MembershipController : Controller
{
    private readonly IMembershipService _service;

    public MembershipController(IMembershipService service)
    {
        _service = service;
    }

    public IActionResult Index() => View(_service.GetAll());

    private IActionResult ShowForm(CreateMembershipViewModel model)
    {
        ViewBag.Members = _service.Members();
        ViewBag.Plans = _service.Plans();
        return View(model);
    }

    [HttpGet]
    public IActionResult Create() => ShowForm(new CreateMembershipViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(CreateMembershipViewModel model)
    {
        if (!ModelState.IsValid) return ShowForm(model);
        var error = _service.Create(model);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            return ShowForm(model);
        }
        TempData["Success"] = "Membership created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Cancel([FromRoute] int id)
    {
        if (_service.Cancel(id)) TempData["Success"] = "Membership cancelled.";
        else TempData["Error"] = "No current or upcoming membership found.";
        return RedirectToAction(nameof(Index));
    }
}
