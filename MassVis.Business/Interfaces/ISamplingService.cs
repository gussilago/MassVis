using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface ISamplingService
{
    Task<Guid> RecordSampleAsync(Sample sample, Actor actor, CancellationToken cancellationToken = default);
    Task RecordResultAsync(SampleResult result, Actor actor, CancellationToken cancellationToken = default);
}
