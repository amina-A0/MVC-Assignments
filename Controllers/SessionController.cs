using Microsoft.AspNetCore.Authorization;
using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
public class SessionController : Controller
{
    private readonly ISessionService _service;

    public SessionController(ISessionService service)
    {
        _service = service;
    }

    public IActionResult Index() => View(_service.GetAll());

    public IActionResult Details(int id)
    {
        var session = _service.Details(id);
        if (session == null) return NotFound();
        return View(session);
    }

    private IActionResult ShowForm(SessionForm model)
    {
        ViewBag.Trainers = _service.Trainers();
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var start = DateTime.Today.AddDays(1).AddHours(10);
        return ShowForm(new SessionForm { StartDate = start, EndDate = start.AddHours(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(SessionForm model)
    {
        if (!ModelState.IsValid) return ShowForm(model);
        var error = _service.Create(model);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            return ShowForm(model);
        }
        TempData["Success"] = "Session scheduled.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var session = _service.Details(id);
        if (session == null) return NotFound();
        if (!session.CanEdit)
        {
            TempData["Error"] = "Only upcoming sessions can be edited.";
            return RedirectToAction(nameof(Index));
        }
        return ShowForm(session);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, SessionForm model)
    {
        if (!ModelState.IsValid) return ShowForm(model);
        var error = _service.Edit(id, model);
        if (error != null)
        {
            ModelState.AddModelError("", error);
            return ShowForm(model);
        }
        TempData["Success"] = "Session updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var session = _service.Details(id);
        if (session == null) return NotFound();
        if (!session.CanDelete)
        {
            TempData["Error"] = "An ongoing session cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }
        return View(session);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult ConfirmDelete([FromRoute] int id)
    {
        var error = _service.Delete(id);
        if (error == null) TempData["Success"] = "Session deleted.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }
}
