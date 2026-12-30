using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class MaterialType
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public QuantityUnit DefaultUnit { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }
}
