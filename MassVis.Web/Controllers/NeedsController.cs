using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Needs)]
public sealed class NeedsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("create", "Nytt behov", "Ange projekt, material, mängd och tidpunkt."),
        new("matching", "Matcha material", "Hitta tillgängliga material för ett öppet behov."),
        new("reuse", "Registrera återanvändning", "Dokumentera utgående material och användning.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Needs, "Needs", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Needs, "Needs", Operations, operation);
}
