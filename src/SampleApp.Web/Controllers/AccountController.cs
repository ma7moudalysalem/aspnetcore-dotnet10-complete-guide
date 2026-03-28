using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using DotNet10.SampleApp.Web.Models;
using DotNet10.SampleApp.Web.Services;

namespace DotNet10.SampleApp.Web.Controllers;

public sealed class AccountController : Controller
{
    private readonly IDemoUserStore _users;

    public AccountController(IDemoUserStore users)
    {
        _users = users;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginInputModel { ReturnUrl = returnUrl ?? string.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var user = _users.Validate(input.UserName, input.Password);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid demo credentials.");
            return View(input);
        }

        var identity = new ClaimsIdentity(user.ToClaims(), CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return LocalRedirect(string.IsNullOrWhiteSpace(input.ReturnUrl) ? "/" : input.ReturnUrl);
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> DemoLogin(string userName = "admin")
    {
        var user = _users.Find(userName) ?? _users.Find("admin");
        if (user is null)
        {
            return RedirectToAction(nameof(Login));
        }

        var identity = new ClaimsIdentity(user.ToClaims(), CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "Operations");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
