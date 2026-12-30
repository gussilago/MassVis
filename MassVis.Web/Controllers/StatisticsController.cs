using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Statistics)]
public sealed class StatisticsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("flows", "Materialflöden", "Följ inleverans, uttag, behandling och återanvändning."),
        new("financial", "Ekonomisk uppföljning", "Beräknade besparingar och uppskattat lagervärde."),
        new("quality", "Datakvalitet", "Följ mätosäkerhet och verifieringsbehov.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Statistics, "Statistics", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Statistics, "Statistics", Operations, operation);
}
