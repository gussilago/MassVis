using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Traceability)]
public sealed class TraceabilityController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("search", "Sök material", "Sök på ursprung, leverans, hög eller materialparti."),
        new("history", "Materialhistorik", "Visa leveranser, blandningar, behandlingar och uttag.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Traceability, "Traceability", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Traceability, "Traceability", Operations, operation);
}
