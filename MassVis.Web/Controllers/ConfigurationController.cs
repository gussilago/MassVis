using MassVis.Business.Interfaces;
using MassVis.Business.Services;
using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Configuration)]
public sealed class ConfigurationController : Controller
{
    private readonly IConfigurationService _configuration;

    public ConfigurationController(IConfigurationService configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Index() => View(new ConfigurationViewModel(
        FeatureCatalog.All.Select(x => new FeatureOption(x, _configuration.IsEnabled(x.Code))).ToArray(),
        Enum.GetValues<MeasurementMethodCode>().Select(x => new MeasurementMethodOption(x, _configuration.IsMethodEnabled(x))).ToArray(),
        _configuration.RequireMeasurementBeforeDelivery, _configuration.GetMaterialTypes()));

    [HttpPost]
    public IActionResult SetFeature(FeatureCode feature, bool enabled) =>
        Apply(() => _configuration.SetFeature(User.RequireActor(), feature, enabled, HttpContext.TraceIdentifier));

    [HttpPost]
    public IActionResult SetMethod(MeasurementMethodCode method, bool enabled) =>
        Apply(() => _configuration.SetMeasurementMethod(User.RequireActor(), method, enabled, HttpContext.TraceIdentifier));

    [HttpPost]
    public IActionResult SetMeasurementRequirement(bool required) =>
        Apply(() => _configuration.SetMeasurementRequirement(User.RequireActor(), required, HttpContext.TraceIdentifier));

    [HttpPost]
    public IActionResult AddMaterialType(string? name, QuantityUnit unit) =>
        Apply(() => _configuration.AddMaterialType(User.RequireActor(), name ?? "", unit, HttpContext.TraceIdentifier));

    private IActionResult Apply(Action change)
    {
        if (!ModelState.IsValid) return BadRequest();
        try { change(); TempData["Notice"] = "Inställningen har sparats i demominnet."; }
        catch (ArgumentException ex) { TempData["Error"] = ex.Message; }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
