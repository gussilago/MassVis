namespace MassVis.Business.DTOs;

public sealed record ReportData(string Title, DateTimeOffset GeneratedAt, IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyList<string>> Rows);
