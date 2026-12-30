using MassVis.Data.Enums;

namespace MassVis.Business.DTOs;

public sealed record AuditQuery(string? Actor = null, string? Target = null, AuditAction? Action = null,
    DateTimeOffset? From = null, DateTimeOffset? To = null);
