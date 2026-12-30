using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class SamplingRequirement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? DeliveryId { get; set; }
    public Guid? PickupZoneId { get; set; }
    public SamplingClass SamplingClass { get; set; }
    public string? AdditionalRequirements { get; set; }
    public Guid? RepresentativeSampleId { get; set; }
    public string? RiskAssessmentReference { get; set; }
}
