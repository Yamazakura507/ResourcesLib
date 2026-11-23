namespace ResourcesLib.Models;

/// <summary>
/// Renderer-neutral settings shared by components that load Lottie animations.
/// A consumer may store its renderer-specific modifier collection in <see cref="Modifiers"/>.
/// </summary>
public class LottieResourceSettings
{
    private double? restingProgress;
    private double? speed;

    /// <summary>
    /// Gets or sets the animation asset path.
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// Gets or sets renderer-specific modifiers. The value is object-typed so this library
    /// does not depend on a particular Lottie rendering implementation.
    /// </summary>
    public object? Modifiers { get; set; }

    /// <summary>
    /// Gets or sets the normalized idle animation position, between zero and one inclusive.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is non-finite or outside zero to one.</exception>
    public double? RestingProgress
    {
        get => restingProgress;
        set
        {
            if (value is double progress && (!double.IsFinite(progress) || progress is < 0d or > 1d))
                throw new ArgumentOutOfRangeException(nameof(value), value, "Resting progress must be between 0 and 1.");

            restingProgress = value;
        }
    }

    /// <summary>
    /// Gets or sets the playback speed multiplier. The value must be greater than zero.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is non-finite or not positive.</exception>
    public double? Speed
    {
        get => speed;
        set
        {
            if (value is double multiplier && (!double.IsFinite(multiplier) || multiplier <= 0d))
                throw new ArgumentOutOfRangeException(nameof(value), value, "Animation speed must be greater than zero.");

            speed = value;
        }
    }

    /// <summary>
    /// Gets or sets whether playback runs from the final frame to the first frame.
    /// </summary>
    public bool? IsReversed { get; set; }
}
