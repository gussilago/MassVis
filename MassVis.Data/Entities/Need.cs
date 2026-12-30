using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Need
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MaterialTypeId { get; set; }
    public string ProjectName { get; set; } = "";
    public decimal RequiredQuantity { get; set; }
    public QuantityUnit Unit { get; set; }
    public DateOnly RequiredBy { get; set; }
    public NeedStatus Status { get; set; }
}
