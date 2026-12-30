using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface ITransportService
{
    Task<IReadOnlyList<TransportOrder>> GetOrdersAsync(Actor actor, CancellationToken cancellationToken = default);
    Task<Guid> RegisterPickupAsync(Guid orderId, Guid pickupZoneId, Actor actor, CancellationToken cancellationToken = default);
    Task RegisterDeliveryAsync(Guid tripId, Guid storageZoneId, Actor actor, CancellationToken cancellationToken = default);
}
