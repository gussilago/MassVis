using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class WorkflowSetting
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool RequireMeasurementBeforeDelivery { get; set; }
}
