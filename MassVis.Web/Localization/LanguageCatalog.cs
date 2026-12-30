using MassVis.Business.Services;
using MassVis.Data.Enums;

namespace MassVis.Web.Localization;

// A catalogue entry is not a promise that a complete translation exists.
public sealed record LanguageOption(string Code, string Name, bool NationalMinorityLanguage, bool PreviewAvailable, bool RightToLeft = false);

public static class LanguageCatalog
{
    public static IReadOnlyList<LanguageOption> All { get; } = Array.AsReadOnly(new LanguageOption[]
    {
        new("sv", "Svenska", false, true),
        new("en", "English", false, true),
        new("fi", "Suomi", true, true),
        new("fit", "Meänkieli", true, false),
        new("yi", "ייִדיש (Jiddisch)", true, false, true),
        new("se", "Davvisámegiella (Nordsamiska)", true, false),
        new("smj", "Julevsámegiella (Lulesamiska)", true, false),
        new("sma", "Åarjelsaemien (Sydsamiska)", true, false),
        new("rom", "Romani chib (varieteter utreds)", true, false),
        new("pl", "Polski", false, true),
        new("ro", "Română", false, false),
        new("so", "Soomaali", false, false),
        new("ar", "العربية", false, false, true),
        new("de", "Deutsch", false, false),
        new("fr", "Français", false, false),
        new("es", "Español", false, false),
        new("ru", "Русский", false, false)
    });

    public static IEnumerable<LanguageOption> ForRole(UserRole role) =>
        All.Where(x => LanguagePolicy.IsAllowed(role, x.Code));

    public static bool IsAvailable(UserRole role, string? code) =>
        ForRole(role).Any(x => x.PreviewAvailable && x.Code == code);
}
