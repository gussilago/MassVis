using MassVis.Business.DTOs;
using MassVis.Data.Entities;
using MassVis.Data.Enums;

namespace MassVis.Business.Interfaces;

// Provisional contract, not yet registered in dependency injection.
// Implementations must set ReportData.SecondaryLanguage using LanguagePolicy.SecondaryLanguageFor(actor)
// when the report is requested. Render Swedish first and the snapshotted minority language second,
// without duplicating quantities or changing the source record. Audit exports use the same policy.
public interface IReportService
{
    Task<ReportData> GetReportAsync(string reportType, DateOnly from, DateOnly to, Actor actor, CancellationToken cancellationToken = default);
    Task<byte[]> GeneratePdfAsync(ReportData report, Actor actor, CancellationToken cancellationToken = default);
}
