using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Treatment)]
public sealed class TreatmentController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("register", "Registrera behandling", "Dokumentera behandling och nya materialpartier."),
        new("history", "Behandlingshistorik", "Följ omklassificering och spårbarhet.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Treatment, "Treatment", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Treatment, "Treatment", Operations, operation);
}
