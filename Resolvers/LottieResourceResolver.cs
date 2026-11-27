using Microsoft.Maui.Controls;
using ResourcesLib.Extensions;
using ResourcesLib.Models;

namespace ResourcesLib.Resolvers;

/// <summary>
/// Resolves renderer-neutral Lottie settings from application overrides and a component defaults dictionary.
/// </summary>
public static class LottieResourceResolver
{
    /// <summary>
    /// Resolves the complete settings for an animation. Resource keys are checked in the supplied order.
    /// Application settings take precedence over defaults; unset properties inherit from defaults or arguments.
    /// </summary>
    /// <param name="resourceKey">Primary resource key used for validation and exception messages.</param>
    /// <param name="defaultResources">Optional dictionary containing component-specific default settings.</param>
    /// <param name="defaultSource">Fallback animation path when neither application nor dictionary settings define a source.</param>
    /// <param name="defaultRestingProgress">Fallback normalized idle position, from zero to one.</param>
    /// <param name="defaultModifiers">Fallback renderer-specific modifiers.</param>
    /// <param name="defaultSpeed">Fallback playback speed multiplier; must be positive and finite.</param>
    /// <param name="defaultIsReversed">Fallback playback direction.</param>
    /// <param name="applicationResourceKeys">Ordered application resource keys. Defaults to the primary key.</param>
    /// <param name="defaultResourceKeys">Ordered keys to search in the defaults dictionary. Defaults to the primary key.</param>
    /// <param name="mergeModifiers">
    /// Optional callback that combines fallback modifiers with default and application modifiers.
    /// When omitted, the first non-null value wins in application, dictionary, fallback order.
    /// </param>
    /// <returns>A new settings object containing the resolved values.</returns>
    /// <exception cref="ArgumentException">Thrown when the key or a supplied default source is blank.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when resting progress or speed is outside its valid range.</exception>
    public static LottieResourceSettings GetSettings(
        this string resourceKey,
        ResourceDictionary? defaultResources = null,
        string? defaultSource = null,
        double defaultRestingProgress = 0d,
        object? defaultModifiers = null,
        double defaultSpeed = 1d,
        bool defaultIsReversed = false,
        IEnumerable<string>? applicationResourceKeys = null,
        IEnumerable<string>? defaultResourceKeys = null,
        Func<object?, object?, object?>? mergeModifiers = null) => resourceKey.GetSettingsWithResources(
            defaultResources,
            defaultSource,
            defaultRestingProgress,
            defaultModifiers,
            defaultSpeed,
            defaultIsReversed,
            applicationResourceKeys,
            defaultResourceKeys,
            mergeModifiers,
            Application.Current?.Resources);

    /// <summary>
    /// Resolves settings against an explicit application resource dictionary for deterministic tests.
    /// </summary>
    internal static LottieResourceSettings GetSettingsWithResources(
        this string resourceKey,
        ResourceDictionary? defaultResources = null,
        string? defaultSource = null,
        double defaultRestingProgress = 0d,
        object? defaultModifiers = null,
        double defaultSpeed = 1d,
        bool defaultIsReversed = false,
        IEnumerable<string>? applicationResourceKeys = null,
        IEnumerable<string>? defaultResourceKeys = null,
        Func<object?, object?, object?>? mergeModifiers = null,
        ResourceDictionary? applicationResources = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceKey);

        if (defaultSource is not null) ArgumentException.ThrowIfNullOrWhiteSpace(defaultSource);
        if (!double.IsFinite(defaultRestingProgress)
            || defaultRestingProgress is < 0d or > 1d) throw new ArgumentOutOfRangeException(nameof(defaultRestingProgress));
        if (!double.IsFinite(defaultSpeed) || defaultSpeed <= 0d) throw new ArgumentOutOfRangeException(nameof(defaultSpeed));

        object? applicationValue = (applicationResourceKeys ?? new[] { resourceKey }).FindFirstUsableApplicationValue(applicationResources);
        object? defaultValue = defaultResources.FindFirstDefaultValue(defaultResourceKeys ?? new[] { resourceKey });

        LottieResourceSettings? configured = applicationValue as LottieResourceSettings;
        LottieResourceSettings? defaults = defaultValue as LottieResourceSettings;

        string? source = applicationValue is string sourceOverride && !string.IsNullOrWhiteSpace(sourceOverride)
            ? sourceOverride
            : !string.IsNullOrWhiteSpace(configured?.Source)
                ? configured.Source
                : !string.IsNullOrWhiteSpace(defaults?.Source)
                    ? defaults.Source
                    : defaultSource;

        object? modifiers = mergeModifiers is null
            ? configured?.Modifiers ?? defaults?.Modifiers ?? defaultModifiers
            : mergeModifiers(defaultModifiers, mergeModifiers(defaults?.Modifiers, configured?.Modifiers));

        return new LottieResourceSettings
        {
            Source = source,
            Modifiers = modifiers,
            RestingProgress = configured?.RestingProgress ?? defaults?.RestingProgress ?? defaultRestingProgress,
            Speed = configured?.Speed ?? defaults?.Speed ?? defaultSpeed,
            IsReversed = configured?.IsReversed ?? defaults?.IsReversed ?? defaultIsReversed
        };
    }

    /// <summary>
    /// Resolves an animation source using the same application and defaults precedence as <see cref="GetSettings"/>.
    /// </summary>
    /// <param name="resourceKey">Primary resource key.</param>
    /// <param name="defaultResources">Optional dictionary containing the component defaults.</param>
    /// <param name="defaultSource">Fallback animation path.</param>
    /// <param name="applicationResourceKeys">Optional ordered application resource keys.</param>
    /// <param name="defaultResourceKeys">Optional ordered keys to search in the defaults dictionary.</param>
    /// <returns>The resolved source path.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no non-empty animation source is available.</exception>
    public static string GetSource(
        string resourceKey,
        ResourceDictionary? defaultResources = null,
        string? defaultSource = null,
        IEnumerable<string>? applicationResourceKeys = null,
        IEnumerable<string>? defaultResourceKeys = null)
    {
        LottieResourceSettings settings = resourceKey.GetSettings(
            defaultResources,
            defaultSource,
            applicationResourceKeys: applicationResourceKeys,
            defaultResourceKeys: defaultResourceKeys);

        return settings.Source ?? throw new InvalidOperationException($"No Lottie source is configured for resource '{resourceKey}'.");
    }

    private static object? FindFirstUsableApplicationValue(this IEnumerable<string> keys, ResourceDictionary? applicationResources)
    {
        foreach (string key in keys)
        {
            if (string.IsNullOrWhiteSpace(key)
                || !applicationResources.TryFindResource(key, out object? value)) continue;
            if (value is string source && !string.IsNullOrWhiteSpace(source)) return source;
            if (value is LottieResourceSettings) return value;
        }

        return null;
    }

    private static object? FindFirstDefaultValue(this ResourceDictionary? dictionary, IEnumerable<string> keys)
    {
        foreach (string key in keys)
        {
            if (string.IsNullOrWhiteSpace(key) || !dictionary.TryFindResource(key, out object? value)) continue;
            if (value is LottieResourceSettings) return value;
        }

        return null;
    }
}
