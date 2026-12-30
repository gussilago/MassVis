using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Measurement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? TransportTripId { get; set; }
    public Guid? DeliveryId { get; set; }
    public Guid? InventorySurveyId { get; set; }
    public Guid? StockMovementId { get; set; }
    public MeasurementMethodCode Method { get; set; }
    public string? MethodDescription { get; set; }
    public decimal? Quantity { get; set; }
    public QuantityUnit Unit { get; set; }
    public decimal? LowerBound { get; set; }
    public decimal? UpperBound { get; set; }
    public decimal? DensityTonnesPerCubicMetre { get; set; }
    public decimal? TruckBedCapacityCubicMetres { get; set; }
    public decimal? FillPercentage { get; set; }
    public MeasurementQuality Quality { get; set; }
    public MeasurementVerification Verification { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public string RecordedByUserId { get; set; } = "";
    public string? SourceReference { get; set; }
    public Guid? SupersedesMeasurementId { get; set; }
}
