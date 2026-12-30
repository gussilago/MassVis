using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IStatisticsService
{
    Task<FinancialSummary> GetFinancialSummaryAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
}
