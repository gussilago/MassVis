using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class TransportTrip
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TransportOrderId { get; set; }
    public Guid? VehicleId { get; set; }
    public string DriverId { get; set; } = "";
    public TripStatus Status { get; set; }
    public DateTimeOffset? PickedUpAt { get; set; }
    public DateTimeOffset? DeliveredAt { get; set; }
    public Guid? ActualPickupZoneId { get; set; }
    public Guid? ActualStorageZoneId { get; set; }
    public string? Deviation { get; set; }
}
