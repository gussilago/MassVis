using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Users)]
public sealed class UsersController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("roles", "Roller och åtkomst", "Granska behörighetsområden."),
        new("identity", "Identitetsintegration", "Framtida koppling till kommunens autentisering.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Users, "Users", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Users, "Users", Operations, operation);
}
