using System.Globalization;
using System.Resources;
using MassVis.Business.Services;

namespace MassVis.Web.Localization;

// Audit labels are rendered using the event's recorded language, not the viewer's
// current preference. Identifiers and user-entered values remain unchanged.
public static class AuditText
{
    private static readonly ResourceManager Resources =
        new("MassVis.Web.Resources.UiText", typeof(UiText).Assembly);

    public static string SwedishTarget(string target) =>
        Resources.GetString("Audit.Target." + target, CultureInfo.GetCultureInfo("sv")) ?? target;

    public static string? Secondary(string key, string? language)
    {
        if (!LanguagePolicy.IsMinorityLanguage(language)) return null;

        // Do not label a Swedish fallback as a minority-language translation.
        return Resources.GetResourceSet(CultureInfo.GetCultureInfo(language!), true, false)?.GetString(key);
    }
}
