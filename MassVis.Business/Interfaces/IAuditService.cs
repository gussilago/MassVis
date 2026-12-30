using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

public interface IAuditService
{
    void Record(Actor actor, AuditAction action, string targetType, string targetId, string correlationId,
        string outcome = "Succeeded", string? oldValue = null, string? newValue = null);
    IReadOnlyList<AuditEntry> Search(Actor actor, AuditQuery query);
}
