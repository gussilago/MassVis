using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
public interface IReportService
{
    Task<ReportData> GetReportAsync(string reportType, DateOnly from, DateOnly to, Actor actor, CancellationToken cancellationToken = default);
    Task<byte[]> GeneratePdfAsync(ReportData report, Actor actor, CancellationToken cancellationToken = default);
}
