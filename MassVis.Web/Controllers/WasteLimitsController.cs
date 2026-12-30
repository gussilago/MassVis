using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.WasteLimits)]
public sealed class WasteLimitsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("codes", "Avfallskoder", "Hantera kodregister."),
        new("limits", "Mängdgränser", "Hantera anläggningsspecifika och delade gränsvärden."),
        new("deadlines", "Lagringstider", "Följ lagringsändamål och tidsgränser.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.WasteLimits, "WasteLimits", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.WasteLimits, "WasteLimits", Operations, operation);
}
