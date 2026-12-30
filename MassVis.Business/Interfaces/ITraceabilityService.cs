using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface ITraceabilityService
{
    Task<IReadOnlyList<StockMovement>> GetHistoryAsync(Guid batchId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BatchSource>> GetOriginsAsync(Guid batchId, CancellationToken cancellationToken = default);
}
