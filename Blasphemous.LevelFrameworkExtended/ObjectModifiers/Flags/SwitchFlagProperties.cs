#nullable enable
using Newtonsoft.Json;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;

/// <summary>
/// Typed properties of an object that writes a flag when its state changes.
/// </summary>
/// <remarks>
/// This type declares exactly one key, <c>flag_changed_on_trigger</c>, whose value is a flag id.
/// The key is snake_case because ADR 0005 fixes property keys that way.
/// </remarks>
public sealed class SwitchFlagProperties
{
    /// <summary>The single property key this type declares.</summary>
    public const string Key = "flag_changed_on_trigger";

    /// <summary>
    /// The flag id exactly as the level author wrote it, or <see langword="null"/> when the key is
    /// absent. Use <see cref="SwitchFlagBinding"/> when the game-normalised spelling and the
    /// stage-two diagnostics are needed.
    /// </summary>
    [JsonProperty(Key)]
    public string? FlagChangedOnTrigger { get; set; }
}
