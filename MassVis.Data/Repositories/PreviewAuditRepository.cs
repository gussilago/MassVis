using MassVis.Data.Entities;
using MassVis.Data.Interfaces;

namespace MassVis.Data.Repositories;

// Development memory only. Replace with persistent append-only audit storage.
public sealed class PreviewAuditRepository : IAuditRepository
{
    private readonly object _gate = new();
    private readonly List<AuditEntry> _entries = new();

    public void Append(AuditEntry entry)
    {
        lock (_gate) { _entries.Add(entry); }
    }

    public IReadOnlyList<AuditEntry> ReadAll()
    {
        lock (_gate) { return _entries.ToArray(); }
    }
}
