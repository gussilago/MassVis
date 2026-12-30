using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class MaterialPrice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MaterialTypeId { get; set; }
    public QuantityUnit Unit { get; set; }
    public decimal PriceSek { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveUntil { get; set; }
    public string? Source { get; set; }
}
