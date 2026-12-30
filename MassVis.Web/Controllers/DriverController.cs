using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using MassVis.Web.Security;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.DriverWorkspace)]
public sealed class DriverController : Controller
{
    private readonly IConfigurationService _configuration;

    public DriverController(IConfigurationService configuration)
    {
        _configuration = configuration;
    }

    [HttpGet] public IActionResult Index() => View();
    [HttpGet] public IActionResult Pickup() => View();
    [HttpGet] public IActionResult Delivery() => View(_configuration.RequireMeasurementBeforeDelivery);
    [HttpGet] public IActionResult Measurement() =>
        View(Enum.GetValues<MeasurementMethodCode>().Where(_configuration.IsMethodEnabled).ToArray());
    [HttpGet] public IActionResult Scan() => View();
    [HttpGet] public IActionResult Deviation() => View();
}
