using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IApprovalService
{
    Task DecideAsync(Guid approvalId, ApprovalStatus status, string reason, Actor actor, CancellationToken cancellationToken = default);
}
