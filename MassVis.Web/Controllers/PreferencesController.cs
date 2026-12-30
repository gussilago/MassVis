using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using MassVis.Web.Localization;
using MassVis.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[Authorize]
public sealed class PreferencesController : Controller
{
    private readonly UserPreferencesService _preferences;
    private readonly IAuditService _audit;

    public PreferencesController(UserPreferencesService preferences, IAuditService audit)
    {
        _preferences = preferences;
        _audit = audit;
    }

    [HttpGet]
    public IActionResult Index() => View(_preferences.Get(User.RequireActor()));

    [HttpPost]
    public IActionResult Save(string language, string colourMode)
    {
        var actor = User.RequireActor();
        if (!ModelState.IsValid || !LanguageCatalog.IsAvailable(actor.Role, language) ||
            !UserPreferences.IsValidColourMode(colourMode))
            return BadRequest();

        _preferences.Save(actor, new UserPreferences(language, colourMode));
        // Record the action, not the user's language or accessibility preference.
        _audit.Record(actor, AuditAction.Update, "UserPreferences", actor.UserId, HttpContext.TraceIdentifier);
        TempData["PreferencesSaved"] = "true";
        return RedirectToAction(nameof(Index));
    }
}
