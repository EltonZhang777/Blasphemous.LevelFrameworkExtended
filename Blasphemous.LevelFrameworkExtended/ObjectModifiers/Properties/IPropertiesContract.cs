using Blasphemous.Framework.Levels;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Marks a modifier that adopts the properties contract: its properties are split before its own
/// logic runs and it receives the already parsed pairs.
/// </summary>
/// <remarks>
/// This is the marker plus one entry point described by ADR 0004. The registration path wraps a
/// marked modifier in <see cref="PropertiesContractDecorator"/>, so the vendored
/// <c>ObjectCreator</c> and <c>IModifier</c> stay unmodified and no <c>LevelObject</c> constructor
/// overload is needed. A modifier that does not implement this interface never enters that path.
/// </remarks>
public interface IPropertiesContract
{
    /// <summary>
    /// Applies the modifier using properties that have already been split.
    /// </summary>
    /// <remarks>
    /// Reporting is split by ownership: whoever produced <paramref name="parsed"/> has already
    /// reported <see cref="PropertiesParseResult.Diagnostics"/>, and the implementation reports only
    /// the stage-two diagnostics its own binding produces. An implementation must not report
    /// <paramref name="parsed"/>'s diagnostics again, or a malformed row would be logged twice.
    /// </remarks>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed);
}
