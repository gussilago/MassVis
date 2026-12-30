using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Zones)]
public sealed class ZonesController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("layout", "Redigera anläggningskarta", "Definiera rutnät, celler, halvdelar och fysiska gränser."),
        new("create", "Ny lagringszon", "Namnge och klassificera en zon."),
        new("capacity", "Kapacitetsöversikt", "Visa uppskattad volym och upptagen kapacitet.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Zones, "Zones", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => operation == "layout"
        ? View("Layout")
        : Render(FeatureCode.Zones, "Zones", Operations, operation);
}
