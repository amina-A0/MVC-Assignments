using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;

    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    public IActionResult Index()
    {
        return View(_planRepository.GetAll());
    }

    [HttpGet]
    public IActionResult Edit([FromRoute] int id)
    {
        if (id <= 0) return NotFound();

        var plan = _planRepository.Find(id);
        if (plan == null) return NotFound();

        var model = new UpdatePlanViewModel
        {
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        return ShowEditForm(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, [FromForm] UpdatePlanViewModel model)
    {
        if (id <= 0) return NotFound();

        var plan = _planRepository.Find(id);
        if (plan == null) return NotFound();

        if (model.Price != Math.Round(model.Price, 2))
            ModelState.AddModelError(nameof(model.Price), "Use at most two decimal places.");

        if (!ModelState.IsValid)
        {
            model.PlanName = plan.Name;
            return ShowEditForm(model);
        }

        plan.Description = model.Description.Trim();
        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.UpdatedAt = DateTime.Now;
        _planRepository.SaveChanges();

        TempData["Success"] = "Plan updated";
        return RedirectToAction(nameof(Index));
    }

    private ViewResult ShowEditForm(UpdatePlanViewModel model)
    {
        ViewData["Title"] = "Edit plan";
        ViewBag.MaxDays = 365;
        return View("Edit", model);
    }
}
