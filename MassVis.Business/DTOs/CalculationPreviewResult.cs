namespace MassVis.Business.DTOs;

public sealed record CalculationPreviewResult(
    decimal ZoneAreaSquareMetres,
    decimal ZoneVolumeCubicMetres,
    decimal LoadVolumeCubicMetres,
    decimal LoadMassTonnes,
    decimal LoadValueSek);
