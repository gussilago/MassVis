using MassVis.Business.DTOs;
using MassVis.Calculations;

namespace MassVis.Business.Services;

// No database reads, writes or operational approvals. The preview uses the same
// F# functions that future domain services will call with validated inputs.
public static class CalculationPreviewService
{
    public static CalculationPreviewResult Calculate(CalculationPreviewInput input)
    {
        var area = ZoneCapacity.estimateArea(input.GridCellSideMetres, input.FullCells, input.HalfCells);
        var zoneVolume = ZoneCapacity.estimateVolume(area, input.EffectiveHeightMetres);
        var loadVolume = Measurement.volumeFromFill(input.TruckBedCapacityCubicMetres, input.FillPercentage);
        var loadMass = Measurement.estimateMass(loadVolume, input.DensityTonnesPerCubicMetre);
        var loadValue = Financial.estimateValue(loadMass, input.UnitPriceSekPerTonne);
        return new CalculationPreviewResult(area, zoneVolume, loadVolume, loadMass, loadValue);
    }
}
