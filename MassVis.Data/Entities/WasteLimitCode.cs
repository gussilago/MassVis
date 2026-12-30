using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class WasteLimitCode
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WasteLimitId { get; set; }
    public Guid WasteCodeId { get; set; }
}
