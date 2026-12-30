using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface INeedService
{
    Task<IReadOnlyList<Need>> GetOpenNeedsAsync(CancellationToken cancellationToken = default);
    Task RecordReuseAsync(Reuse reuse, Actor actor, CancellationToken cancellationToken = default);
}
