#nullable enable
using Newtonsoft.Json;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Typed properties parsed from <c>ObjectData.properties</c> for the folded ladder.
/// </summary>
public class FoldedLadderProperties
{
    /// <summary>Length the ladder unfolds to when <c>max_range</c> is absent; the donor's own value.</summary>
    public const float DefaultMaxRange = 8f;

    /// <summary>Name of the flag that unfolds the ladder.</summary>
    public const string OpenFlagName = "open_flag";

    /// <summary>Flag that unfolds the ladder once it is true. Absent leaves the ladder folded.</summary>
    [JsonProperty(OpenFlagName)]
    public string? OpenFlag { get; set; }

    /// <summary>Length the ladder unfolds to.</summary>
    [JsonProperty("max_range")]
    public float MaxRange { get; set; } = DefaultMaxRange;

    /// <summary>
    /// Binds the stage-one pairs and adds the one warning this type owns.
    /// </summary>
    /// <remarks>
    /// The split and the binding are delegated to <see cref="PropertiesParser"/> and
    /// <see cref="PropertiesBinder"/>, so this type inherits their behaviour: it never throws, an
    /// unknown name is a warning and an unbindable value is an error that keeps the declared
    /// default. The added warning is the opposite case - a <em>known</em> name the author omitted.
    /// <c>open_flag</c> is the only key a placement cannot work without: without it the ladder can
    /// never unfold, so the placement is reported once at <see cref="PropertiesDiagnosticSeverity.Warning"/>
    /// and the ladder keeps its folded default.
    /// </remarks>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/>.</param>
    /// <returns>The bound instance and every diagnostic of both stages.</returns>
    public static PropertiesBindResult<FoldedLadderProperties> Bind(PropertiesParseResult parsed)
    {
        PropertiesBindResult<FoldedLadderProperties> bound = PropertiesBinder.Bind<FoldedLadderProperties>(parsed);
        if (bound.Value == null || !string.IsNullOrEmpty(bound.Value.OpenFlag))
        {
            return bound;
        }

        bound.Diagnostics.Add(new PropertiesDiagnostic(
            -1,
            PropertiesDiagnosticKind.MissingRequired,
            PropertiesDiagnosticSeverity.Warning,
            OpenFlagName,
            "Required property '" + OpenFlagName + "' is absent; the ladder stays folded."));
        return bound;
    }
}
