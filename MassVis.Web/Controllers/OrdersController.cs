using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Orders)]
public sealed class OrdersController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("create", "Ny transportorder", "Välj ursprung, destination, material och transportör."),
        new("list", "Orderöversikt", "Följ planerade och pågående uppdrag.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Orders, "Orders", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => operation == "create"
        ? View("Create")
        : Render(FeatureCode.Orders, "Orders", Operations, operation);
}
