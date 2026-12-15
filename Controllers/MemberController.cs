using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class MemberController : Controller
{
    private readonly IMemberService _service;

    public MemberController(IMemberService service)
    {
        _service = service;
    }

    public IActionResult Index() => View(_service.GetAll());

    public IActionResult Details([FromRoute] int id)
    {
        var model = _service.GetMemberDetails(id);
        if (model == null) return Missing();
        return View(model);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(CreateMemberViewModel model)
    {
        if (model.DateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.DateOfBirth), "Select a past date.");

        if (!ModelState.IsValid) return View(model);
        if (!_service.Create(model))
        {
            ModelState.AddModelError("", "Email or phone is already in use.");
            return View(model);
        }

        TempData["Success"] = "Member added.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit([FromRoute] int id)
    {
        var model = _service.GetForEdit(id);
        if (model == null) return Missing();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, UpdateMemberViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var saved = _service.Update(id, model);
        if (saved == null) return Missing();
        if (saved == false)
        {
            ModelState.AddModelError("", "Email or phone is already in use.");
            return View(model);
        }

        TempData["Success"] = "Member updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete([FromRoute] int id)
    {
        var model = _service.GetMemberDetails(id);
        if (model == null) return Missing();
        return View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult ConfirmDelete([FromRoute] int id)
    {
        var deleted = _service.Delete(id);
        if (deleted == null) return Missing();
        if (deleted == false) return RedirectToAction(nameof(Delete), new { id });

        TempData["Success"] = "Member deleted.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Missing()
    {
        TempData["Error"] = "Member not found.";
        return RedirectToAction(nameof(Index));
    }
}
