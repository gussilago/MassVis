using System.Collections.Concurrent;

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

    public UserPreferences Get(string? userId) =>
        userId is not null && _preferences.TryGetValue(userId, out var value)
            ? value : UserPreferences.Default;

    public void Save(string userId, UserPreferences preferences)
    {
        if (!LanguageCatalog.IsAvailable(preferences.Language) ||
            !UserPreferences.IsValidColourMode(preferences.ColourMode))
            throw new ArgumentException("Unsupported presentation preferences.", nameof(preferences));

        _preferences[userId] = preferences;
    }
}
