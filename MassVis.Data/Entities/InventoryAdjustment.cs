using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class InventoryAdjustment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PileId { get; set; }
    public Guid InventorySurveyId { get; set; }
    public Guid? ApprovalId { get; set; }
    public string Reason { get; set; } = "";
    public DateTimeOffset RecordedAt { get; set; }
    public string RecordedByUserId { get; set; } = "";
}
