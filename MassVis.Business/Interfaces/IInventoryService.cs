using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IInventoryService
{
    Task<IReadOnlyList<InventorySummary>> GetBalancesAsync(Guid facilityId, CancellationToken cancellationToken = default);
    Task RecordMovementAsync(StockMovement movement, Actor actor, CancellationToken cancellationToken = default);
    Task ReconcileAsync(InventoryAdjustment adjustment, Actor actor, CancellationToken cancellationToken = default);
}
