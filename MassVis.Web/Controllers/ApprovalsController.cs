using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Approvals)]
public sealed class ApprovalsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("pending", "Väntar på attest", "Granska leveranser, klassificering och provkrav."),
        new("history", "Beslutshistorik", "Följ tidigare beslut och motiveringar.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Approvals, "Approvals", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Approvals, "Approvals", Operations, operation);
}
