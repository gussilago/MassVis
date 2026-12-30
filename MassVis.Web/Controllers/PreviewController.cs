using System.Security.Claims;
using MassVis.Business.DTOs;
using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[AllowAnonymous]
public sealed class PreviewController : Controller
{
    private readonly IAuditService _audit;

    public PreviewController(IAuditService audit)
    {
        _audit = audit;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Switch(UserRole role)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(role)) return BadRequest();
        var actor = new Actor("preview-" + role, "Demo: " + Navigation.RoleName(role), role);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, actor.UserId),
            new Claim(ClaimTypes.Name, actor.Name),
            new Claim(ClaimTypes.Role, role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        _audit.Record(actor, AuditAction.SignInPreview, "PreviewRole", role.ToString(), HttpContext.TraceIdentifier);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Exit()
    {
        if (User.GetActor() is { } actor)
            _audit.Record(actor, AuditAction.SignOutPreview, "PreviewRole", actor.Role.ToString(), HttpContext.TraceIdentifier);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Denied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
