using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Delivery
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? TransportTripId { get; set; }
    public Guid FacilityId { get; set; }
    public Guid? StorageZoneId { get; set; }
    public Guid MaterialTypeId { get; set; }
    public Guid? WasteCodeId { get; set; }
    public Guid? NeedId { get; set; }
    public MaterialStatus Status { get; set; }
    public DateTimeOffset ReceivedAt { get; set; }
    public Guid? ApprovalId { get; set; }
}
