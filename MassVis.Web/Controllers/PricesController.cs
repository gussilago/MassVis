using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Prices)]
public sealed class PricesController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("register", "Prisregister", "Registrera värde per material och enhet."),
        new("history", "Prishistorik", "Se tidigare värderingsunderlag.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Prices, "Prices", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Prices, "Prices", Operations, operation);
}
