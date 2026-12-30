using MassVis.Business.Services;
using MassVis.Data.Enums;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

// Shared placeholder rendering; each feature still has its own controller and route.
public abstract class ModuleControllerBase : Controller
{
    protected IActionResult Render(FeatureCode feature, string controller,
        IReadOnlyList<ModuleOperation> operations, string? operation = null)
    {
        var definition = FeatureCatalog.Get(feature);
        var current = operation is null ? null : operations.FirstOrDefault(x => x.Key == operation);
        if (operation is not null && current is null) return NotFound();

        return View("~/Views/Shared/Module.cshtml",
            new ModulePageViewModel(feature, controller, definition.Name, definition.Description, operations, current));
    }
}
