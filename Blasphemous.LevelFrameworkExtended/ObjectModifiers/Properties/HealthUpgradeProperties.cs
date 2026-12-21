#nullable enable
using Newtonsoft.Json;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Typed properties of an <c>interactable-healthUpgrade</c> placement.
/// </summary>
public class HealthUpgradeProperties
{
    /// <summary>
    /// Zero-based vanilla life-upgrade encounter, 0 to 5. When absent the first unused encounter is
    /// taken, or a placement-owned extra upgrade is granted after all six vanilla encounters are
    /// spent.
    /// </summary>
    [JsonProperty("location")]
    public int? Location { get; set; }
}
