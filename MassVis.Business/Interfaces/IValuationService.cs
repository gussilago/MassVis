using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IValuationService
{
    Task<IReadOnlyList<MaterialPrice>> GetPricesAsync(CancellationToken cancellationToken = default);
    Task SetPriceAsync(MaterialPrice price, Actor actor, CancellationToken cancellationToken = default);
}
