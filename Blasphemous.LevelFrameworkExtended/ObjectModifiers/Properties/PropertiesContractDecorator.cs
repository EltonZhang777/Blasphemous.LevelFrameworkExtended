using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Runs stage one for a marked modifier and hands it the parsed pairs before its own logic runs.
/// </summary>
/// <remarks>
/// The registration path substitutes this decorator for a modifier that implements
/// <see cref="IPropertiesContract"/>, which is what keeps the vendored framework types unmodified.
/// Stage one runs here; binding is left to the marked modifier, which reports its own stage-two
/// diagnostics. This overload never calls the modifier's two-argument <c>IModifier.Apply</c>, so
/// the split is reported exactly once. Reporting is delegated to
/// <see cref="PropertiesDiagnosticLog"/> so a diagnostic's severity has exactly one meaning.
/// </remarks>
/// <param name="consumer">The marked modifier that receives the parsed pairs.</param>
internal sealed class PropertiesContractDecorator(IPropertiesContract consumer) : IModifier
{
    /// <summary>Splits the object's properties and forwards them to the marked modifier.</summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(data.id, parsed.Diagnostics);
        consumer.Apply(obj, data, parsed);
    }
}
