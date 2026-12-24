#nullable enable
using Newtonsoft.Json;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Typed properties of an <c>interactable-fervourUpgrade</c> placement.
/// </summary>
public class FervourUpgradeProperties
{
    /// <summary>
    /// Save flag the font reads and writes. When absent it is derived from the placement identity
    /// with a normalization-safe encoding, so distinct automatic placements do not collide. An
    /// explicit value is used verbatim.
    /// </summary>
    [JsonProperty("flag")]
    public string? Flag { get; set; }
}
