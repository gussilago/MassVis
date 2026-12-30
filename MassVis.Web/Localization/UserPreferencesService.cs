using System.Collections.Concurrent;
using MassVis.Business.DTOs;

namespace MassVis.Web.Localization;

public sealed record UserPreferences(string Language, string ColourMode)
{
    public static UserPreferences Default { get; } = new("sv", "standard");
    public static bool IsValidColourMode(string? mode) => mode is "standard" or "high-contrast";
}

// Development adapter only. Preferences are per preview actor, not a global setting.
// Replace this store with persistent settings keyed by the real identity provider user ID.
public sealed class UserPreferencesService
{
    private readonly ConcurrentDictionary<string, UserPreferences> _preferences = new();

    public UserPreferences Get(Actor? actor)
    {
        if (actor is null || !_preferences.TryGetValue(actor.UserId, out var value))
            return UserPreferences.Default;

        // A role change must not preserve a language unavailable to the new role.
        return LanguageCatalog.IsAvailable(actor.Role, value.Language)
            ? value : value with { Language = UserPreferences.Default.Language };
    }

    public void Save(Actor actor, UserPreferences preferences)
    {
        if (!LanguageCatalog.IsAvailable(actor.Role, preferences.Language) ||
            !UserPreferences.IsValidColourMode(preferences.ColourMode))
            throw new ArgumentException("Unsupported presentation preferences.", nameof(preferences));

        _preferences[actor.UserId] = preferences;
    }
}
