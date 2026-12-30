using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class ZoneCell
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StorageZoneId { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
    public CellPart Part { get; set; }
}
