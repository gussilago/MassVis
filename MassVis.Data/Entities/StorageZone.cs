using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class StorageZone
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FacilityId { get; set; }
    public Guid FacilityLayoutId { get; set; }
    public string Name { get; set; } = "";
    public decimal? EstimatedCapacityCubicMetres { get; set; }
    public bool IsActive { get; set; } = true;
}
