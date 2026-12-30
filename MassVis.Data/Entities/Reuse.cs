using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Reuse
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StockMovementId { get; set; }
    public Guid? NeedId { get; set; }
    public string DestinationProject { get; set; } = "";
    public Guid? MaterialPriceId { get; set; }
    public decimal? UnitPriceSekAtReuse { get; set; }
    public QuantityUnit Unit { get; set; }
    public DateTimeOffset ReusedAt { get; set; }
}
