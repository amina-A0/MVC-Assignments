using Microsoft.AspNetCore.Authorization;
using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[Authorize(Roles = "SuperAdmin,Admin")]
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
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        if (model.DateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(model.DateOfBirth), "Select a past date.");

        if (!ModelState.IsValid) return View(model);
        var error = await _service.CreateAsync(model, ct);
        if (error != null)
        {
            ModelState.AddModelError("", error);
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
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var error = await _service.UpdateAsync(id, model, ct);
        if (error != null)
        {
            ModelState.AddModelError("", error);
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

    [HttpGet]
    public IActionResult Picture(string name, [FromServices] IAttachmentService photos)
    {
        var file = photos.GetFile(name, "members");
        if (file == null) return NotFound();
        return File(file.Value.Stream, file.Value.ContentType);
    }

    private IActionResult Missing()
    {
        TempData["Error"] = "Member not found.";
        return RedirectToAction(nameof(Index));
    }
}
