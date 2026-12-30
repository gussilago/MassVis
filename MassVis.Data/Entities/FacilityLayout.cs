using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class FacilityLayout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FacilityId { get; set; }
    public string? MapReference { get; set; }
    public decimal? GridCellSizeMetres { get; set; }
    public int Version { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
