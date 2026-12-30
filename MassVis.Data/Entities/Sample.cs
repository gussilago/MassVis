using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Sample
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? PickupZoneId { get; set; }
    public Guid? PileId { get; set; }
    public Guid? MaterialBatchId { get; set; }
    public SampleTarget Target { get; set; }
    public DateTimeOffset SampledAt { get; set; }
    public string SampledByUserId { get; set; } = "";
    public string? LocationReference { get; set; }
    public string? Description { get; set; }
}
