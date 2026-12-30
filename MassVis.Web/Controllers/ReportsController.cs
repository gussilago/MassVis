using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Reports)]
public sealed class ReportsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("inventory", "Lagerrapport", "Välj anläggning och period."),
        new("waste", "Avfallsrapport", "Visa mottagning och gränsvärden."),
        new("reuse", "Återanvändningsrapport", "Visa återanvända mängder och ekonomiska uppgifter."),
        new("pdf", "PDF och utskrift", "Förbered rapportformat och utskrift.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Reports, "Reports", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Reports, "Reports", Operations, operation);
}
