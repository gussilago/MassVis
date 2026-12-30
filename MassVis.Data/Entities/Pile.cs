using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Pile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StorageZoneId { get; set; }
    public string Name { get; set; } = "";
    public Guid MaterialTypeId { get; set; }
    public StoragePurpose Purpose { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
}
