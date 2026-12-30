namespace MassVis.Business.DTOs;

// Explicit demonstration inputs; no municipality-specific defaults in the engine.
public sealed record CalculationPreviewInput(
    decimal GridCellSideMetres,
    int FullCells,
    int HalfCells,
    decimal EffectiveHeightMetres,
    decimal TruckBedCapacityCubicMetres,
    decimal FillPercentage,
    decimal DensityTonnesPerCubicMetre,
    decimal UnitPriceSekPerTonne);
