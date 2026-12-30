using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class Approval
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TargetType { get; set; } = "";
    public Guid TargetId { get; set; }
    public ApprovalStatus Status { get; set; }
    public string? Reason { get; set; }
    public DateTimeOffset? DecidedAt { get; set; }
    public string? DecidedByUserId { get; set; }
}
