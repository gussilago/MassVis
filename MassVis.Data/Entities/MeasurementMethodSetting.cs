using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class MeasurementMethodSetting
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public MeasurementMethodCode Method { get; set; }
    public bool IsEnabled { get; set; }
}
