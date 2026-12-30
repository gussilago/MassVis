namespace MassVis.Business.DTOs;

public sealed record ReportData(string Title, DateTimeOffset GeneratedAt, IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyList<string>> Rows,
    // The future renderer must produce Swedish plus this minority language if present.
    string? SecondaryLanguage = null);
