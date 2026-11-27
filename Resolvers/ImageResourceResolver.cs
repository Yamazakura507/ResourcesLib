using ResourcesLib.Extensions;
using System.Diagnostics.CodeAnalysis;

namespace ResourcesLib.Resolvers;

/// <summary>
/// Resolves MAUI image sources from application resources, library defaults or packaged files.
/// </summary>
public static class ImageResourceResolver
{
    /// <summary>
    /// Resolves an image by checking application resources first, then the supplied defaults
    /// dictionary, and finally the packaged fallback file.
    /// </summary>
    /// <param name="resourceKey">Primary resource key used in the defaults dictionary.</param>
    /// <param name="defaultFileName">Packaged image path used when no resource value can be resolved.</param>
    /// <param name="defaultResources">Optional dictionary containing the component or library defaults.</param>
    /// <param name="applicationResourceKeys">
    /// Optional ordered application keys. This can include compatibility aliases; when omitted,
    /// only <paramref name="resourceKey"/> is checked.
    /// </param>
    /// <returns>An image source resolved from an application override, a default resource or the fallback file.</returns>
    /// <exception cref="ArgumentException">Thrown when the primary key or fallback file path is blank.</exception>
    public static ImageSource Get(
        string resourceKey,
        string defaultFileName,
        ResourceDictionary? defaultResources = null,
        IEnumerable<string>? applicationResourceKeys = null)
    {
        object value = resourceKey.ResolveResourceValue(
            defaultFileName,
            defaultResources,
            applicationResourceKeys,
            Application.Current?.Resources);

        if (value.TryCreateImageSource(out ImageSource? source)) return source;

        throw new InvalidOperationException($"Image resource '{resourceKey}' does not contain a supported image value.");
    }

    /// <summary>
    /// Resolves the resource value without creating a MAUI ImageSource.
    /// Application values take precedence over defaults, followed by the normalized packaged file path.
    /// </summary>
    /// <param name="resourceKey">Primary key used in the defaults dictionary.</param>
    /// <param name="defaultFileName">Packaged fallback image path.</param>
    /// <param name="defaultResources">Optional defaults dictionary.</param>
    /// <param name="applicationResourceKeys">Optional ordered application keys.</param>
    /// <param name="applicationResources">Optional explicit application resource dictionary.</param>
    /// <returns>The selected ImageSource, normalized file path, or resource file name.</returns>
    internal static object ResolveResourceValue(
        this string resourceKey,
        string defaultFileName,
        ResourceDictionary? defaultResources = null,
        IEnumerable<string>? applicationResourceKeys = null,
        ResourceDictionary? applicationResources = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultFileName);

        ResourceDictionary? appResources = applicationResources ?? Application.Current?.Resources;
        IEnumerable<string> keys = applicationResourceKeys ?? new[] { resourceKey };

        foreach (string key in keys)
        {
            if (string.IsNullOrWhiteSpace(key)) continue;
            if (appResources.TryFindResource(key, out object? value)
                && value.TryNormalizeImageResource(out object? normalizedValue)) return normalizedValue!;
        }

        if (defaultResources.TryFindResource(resourceKey, out object? defaultValue)
            && defaultValue.TryNormalizeImageResource(out object? normalizedDefaultValue)) return normalizedDefaultValue!;

        return defaultFileName.NormalizeImageFileName();
    }

    private static bool TryNormalizeImageResource(this object? value, out object? normalizedValue)
    {
        switch (value)
        {
            case string fileName when !string.IsNullOrWhiteSpace(fileName):
                normalizedValue = fileName.NormalizeImageFileName();

                return true;
            case ImageSource source:
                normalizedValue = source;

                return true;
            default:
                normalizedValue = null;

                return false;
        }
    }

    /// <summary>
    /// Converts a supported resource value to an image source.
    /// Supported values are ImageSource instances and non-empty file-name strings.
    /// </summary>
    /// <param name="value">Resource value to convert.</param>
    /// <param name="imageSource">Receives the converted image source when conversion succeeds.</param>
    /// <returns>True when the value represents a supported image source.</returns>
    public static bool TryCreateImageSource(this object? value, [NotNullWhen(true)] out ImageSource? imageSource)
    {
        imageSource = value switch
        {
            FileImageSource { File: { } file } when !string.IsNullOrWhiteSpace(file) => ImageSource.FromFile(file.NormalizeImageFileName()),
            ImageSource source => source,
            string fileName when !string.IsNullOrWhiteSpace(fileName) => ImageSource.FromFile(fileName.NormalizeImageFileName()),
            _ => null
        };

        return imageSource != null;
    }

    /// <summary>
    /// Normalizes SVG file names to the PNG files generated by the MAUI image pipeline.
    /// </summary>
    /// <param name="fileName">Image path to normalize.</param>
    /// <returns>The PNG path for an SVG input, or the original path for any other extension.</returns>
    public static string NormalizeImageFileName(this string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return Path.GetExtension(fileName).Equals(".svg", StringComparison.OrdinalIgnoreCase)
            ? Path.ChangeExtension(fileName, ".png")
            : fileName;
    }
}
