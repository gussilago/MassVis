using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IPickupSiteService
{
    Task<IReadOnlyList<PickupSite>> GetSitesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PickupZone>> GetZonesAsync(Guid pickupSiteId, CancellationToken cancellationToken = default);
}
