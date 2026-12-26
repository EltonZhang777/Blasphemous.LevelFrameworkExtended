#nullable enable
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Optional extension for a property consumer that replaces selected shared stage-one diagnostics
/// with its own fatal report.
/// </summary>
/// <remarks>
/// The decorator asks this owner, diagnostic by diagnostic, which parsed diagnostics it claims.
/// Claimed entries are not sent to <see cref="PropertiesDiagnosticLog"/> by the decorator; the
/// consumer must report each of them exactly once itself. Unclaimed entries keep their original
/// severity and are still reported by the decorator exactly once. Consumers that do not implement
/// this interface keep the original behavior where every parsed diagnostic is reported for them.
/// </remarks>
internal interface IPropertiesDiagnosticOwner
{
    /// <summary>Checks whether this consumer takes over reporting one stage-one diagnostic.</summary>
    /// <param name="diagnostic">The shared diagnostic produced by <see cref="PropertiesParser"/>.</param>
    /// <param name="parsed">The complete stage-one result for this object.</param>
    /// <param name="rawProperties">The original rows, used to attribute malformed input.</param>
    /// <returns><see langword="true"/> only when the consumer will report this diagnostic itself.</returns>
    bool Claims(PropertiesDiagnostic diagnostic, PropertiesParseResult parsed, string?[]? rawProperties);
}

/// <summary>Filters the stage-one diagnostics claimed by an optional contract consumer.</summary>
internal static class PropertiesDiagnosticOwnership
{
    /// <summary>Returns the parsed diagnostics that remain the decorator's responsibility.</summary>
    /// <param name="consumer">The marked modifier wrapped by the decorator.</param>
    /// <param name="parsed">The single stage-one result for this object.</param>
    /// <param name="rawProperties">The original rows, used to attribute malformed input.</param>
    internal static List<PropertiesDiagnostic> Unclaimed(
        IPropertiesContract consumer,
        PropertiesParseResult parsed,
        string?[]? rawProperties)
    {
        if (consumer is not IPropertiesDiagnosticOwner owner)
        {
            return parsed.Diagnostics;
        }

        List<PropertiesDiagnostic> unclaimed = [];
        foreach (PropertiesDiagnostic diagnostic in parsed.Diagnostics)
        {
            if (!owner.Claims(diagnostic, parsed, rawProperties))
            {
                unclaimed.Add(diagnostic);
            }
        }
        return unclaimed;
    }
}
