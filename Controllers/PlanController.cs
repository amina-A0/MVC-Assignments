using Microsoft.AspNetCore.Authorization;
using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
public class PlanController : Controller
{
    private readonly IPlanService _service;

    public PlanController(IPlanService service)
    {
        _service = service;
    }

    public IActionResult Index() => View(_service.GetAll());

    [HttpGet]
    public IActionResult Edit([FromRoute] int id)
    {
        var model = _service.GetForEdit(id);
        if (model == null) return NotFound();
        return ShowEditForm(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, [FromForm] UpdatePlanViewModel model)
    {
        if (model.Price != Math.Round(model.Price, 2))
            ModelState.AddModelError(nameof(model.Price), "Use at most two decimal places.");

        if (!ModelState.IsValid)
        {
            var original = _service.GetForEdit(id);
            if (original == null) return NotFound();
            model.PlanName = original.PlanName;
            return ShowEditForm(model);
        }

        var saved = _service.UpdatePlan(id, model);
        if (saved == null) return NotFound();
        if (saved == false)
        {
            TempData["Error"] = "Activate this plan before editing it.";
            return RedirectToAction(nameof(Index));
        }
        TempData["Success"] = "Plan updated";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleStatus([FromRoute] int id)
    {
        var active = _service.ToggleStatus(id);
        if (active == null) return NotFound();
        TempData["Success"] = active.Value ? "Plan activated." : "Plan deactivated.";
        return RedirectToAction(nameof(Index));
    }

    private ViewResult ShowEditForm(UpdatePlanViewModel model)
    {
        ViewData["Title"] = "Edit plan";
        ViewBag.MaxDays = 365;
        return View("Edit", model);
    }
}
