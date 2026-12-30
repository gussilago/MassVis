using MassVis.Business.Interfaces;
using MassVis.Data.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MassVis.Web.Security;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireFeatureAttribute : TypeFilterAttribute
{
    public RequireFeatureAttribute(FeatureCode feature) : base(typeof(FeatureAccessFilter))
    {
        Arguments = new object[] { feature };
    }
}

public sealed class FeatureAccessFilter
    : IAuthorizationFilter
{
    private readonly FeatureCode _feature;
    private readonly IConfigurationService _configuration;
    private readonly IAuditService _audit;

    public FeatureAccessFilter(FeatureCode feature, IConfigurationService configuration, IAuditService audit)
    {
        _feature = feature;
        _configuration = configuration;
        _audit = audit;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var actor = context.HttpContext.User.GetActor();
        if (actor is null) { context.Result = new ChallengeResult(); return; }

        if (!_configuration.CanAccess(actor.Role, _feature))
        {
            _audit.Record(actor, AuditAction.AccessDenied, "Feature", _feature.ToString(),
                context.HttpContext.TraceIdentifier, "Denied");
            context.Result = new ForbidResult();
        }
    }
}
