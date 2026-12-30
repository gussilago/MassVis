using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IMeasurementService
{
    Task<Guid> RecordAsync(Measurement measurement, Actor actor, CancellationToken cancellationToken = default);
    Task VerifyAsync(Guid measurementId, Actor actor, CancellationToken cancellationToken = default);
}
