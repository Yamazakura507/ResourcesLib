namespace ResourcesLib.Extensions;

/// <summary>
/// Provides shared lookup operations for MAUI resource dictionaries.
/// </summary>
public static class ResourceDictionaryExtensions
{
    /// <summary>
    /// Searches a resource dictionary and its merged dictionaries recursively.
    /// The dictionary itself is checked first, followed by merged dictionaries in reverse order.
    /// </summary>
    /// <param name="dictionary">Dictionary to search. A null dictionary is treated as an unsuccessful lookup.</param>
    /// <param name="key">Resource key to locate.</param>
    /// <param name="value">Receives the located value, or null when the key is not found.</param>
    /// <returns>True when the resource key is present in the dictionary hierarchy.</returns>
    public static bool TryFindResource(this ResourceDictionary? dictionary, string key, out object? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (dictionary is null)
        {
            value = null;

            return false;
        }

        if (dictionary.TryGetValue(key, out value)) return true;

        ICollection<ResourceDictionary> mergedDictionaries = dictionary.MergedDictionaries;

        if (mergedDictionaries is IList<ResourceDictionary> list)
        {
            for (int index = list.Count - 1; index >= 0; index--)
            {
                if (list[index].TryFindResource(key, out value)) return true;
            }
        }
        else
        {
            foreach (ResourceDictionary mergedDictionary in mergedDictionaries.Reverse())
            {
                if (mergedDictionary.TryFindResource(key, out value)) return true;
            }
        }

        value = null;

        return false;
    }

    /// <summary>
    /// Searches the current application's resources, including merged dictionaries.
    /// </summary>
    /// <param name="key">Resource key to locate.</param>
    /// <param name="value">Receives the located value, or null when the application or key is unavailable.</param>
    /// <returns>True when the resource is found in application resources.</returns>
    public static bool TryFindApplicationResource(string key, out object? value)
    {
        ResourceDictionary? resources = Application.Current?.Resources;

        return resources.TryFindResource(key, out value);
    }
}
