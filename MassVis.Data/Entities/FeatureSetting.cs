using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class FeatureSetting
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public FeatureCode Feature { get; set; }
    public bool IsEnabled { get; set; }
}
