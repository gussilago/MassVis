using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using MassVis.Web.Security;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly IConfigurationService _configuration;

    public HomeController(IConfigurationService configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var role = User.RequireActor().Role;
        if (role == UserRole.Driver && _configuration.CanAccess(role, FeatureCode.DriverWorkspace))
            return RedirectToAction("Index", "Driver");
        if (role == UserRole.Sampler && _configuration.CanAccess(role, FeatureCode.Sampling))
            return RedirectToAction("Index", "Sampling");
        return View();
    }
}
