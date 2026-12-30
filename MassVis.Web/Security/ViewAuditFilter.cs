using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MassVis.Web.Security;

// Preview coverage: authenticated MVC page views only. Future services must also
// audit reads of individual records and exports, with stable resource IDs.
public sealed class ViewAuditFilter : IAsyncActionFilter
{
    private readonly IAuditService _audit;

    public ViewAuditFilter(IAuditService audit)
    {
        _audit = audit;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var result = await next();
        if (result.Exception is not null || result.Canceled || result.Result is not ViewResult
            || !HttpMethods.IsGet(context.HttpContext.Request.Method)) return;

        var actor = context.HttpContext.User.GetActor();
        if (actor is null || context.ActionDescriptor is not ControllerActionDescriptor action) return;

        var operation = context.ActionArguments.TryGetValue("operation", out var value) ? value?.ToString() : null;
        var target = action.ControllerName + "/" + action.ActionName + (operation is null ? "" : "/" + operation);
        _audit.Record(actor, AuditAction.View, "Page", target, context.HttpContext.TraceIdentifier);
    }
}
