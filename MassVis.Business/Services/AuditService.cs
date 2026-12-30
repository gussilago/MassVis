using MassVis.Business.DTOs;
using MassVis.Business.Interfaces;
using MassVis.Data.Entities;
using MassVis.Data.Enums;
using MassVis.Data.Interfaces;

namespace MassVis.Business.Services;

public sealed class AuditService : IAuditService
{
    private readonly IAuditRepository _repository;

    public AuditService(IAuditRepository repository)
    {
        _repository = repository;
    }

    public void Record(Actor actor, AuditAction action, string targetType, string targetId, string correlationId,
        string outcome = "Succeeded", string? oldValue = null, string? newValue = null)
    {
        _repository.Append(new AuditEntry(Guid.NewGuid(), DateTimeOffset.UtcNow, actor.UserId,
            actor.Name, actor.Role.ToString(), action, targetType, targetId, outcome,
            oldValue, newValue, correlationId, LanguagePolicy.SecondaryLanguageFor(actor)));
    }

    public IReadOnlyList<AuditEntry> Search(Actor actor, AuditQuery query)
    {
        if (!RoleAccess.Allows(actor.Role, FeatureCode.Audit))
            throw new UnauthorizedAccessException();

        static bool Contains(string value, string? term) =>
            string.IsNullOrWhiteSpace(term) || value.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase);

        return _repository.ReadAll()
            .Where(x => (Contains(x.ActorId, query.Actor) || Contains(x.ActorName, query.Actor))
                && (Contains(x.TargetType, query.Target) || Contains(x.TargetId, query.Target)
                    || Contains(x.OldValue ?? "", query.Target) || Contains(x.NewValue ?? "", query.Target))
                && (!query.Action.HasValue || x.Action == query.Action.Value)
                && (!query.From.HasValue || x.OccurredAt >= query.From.Value)
                && (!query.To.HasValue || x.OccurredAt <= query.To.Value))
            .OrderByDescending(x => x.OccurredAt).ToArray();
    }
}
