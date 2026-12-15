using GymManagement.Models;
using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly IEmailService _mail;
    private readonly ILogger<AccountController> _logger;

    public AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn,
        IEmailService mail, ILogger<AccountController> logger)
    {
        _users = users;
        _signIn = signIn;
        _mail = mail;
        _logger = logger;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _users.FindByEmailAsync(model.Email.Trim());
        if (user != null)
        {
            var result = await _signIn.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl);
                return RedirectToAction("Index", "Home");
            }
        }
        ModelState.AddModelError("", "Unable to sign in. Check your credentials or try again later.");
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    [AllowAnonymous, HttpGet]
    public IActionResult ForgetPassword() => View();

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgetPassword(EmailViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _users.FindByEmailAsync(model.Email.Trim());
        if (user != null && user.EmailConfirmed)
        {
            var token = await _users.GeneratePasswordResetTokenAsync(user);
            var path = Url.Action(nameof(ResetPassword), "Account", new { email = user.Email, token });
            try
            {
                await _mail.SendResetAsync(user.Email!, path!);
            }
            catch (Exception error)
            {
                _logger.LogError("Reset delivery failed ({Type}). Check MailSettings.", error.GetType().Name);
            }
        }
        return RedirectToAction(nameof(CheckYourInbox));
    }

    [AllowAnonymous, HttpGet]
    public IActionResult CheckYourInbox() => View();

    [AllowAnonymous, HttpGet]
    public IActionResult ResetPassword(string? email, string? token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return RedirectToAction(nameof(ForgetPassword));
        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _users.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid token.");
            return View(model);
        }
        var result = await _users.ResetPasswordAsync(user, model.Token, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
            return View(model);
        }
        TempData["SuccessMessage"] = "Password updated. Sign in with your new password.";
        return RedirectToAction(nameof(Login));
    }
}
