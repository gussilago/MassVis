using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IFacilityService
{
    Task<IReadOnlyList<Facility>> GetFacilitiesAsync(CancellationToken cancellationToken = default);
    Task<Facility?> GetFacilityAsync(Guid facilityId, CancellationToken cancellationToken = default);
}
