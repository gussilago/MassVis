using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class ZoneBoundary
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StorageZoneId { get; set; }
    public int StartRow { get; set; }
    public int StartColumn { get; set; }
    public int EndRow { get; set; }
    public int EndColumn { get; set; }
    public BoundaryType BoundaryType { get; set; }
    public decimal? HeightMetres { get; set; }
}
