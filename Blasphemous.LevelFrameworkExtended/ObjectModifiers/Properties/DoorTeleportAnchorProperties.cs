#nullable disable
using Newtonsoft.Json;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Typed properties parsed from ObjectData.properties for door teleport anchors.
/// </summary>
/// <remarks>
/// All five keys are required. The keys are declared through <see cref="JsonPropertyAttribute"/>,
/// so <see cref="PropertiesBinder"/> derives the schema by reflection. Values are preserved
/// verbatim: the parser trims surrounding whitespace but never changes case, which is why
/// <see cref="ExitOrientation"/> is compared ordinally rather than converted to an enum.
/// </remarks>
public class DoorTeleportAnchorProperties
{
    /// <summary>Section-less level name the door leads to, for example D01Z02S01.</summary>
    [JsonProperty("target_scene")]
    public string TargetScene { get; set; }

    /// <summary>Identificative name of the target door in the destination scene.</summary>
    [JsonProperty("target_door")]
    public string TargetDoor { get; set; }

    /// <summary>Exit orientation, exactly "left" or "right".</summary>
    [JsonProperty("exit_orientation")]
    public string ExitOrientation { get; set; }

    /// <summary>Arrival point X offset relative to the placed object.</summary>
    [JsonProperty("spawn_offset_x")]
    public float? SpawnOffsetX { get; set; }

    /// <summary>Arrival point Y offset relative to the placed object.</summary>
    [JsonProperty("spawn_offset_y")]
    public float? SpawnOffsetY { get; set; }

    /// <summary>
    /// Checks that every required key is present and that the orientation is one of the two
    /// accepted ordinal values.
    /// </summary>
    /// <param name="error">
    /// Description naming the offending key or value; empty when validation succeeds.
    /// </param>
    /// <returns>Whether the configuration is complete and valid.</returns>
    public bool TryValidate(out string error)
    {
        if (IsMissing(TargetScene))
        {
            error = "Missing required property 'target_scene'.";
            return false;
        }

        if (IsMissing(TargetDoor))
        {
            error = "Missing required property 'target_door'.";
            return false;
        }

        if (IsMissing(ExitOrientation))
        {
            error = "Missing required property 'exit_orientation'.";
            return false;
        }

        if (ExitOrientation != "left" && ExitOrientation != "right")
        {
            error = "Property 'exit_orientation' must be 'left' or 'right', but was '"
                + ExitOrientation + "'.";
            return false;
        }

        if (!SpawnOffsetX.HasValue)
        {
            error = "Missing required property 'spawn_offset_x'.";
            return false;
        }

        if (!SpawnOffsetY.HasValue)
        {
            error = "Missing required property 'spawn_offset_y'.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    /// <summary>Reports whether a required string is absent or contains only whitespace.</summary>
    /// <param name="value">Value to inspect.</param>
    /// <returns>Whether the value must be treated as missing.</returns>
    /// <remarks>
    /// <c>string.IsNullOrWhiteSpace</c> is not available on the net35 target, so the same test is
    /// expressed with <c>Trim</c>.
    /// </remarks>
    private static bool IsMissing(string value)
    {
        return value == null || value.Trim().Length == 0;
    }
}
