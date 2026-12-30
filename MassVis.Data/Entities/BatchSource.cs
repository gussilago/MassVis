using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class BatchSource
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MaterialBatchId { get; set; }
    public Guid SourceBatchId { get; set; }
    public decimal? Quantity { get; set; }
    public QuantityUnit Unit { get; set; }
}
