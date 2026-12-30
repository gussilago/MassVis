using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.PickupSites)]
public sealed class PickupSitesController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("create", "Ny ursprungsplats", "Registrera plats och läge."),
        new("zones", "Hämtningszoner", "Avgränsa zoner och koppla provtagning.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.PickupSites, "PickupSites", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.PickupSites, "PickupSites", Operations, operation);
}
