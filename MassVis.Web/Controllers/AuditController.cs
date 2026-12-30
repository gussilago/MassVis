using System.Globalization;
using MassVis.Business.DTOs;
using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using MassVis.Web.Security;
using MassVis.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MassVis.Web.Controllers;

[RequireFeature(FeatureCode.Audit)]
public sealed class AuditController : Controller
{
    private readonly IAuditService _audit;

    public AuditController(IAuditService audit)
    {
        _audit = audit;
    }

    [HttpGet]
    public IActionResult Index([FromQuery] string? actor, [FromQuery] string? target,
        [FromQuery(Name = "event")] AuditAction? eventType, [FromQuery] string? from, [FromQuery] string? to)
    {
        if (!ModelState.IsValid || (eventType.HasValue && !Enum.IsDefined(eventType.Value))) return BadRequest();
        if (!TryUtc(from, out var fromUtc) || !TryUtc(to, out var toUtc)) return BadRequest();
        if (fromUtc.HasValue && toUtc.HasValue && fromUtc > toUtc) return BadRequest();
        var query = new AuditQuery(actor, target, eventType, fromUtc, toUtc);
        return View(new AuditViewModel(query, _audit.Search(User.RequireActor(), query)));
    }

    private static bool TryUtc(string? input, out DateTimeOffset? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(input)) return true;
        if (!DateTimeOffset.TryParseExact(input, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var parsed)) return false;
        result = parsed;
        return true;
    }
}
