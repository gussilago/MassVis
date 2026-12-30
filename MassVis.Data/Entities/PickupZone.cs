using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class PickupZone
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PickupSiteId { get; set; }
    public string Name { get; set; } = "";
    public string? LocationReference { get; set; }
    public bool IsActive { get; set; } = true;
}
