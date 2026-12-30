using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class TransportOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PickupZoneId { get; set; }
    public Guid DestinationFacilityId { get; set; }
    public Guid? DestinationStorageZoneId { get; set; }
    public Guid MaterialTypeId { get; set; }
    public Guid? WasteCodeId { get; set; }
    public Guid? NeedId { get; set; }
    public string? AssignedDriverId { get; set; }
    public OrderStatus Status { get; set; }
    public DateOnly PlannedDate { get; set; }
    public string? Instructions { get; set; }
}
