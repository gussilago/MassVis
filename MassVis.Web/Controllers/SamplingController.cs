using MassVis.Data.Enums;
using MassVis.Web.Security;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Sampling)]
public sealed class SamplingController : Controller
{
    [HttpGet] public IActionResult Index() => View();
    [HttpGet] public IActionResult Result() => View();
}
