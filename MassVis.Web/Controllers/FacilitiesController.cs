using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Facilities)]
public sealed class FacilitiesController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("create", "Ny anläggning", "Registrera en anläggning."),
        new("overview", "Anläggningsöversikt", "Visa kapacitet, material och mottagning.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Facilities, "Facilities", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Facilities, "Facilities", Operations, operation);
}
