#nullable disable
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Typed properties parsed from ObjectData.properties for ladder objects
/// </summary>
public class LadderProperties
{
    /// <summary>Whether to place a single ladder or fill an area</summary>
    public enum ObjectMethod
    {
        /// <summary>Places a single ladder</summary>
        Single,
        /// <summary>Repeatedly places ladders to fill an area</summary>
        Fill
    }

    /// <summary>How to resolve boundary rounding (no None — ladders always fill)</summary>
    public enum BoundaryType
    {
        /// <summary>Rounds boundary inward (floor)</summary>
        Inner,
        /// <summary>Rounds boundary outward (ceil)</summary>
        Outer,
        /// <summary>Boundary must match exactly</summary>
        Exact
    }

    /// <summary>Single or fill placement</summary>
    [JsonProperty("object_method")]
    [JsonConverter(typeof(StringEnumConverter))]
    public ObjectMethod Method { get; set; } = ObjectMethod.Single;

    /// <summary>Boundary condition along Y axis</summary>
    [JsonProperty("y_boundary")]
    [JsonConverter(typeof(StringEnumConverter))]
    public BoundaryType YBoundary { get; set; } = BoundaryType.Inner;

    /// <summary>Adjustment direction along Y axis</summary>
    [JsonProperty("y_adjust")]
    [JsonConverter(typeof(StringEnumConverter))]
    public FillableProperties.YAdjustDirection YAdjust { get; set; } = FillableProperties.YAdjustDirection.Top;

    /// <summary>Top boundary position (required for fill)</summary>
    [JsonProperty("top")]
    public float? Top { get; set; }

    /// <summary>Bottom boundary position (required for fill)</summary>
    [JsonProperty("bottom")]
    public float? Bottom { get; set; }

    /// <summary>
    /// Parses a string[] property array into typed LadderProperties.
    /// Both stages are delegated to <see cref="PropertiesParser"/> and
    /// <see cref="PropertiesBinder"/>, so this entry point shares their behaviour: it never throws,
    /// it reports an unknown name as a warning and a value that cannot bind as an error, and a
    /// value that fails keeps this type's declared default. The diagnostics are discarded here
    /// because this signature has nowhere to return them; use <see cref="PropertiesBinder"/> when
    /// they matter.
    /// </summary>
    public static LadderProperties Parse(string[] raw)
    {
        return PropertiesBinder.Bind<LadderProperties>(raw).Value ?? new LadderProperties();
    }
}
