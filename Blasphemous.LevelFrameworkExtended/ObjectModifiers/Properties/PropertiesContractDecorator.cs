using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using System;
using System.Collections.Generic;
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
/// A consumer implementing <see cref="IPropertiesDiagnosticOwner"/> can claim individual
/// stage-one diagnostics and report those itself; everything unclaimed is forwarded unchanged.
/// </remarks>
internal sealed class PropertiesContractDecorator : IModifier
{
    private readonly IPropertiesContract _consumer;
    private readonly Action<string, List<PropertiesDiagnostic>> _report;

    /// <summary>Creates a decorator that reports unclaimed diagnostics to the shared log.</summary>
    /// <param name="consumer">The marked modifier that receives the parsed pairs.</param>
    internal PropertiesContractDecorator(IPropertiesContract consumer)
        : this(consumer, PropertiesDiagnosticLog.Report)
    {
    }

    /// <summary>Creates a decorator with an explicit reporter for the unclaimed diagnostics.</summary>
    /// <param name="consumer">The marked modifier that receives the parsed pairs.</param>
    /// <param name="report">Receives the diagnostics that remain the decorator's responsibility.</param>
    internal PropertiesContractDecorator(
        IPropertiesContract consumer,
        Action<string, List<PropertiesDiagnostic>> report)
    {
        _consumer = consumer ?? throw new ArgumentNullException(nameof(consumer));
        _report = report ?? throw new ArgumentNullException(nameof(report));
    }

    /// <summary>Splits the object's properties and forwards them to the marked modifier.</summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        _report(data.id, PropertiesDiagnosticOwnership.Unclaimed(_consumer, parsed, data.properties));
        _consumer.Apply(obj, data, parsed);
    }
}
