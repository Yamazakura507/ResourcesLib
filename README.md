# ResourcesLib

Shared MAUI resource-resolution primitives used by UI libraries and application-specific agents.

## Resource dictionary lookup

`ResourceDictionaryExtensions.TryFindResource` searches a dictionary and its merged dictionaries recursively. Direct entries are checked first; merged dictionaries are checked from last to first.

`ResourceDictionaryExtensions.TryFindApplicationResource` applies the same lookup to `Application.Current.Resources`.

## Images

`ImageResourceResolver.Get` resolves an image in this order:

1. Application resources, using the supplied ordered list of keys (or the primary key when no list is supplied).
2. The component's default resource dictionary, using the primary key.
3. The supplied packaged file path.

Resource values may be an `ImageSource`, a `FileImageSource`, or a non-empty file-name string. SVG paths are normalized to their generated PNG paths.

Example:

```csharp
ImageSource icon = ImageResourceResolver.Get(
    resourceKey: "MyControl.Images.Search",
    defaultFileName: "search.png",
    defaultResources: DefaultResourceDictionary.Instance);
```

A component that preserves a historical key can pass its aliases using `applicationResourceKeys` in priority order.

## Lottie animations

`LottieResourceSettings` is the renderer-neutral settings model. Its `Modifiers` property is object-typed so ResourcesLib does not depend on a specific Lottie renderer.

`LottieResourceResolver.GetSettings` resolves settings in this order:

- The first usable application resource from `applicationResourceKeys`.
- The first `LottieResourceSettings` found in `defaultResourceKeys` in the supplied defaults dictionary.
- The method's fallback arguments for any properties not supplied by either resource.

An application resource can be a source string or a `LottieResourceSettings` instance. The optional `mergeModifiers` callback lets a renderer-specific consumer compose fallback, default and application modifiers.

Example:

```csharp
LottieResourceSettings settings = LottieResourceResolver.GetSettings(
    resourceKey: "MyControl.Lotties.Close",
    defaultResources: DefaultResourceDictionary.Instance,
    defaultSource: "Lotties/close.json",
    defaultRestingProgress: 1d);
```

ResourcesLib owns only generic lookup and resolution behavior. Resource keys, packaged assets, default dictionaries and renderer-specific modifier composition remain with the consuming component.
