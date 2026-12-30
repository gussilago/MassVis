using MassVis.Business.DTOs;
using MassVis.Data.Enums;

namespace MassVis.Business.Services;

// Language capability is independent of feature access and nationality.
// A planned language must also have reviewed translations before it can be enabled.
public static class LanguagePolicy
{
    public const string PrimaryLanguage = "sv";

    public static bool IsMinorityLanguage(string? code) =>
        code is "fi" or "fit" or "yi" or "se" or "smj" or "sma" or "rom";

    public static bool IsDriverLanguage(string? code) =>
        code is "en" or "pl" or "ro" or "so" or "ar" or "de" or "fr" or "es" or "ru";

    public static bool IsAllowed(UserRole role, string? code) =>
        Enum.IsDefined(role) && (code == PrimaryLanguage || IsMinorityLanguage(code)
            || (role == UserRole.Driver && IsDriverLanguage(code)));

    // Administrative records always use Swedish first. Only a recognized
    // minority-language working context adds a secondary administrative language.
    public static string? SecondaryLanguageFor(Actor actor) =>
        IsAllowed(actor.Role, actor.WorkingLanguage) && IsMinorityLanguage(actor.WorkingLanguage)
            ? actor.WorkingLanguage : null;
}
