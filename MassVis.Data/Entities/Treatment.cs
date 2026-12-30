using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Treatment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FacilityId { get; set; }
    public string Description { get; set; } = "";
    public DateTimeOffset PerformedAt { get; set; }
    public string PerformedByUserId { get; set; } = "";
}
