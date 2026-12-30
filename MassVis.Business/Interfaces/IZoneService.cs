using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IZoneService
{
    Task<IReadOnlyList<StorageZone>> GetStorageZonesAsync(Guid facilityId, CancellationToken cancellationToken = default);
    Task SaveLayoutAsync(FacilityLayout layout, IReadOnlyList<ZoneCell> cells, IReadOnlyList<ZoneBoundary> boundaries, Actor actor, CancellationToken cancellationToken = default);
}
