#nullable enable
using Newtonsoft.Json;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Typed properties of an <c>interactable-fervourUpgrade</c> placement.
/// </summary>
public class FervourUpgradeProperties
{
    /// <summary>
    /// Save flag the font reads and writes. When absent it is derived from the edit id, so two
    /// placements never share one upgrade.
    /// </summary>
    [JsonProperty("flag")]
    public string? Flag { get; set; }
}
