using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Immutable event. Storage does not expose edit or delete operations.
public sealed record AuditEntry(
    Guid Id,
    DateTimeOffset OccurredAt,
    string ActorId,
    string ActorName,
    string ActorRole,
    AuditAction Action,
    string TargetType,
    string TargetId,
    string Outcome,
    string? OldValue,
    string? NewValue,
    string CorrelationId,
    // Snapshot at event time; Swedish is always the primary administrative language.
    string? SecondaryLanguage = null);
