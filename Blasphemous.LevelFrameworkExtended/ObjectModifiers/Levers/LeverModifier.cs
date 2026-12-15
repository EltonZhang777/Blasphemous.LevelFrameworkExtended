#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Framework.Util;
using Tools.Level.Interactables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>Loads a lever variant and forces the mode and flag family its type id promises.</summary>
/// <remarks>
/// A placement that declares <c>flag_changed_on_trigger</c> also gains a placement-specific
/// persistent identity and one <see cref="SwitchFlagWriter"/> that mirrors later gameplay
/// transitions into the declared flag. Only the lever patch calls
/// <see cref="SwitchFlagWriter.ApplyTransition"/>; nothing calls <see cref="SwitchFlagWriter.RepairAfterLoad"/>
/// for a lever, so loading a save never writes a lever's flag. A type id with no family in
/// <see cref="LeverFlagKindMap"/> gets no writer at all and therefore writes nothing.
/// </remarks>
internal sealed class LeverModifier : IModifier, IPropertiesContract
{
    private readonly string _name;
    private readonly LeverMode _mode;
    private readonly SwitchFlagKind? _flagKind;

    /// <summary>Creates a lever modifier whose flag family comes from its registered type id.</summary>
    /// <param name="name">The type id to assign to the object.</param>
    /// <param name="mode">The <c>Lever.mode</c> value to apply to the loaded lever.</param>
    internal LeverModifier(string name, LeverMode mode)
        : this(
            name,
            mode,
            LeverFlagKindMap.TryFor(name, out SwitchFlagKind kind) ? kind : null)
    {
    }

    /// <summary>Creates a lever modifier with an explicit flag family.</summary>
    /// <param name="name">The type id to assign to the object.</param>
    /// <param name="mode">The <c>Lever.mode</c> value to apply to the loaded lever.</param>
    /// <param name="flagKind">
    /// Switch family used to judge this lever's flag transitions, or <see langword="null"/> when the
    /// type id has no documented family and must not write a flag.
    /// </param>
    internal LeverModifier(string name, LeverMode mode, SwitchFlagKind? flagKind)
    {
        _name = name;
        _mode = mode;
        _flagKind = flagKind;
    }

    /// <summary>
    /// Parses this object's properties, reports their diagnostics and delegates. This overload
    /// exists for callers that do not go through the registration path.
    /// </summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The LevelEdit data for the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        new PropertiesContractDecorator(this).Apply(obj, data);
    }

    /// <summary>
    /// Renames the lever, forces its mode, detaches it from its source scene's automation, gives the
    /// clone a placement identity and, when the properties declare a usable flag, attaches the
    /// component that mirrors its consumed state.
    /// </summary>
    /// <remarks>
    /// The registration path activates the clone before this modifier runs, so <c>Awake</c> has
    /// already executed when the mode is assigned. That is early enough because nothing reads the
    /// field during initialisation: <c>Interactable.Awake</c> wires sensors and animation events,
    /// <c>Lever.Start</c> subscribes to the animator event, and <c>mode</c> is only consulted by
    /// <c>CanBeConsumed</c> once the player interacts. The id decides the mode; the source scene does
    /// not. The write goes through <see cref="LeverModeField"/> because <c>mode</c> is private in the
    /// shipped assembly even though the GameLibs reference exposes it as a public field.
    /// <para>
    /// A clone can also inherit wiring that belongs to the scene it was loaded from.
    /// <see cref="LeverAutomation"/> clears that scene's persistence suppression and destroys its
    /// PlayMaker FSMs, so the placement keeps its own saved state and is not held down by another
    /// room's elevator automation. The vanilla animation, sound and animators are left in place.
    /// </para>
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

        // Lever.mode is private in the shipped assembly but public in the GameLibs reference, so the
        // assignment has to go through reflection. A failure must not abort the framework's add
        // loop, which would drop every remaining placement in the level.
        if (!LeverModeField.TryApply(lever, _mode))
        {
            ModLog.Warn(
                $"{_name}: could not set {nameof(Lever)} mode; leaving the source value in place");
        }

        // The D01Z05S25 levers serialise IgnorePersistence and own PlayMaker FSMs that hold them
        // down according to that room's elevator flags. A clone must not keep either: without its
        // own record it never restores, and with the FSMs it can never be pulled in another room.
        if (!LeverAutomation.TryAllowPersistence(lever))
        {
            ModLog.Warn(
                $"{_name}: could not clear the inherited persistence suppression; the placement will not keep its state");
        }

        LeverAutomation.RemoveInheritedAutomation(obj);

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

        // No documented family means no way to tell whether a return transition may lower the
        // flag. Warn once and attach nothing, so the placement writes nothing at all.
        if (_flagKind == null)
        {
            ModLog.Warn(
                $"{_name}: type id has no lever flag family; the placement will not write a flag");
            return;
        }

        // Without a per-placement identity the lever cannot hold its own saved state, so a write
        // here could lower a flag that belongs to another placement.
        if (!ShouldAttachWriter(binding.FlagId, _flagKind, identity, uniqueId != null))
            return;

        SwitchFlagWriter writer = obj.GetComponent<SwitchFlagWriter>();
        if (writer == null)
            writer = obj.AddComponent<SwitchFlagWriter>();

        writer.Configure(_flagKind.Value, new SwitchFlagPolicy(binding.FlagId));
    }

    /// <summary>Whether a placement has everything a safe flag writer needs.</summary>
    /// <remarks>
    /// This is the pure half of the attach decision: a usable flag, a documented family and a
    /// per-placement persistent identity. It exists so the "no family means no writer" rule can be
    /// asserted without loading Unity.
    /// </remarks>
    /// <param name="flagId">Bound flag id; <see langword="null"/> means no usable flag.</param>
    /// <param name="flagKind">Resolved lever family; <see langword="null"/> means no family.</param>
    /// <param name="identity">Derived placement identity.</param>
    /// <param name="hasUniqueId">Whether the loaded object carries a <see cref="UniqueId"/>.</param>
    /// <returns><see langword="true"/> exactly when a writer may be attached.</returns>
    internal static bool ShouldAttachWriter(
        string? flagId,
        SwitchFlagKind? flagKind,
        string? identity,
        bool hasUniqueId)
    {
        return flagId != null && flagKind != null && identity != null && hasUniqueId;
    }
}
