#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Framework.Util;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Switches;

/// <summary>
/// Placement-time modifier for the one-shot glass-cover switch family.
/// </summary>
/// <remarks>
/// <para>
/// The modifier binds <c>flag_changed_on_trigger</c>, reports the binding's stage-two diagnostics
/// once, gives the clone a per-placement persistent identity and attaches the component the two
/// Harmony adapters look for. The identity is assigned even when the property is absent, so a save
/// made before a level author adds the property is still found and the flag can be repaired on
/// load. In that case no component is attached and nothing is logged, so no flag is ever written.
/// A receiver without a <see cref="UniqueId"/> cannot keep a per-placement saved state, so the
/// modifier leaves it without a writer and the placement writes nothing.
/// </para>
/// <para>
/// Only the binding's own diagnostics are reported here. The registration path has already
/// reported the stage-one diagnostics through <see cref="PropertiesContractDecorator"/>.
/// </para>
/// </remarks>
/// <param name="name">The type id to assign to the object.</param>
internal sealed class GlassSwitchModifier(string name) : IModifier, IPropertiesContract
{
    /// <summary>
    /// Parses this object's properties, reports their diagnostics and delegates. This overload
    /// exists for callers that do not go through the registration path.
    /// </summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(data.id, parsed.Diagnostics);
        Apply(obj, data, parsed);
    }

    /// <summary>Applies the glass-cover configuration using already parsed properties.</summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        SwitchFlagBindResult binding = SwitchFlagBinding.Bind(parsed);
        PropertiesDiagnosticLog.Report(data.id, binding.Diagnostics);

        SwitchFlagPolicy policy = new(binding);
        obj.name = name;

        string? identity = SwitchPlacementIdentity.Derive(
            name,
            data.id,
            data.position.X,
            data.position.Y,
            data.position.Z);
        UniqueId? uniqueId = obj.GetComponent<UniqueId>();
        if (identity == null || uniqueId == null)
        {
            // Without a per-placement identity the receiver cannot keep or repair a saved state,
            // so this placement writes nothing at all.
            return;
        }

        uniqueId.uniqueId = identity;

        if (!policy.CanWrite)
        {
            // No usable flag: identify the placement but attach nothing that could write.
            return;
        }

        obj.AddComponent<SwitchFlagWriter>().Configure(SwitchFlagKind.OneShotGlassCover, policy);
    }
}
