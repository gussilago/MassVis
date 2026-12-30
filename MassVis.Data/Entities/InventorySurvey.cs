using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class InventorySurvey
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PileId { get; set; }
    public DateTimeOffset SurveyedAt { get; set; }
    public string SurveyedByUserId { get; set; } = "";
    public string? Notes { get; set; }
}
