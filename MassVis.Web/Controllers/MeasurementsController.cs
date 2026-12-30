using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Measurements)]
public sealed class MeasurementsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("register", "Ny mätning", "Välj mätmetod, enhet, källa och osäkerhet."),
        new("verify", "Verifiera mätningar", "Kontrollera och godkänn mätunderlag.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Measurements, "Measurements", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Measurements, "Measurements", Operations, operation);
}
