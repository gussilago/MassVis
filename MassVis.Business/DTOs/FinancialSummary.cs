namespace MassVis.Business.DTOs;

public sealed record FinancialSummary(decimal? EstimatedInventoryValueSek, decimal? EstimatedReuseSavingsSek,
    decimal? VerifiedReuseQuantityTonnes);
