using MassVis.Data.Enums;

namespace MassVis.Business.DTOs;

public sealed record InventorySummary(Guid PileId, decimal? Quantity, QuantityUnit Unit,
    decimal? LowerBound, decimal? UpperBound, bool HasUnknownMeasurements);
