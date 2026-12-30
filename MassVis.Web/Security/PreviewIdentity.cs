using System.Security.Claims;
using MassVis.Business.DTOs;
using MassVis.Data.Enums;

namespace MassVis.Web.Security;

public static class PreviewIdentity
{
    public static Actor? GetActor(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (user.Identity?.IsAuthenticated != true || id is null
            || !Enum.TryParse<UserRole>(role, out var parsed) || !Enum.IsDefined(parsed))
            return null;
        return new Actor(id, user.Identity.Name ?? id, parsed);
    }

    public static Actor RequireActor(this ClaimsPrincipal user) =>
        user.GetActor() ?? throw new UnauthorizedAccessException();
}
