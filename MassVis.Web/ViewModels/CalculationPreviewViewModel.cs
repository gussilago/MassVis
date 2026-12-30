using MassVis.Business.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MassVis.Web.ViewModels;

// Only demonstration values; no approved density, price, or capacity parameter.
public sealed class CalculationPreviewViewModel
{
    public decimal GridCellSideMetres { get; set; } = 5m;
    public int FullCells { get; set; } = 8;
    public int HalfCells { get; set; } = 2;
    public decimal EffectiveHeightMetres { get; set; } = 2m;
    public decimal TruckBedCapacityCubicMetres { get; set; } = 12m;
    public decimal FillPercentage { get; set; } = 75m;
    public decimal DensityTonnesPerCubicMetre { get; set; } = 1.6m;
    public decimal UnitPriceSekPerTonne { get; set; } = 200m;

    [BindNever]
    public CalculationPreviewResult? Result { get; set; }

    public CalculationPreviewInput ToInput() =>
        new(GridCellSideMetres, FullCells, HalfCells, EffectiveHeightMetres,
            TruckBedCapacityCubicMetres, FillPercentage, DensityTonnesPerCubicMetre, UnitPriceSekPerTonne);
}
