using MassVis.Business.Services;
using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Measurements)]
public sealed class MeasurementsController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("register", "Ny mätning", "Välj mätmetod, enhet, källa och osäkerhet."),
        new("verify", "Verifiera mätningar", "Kontrollera och godkänn mätunderlag."),
        new("calculator", "Beräkningsmotor – förhandsvisning", "Prova beräkningar med exempelvärden utan att ändra lagerdata.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Measurements, "Measurements", Operations);

    [HttpGet]
    public IActionResult Page(string operation) =>
        operation == "calculator" ? ShowCalculator(new CalculationPreviewViewModel())
            : Render(FeatureCode.Measurements, "Measurements", Operations, operation);

    [HttpPost]
    public IActionResult Calculate(CalculationPreviewViewModel model) => ShowCalculator(model);

    private IActionResult ShowCalculator(CalculationPreviewViewModel model)
    {
        if (ModelState.IsValid)
        {
            try { model.Result = CalculationPreviewService.Calculate(model.ToInput()); }
            catch (ArgumentException) { ModelState.AddModelError("", "Kontrollera att värdena är giltiga: positiva sidlängder, lastkapacitet och densitet, icke-negativa mängder samt fyllnadsgrad 0–100 %."); }
            catch (OverflowException) { ModelState.AddModelError("", "Ett värde är för stort för beräkningsmotorn."); }
        }

        return View("Calculator", model);
    }
}
