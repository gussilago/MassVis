using MassVis.Data.Enums;

namespace MassVis.Data.Entities;

// Preliminary domain contract; persistence mapping is deliberately deferred.
public class SampleResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SampleId { get; set; }
    public string Analyte { get; set; } = "";
    public decimal? Value { get; set; }
    public string Unit { get; set; } = "";
    public string? LaboratoryReference { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public string RecordedByUserId { get; set; } = "";
}
