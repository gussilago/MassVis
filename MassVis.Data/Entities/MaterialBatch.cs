using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class MaterialBatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MaterialTypeId { get; set; }
    public Guid? WasteCodeId { get; set; }
    public Guid? DeliveryId { get; set; }
    public Guid? TreatmentId { get; set; }
    public MaterialStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
