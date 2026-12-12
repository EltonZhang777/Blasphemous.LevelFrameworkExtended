#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Framework.Util;
using Tools.Level.Interactables;
using UnityEngine;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>Loads a lever variant and forces the mode and flag family its type id promises.</summary>
/// <remarks>
/// A placement that declares <c>flag_changed_on_trigger</c> also gains a placement-specific
/// persistent identity and one <see cref="LeverFlagBehaviour"/> that mirrors later gameplay
/// transitions into the declared flag. Loading a save goes through the lever's persistence
/// methods, not through the observed interaction, so it never writes a flag.
/// </remarks>
internal sealed class LeverModifier : IModifier, IPropertiesContract
{
    private readonly string _name;
    private readonly LeverMode _mode;
    private readonly SwitchFlagKind _flagKind;

    /// <summary>Creates a lever modifier whose flag family comes from its registered type id.</summary>
    /// <param name="name">The type id to assign to the object.</param>
    /// <param name="mode">The <see cref="Lever.mode"/> to apply to the loaded lever.</param>
    internal LeverModifier(string name, LeverMode mode)
        : this(name, mode, LeverFlagKindMap.For(name))
    {
    }

    /// <summary>Creates a lever modifier with an explicit flag family.</summary>
    /// <param name="name">The type id to assign to the object.</param>
    /// <param name="mode">The <see cref="Lever.mode"/> to apply to the loaded lever.</param>
    /// <param name="flagKind">Switch family used to judge this lever's flag transitions.</param>
    internal LeverModifier(string name, LeverMode mode, SwitchFlagKind flagKind)
    {
        _name = name;
        _mode = mode;
        _flagKind = flagKind;
    }

    /// <summary>
    /// Parses this object's properties, reports their diagnostics and delegates.
    /// This overload exists for callers that do not go through the registration path.
    /// </summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The LevelEdit data for the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(data.id, parsed.Diagnostics);
        Apply(obj, data, parsed);
    }

    /// <summary>
    /// Renames the lever, forces its mode, gives the clone a placement identity and, when the
    /// properties declare a usable flag, attaches the component that mirrors its consumed state.
    /// </summary>
    /// <remarks>
    /// The registration path activates the clone before this modifier runs, so <c>Awake</c> has
    /// already executed when the mode is assigned. That is early enough because nothing reads the
    /// field during initialisation: <c>Interactable.Awake</c> wires sensors and animation events,
    /// <c>Lever.Start</c> subscribes to the animator event, and <c>mode</c> is only consulted by
    /// <c>CanBeConsumed</c> once the player interacts. Force the mode here rather than relying on the
    /// source scene, whose serialised value cannot be read from the shipped assets.
    /// </remarks>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The LevelEdit data for the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        Lever lever = obj.GetComponent<Lever>();
        if (lever == null)
        {
            ModLog.Warn($"{_name}: loaded object has no {nameof(Lever)}; leaving it unchanged");
            return;
        }

        obj.name = _name;
        lever.mode = _mode;

        SwitchFlagBindResult binding = SwitchFlagBinding.Bind(parsed);
        PropertiesDiagnosticLog.Report(data.id, binding.Diagnostics);

        string? identity = SwitchPlacementIdentity.Derive(
            _name,
            data.id,
            data.position.X,
            data.position.Y,
            data.position.Z);
        UniqueId? uniqueId = obj.GetComponent<UniqueId>();
        if (identity != null && uniqueId != null)
        {
            uniqueId.uniqueId = identity;
        }

        // Absent or empty: write nothing and attach nothing that could write or log.
        if (binding.FlagId == null)
            return;

        // Without a per-placement identity the lever cannot hold its own saved state, so a write
        // here could lower a flag that belongs to another placement.
        if (identity == null || uniqueId == null)
            return;

        LeverFlagBehaviour behaviour = obj.GetComponent<LeverFlagBehaviour>();
        if (behaviour == null)
            behaviour = obj.AddComponent<LeverFlagBehaviour>();

        behaviour.Initialize(new SwitchFlagPolicy(binding.FlagId), _flagKind);
    }
}
