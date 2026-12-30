using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class ZoneMaterialType
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StorageZoneId { get; set; }
    public Guid MaterialTypeId { get; set; }
}
