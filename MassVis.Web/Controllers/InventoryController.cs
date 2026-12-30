using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Inventory)]
public sealed class InventoryController : ModuleControllerBase
{
    private static readonly ModuleOperation[] Operations =
    {
        new("piles", "Högar", "Visa aktiva och avslutade högar."),
        new("receipt", "Inleverans", "Registrera material i lager."),
        new("withdrawal", "Uttag", "Registrera uttag för återanvändning eller annan hantering."),
        new("transfer", "Flytta material", "Registrera spårbar flytt."),
        new("survey", "Kontrollmätning", "Jämför lagersaldo med oberoende mätning."),
        new("adjustment", "Lagerjustering", "Dokumentera avvikelse och godkänd rättelse.")
    };

    [HttpGet]
    public IActionResult Index() => Render(FeatureCode.Inventory, "Inventory", Operations);

    [HttpGet]
    public IActionResult Page(string operation) => Render(FeatureCode.Inventory, "Inventory", Operations, operation);
}
