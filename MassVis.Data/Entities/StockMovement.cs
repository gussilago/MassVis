using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class StockMovement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MaterialBatchId { get; set; }
    public Guid? FromPileId { get; set; }
    public Guid? ToPileId { get; set; }
    public Guid? DeliveryId { get; set; }
    public Guid? MeasurementId { get; set; }
    public Guid? TreatmentId { get; set; }
    public Guid? InventoryAdjustmentId { get; set; }
    public decimal? AllocatedQuantity { get; set; }
    public QuantityUnit Unit { get; set; }
    public MovementType MovementType { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string RecordedByUserId { get; set; } = "";
}
