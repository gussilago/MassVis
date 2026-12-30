using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class WasteLimit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FacilityId { get; set; }
    public string Name { get; set; } = "";
    public int CalendarYear { get; set; }
    public decimal MaximumTonnes { get; set; }
}
