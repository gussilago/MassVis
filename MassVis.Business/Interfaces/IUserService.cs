using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IUserService
{
    Task<IReadOnlyList<UserProfile>> GetUsersAsync(Actor actor, CancellationToken cancellationToken = default);
}
