using MassVis.Data.Entities;

namespace MassVis.Data.Interfaces;

public interface IAuditRepository
{
    void Append(AuditEntry entry);
    IReadOnlyList<AuditEntry> ReadAll();
}
