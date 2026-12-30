using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IWasteLimitService
{
    Task<IReadOnlyList<WasteLimit>> GetLimitsAsync(Guid facilityId, int year, CancellationToken cancellationToken = default);
}
