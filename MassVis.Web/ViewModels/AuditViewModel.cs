using MassVis.Business.DTOs;
using MassVis.Data.Entities;

namespace MassVis.Web.ViewModels;

public sealed record AuditViewModel(AuditQuery Query, IReadOnlyList<AuditEntry> Entries);
