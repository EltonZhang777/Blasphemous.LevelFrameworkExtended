using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using Framework.FrameworkCore;
using Framework.Util;
using System.Reflection;
using Tools.Level.Actionables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Turns the cloned unfolded-ladder donor into a folded ladder that unfolds from a flag.
/// </summary>
/// <remarks>
/// The donor is the vanilla unfolding ladder, whose <see cref="ActionableLadder"/> starts folded
/// because its serialized <c>startOpen</c> is false. Placing it keeps that state; this modifier
/// makes the ladder's own flag the only thing that can unfold it:
/// <list type="bullet">
/// <item>the configured <c>max_range</c> is written to the ladder before anything can open it;</item>
/// <item>persistence is disabled on this clone only, so the flag stays authoritative and a save
/// restore cannot bring back a closed state;</item>
/// <item>the persistent id is derived from the edit id, so two placements - and the vanilla ladder -
/// never read each other's saved state;</item>
/// <item>a <see cref="FoldedLadderBehaviour"/> watches the flag while active and unfolds the ladder once.</item>
/// </list>
/// </remarks>
internal sealed class FoldedLadderModifier : IModifier, IPropertiesContract
{
    /// <summary>
    /// Serialized protected field that gates both saving and restoring.
    /// </summary>
    /// <remarks>
    /// <see cref="PersistentObject.IgnorePersistence"/> is protected and its only surface is the
    /// virtual <see cref="PersistentObject.IsIgnoringPersistence"/>, which cannot be overridden on a
    /// component that already exists. The game type cannot be subclassed at placement time either,
    /// so reading the declared field is the narrowest technique available. It is read once, and a
    /// missing field is reported rather than thrown.
    /// </remarks>
    private static readonly FieldInfo _ignorePersistence = typeof(PersistentObject)
        .GetField("IgnorePersistence", BindingFlags.Instance | BindingFlags.NonPublic);

    /// <summary>
    /// Parses this object's properties, reports their diagnostics and delegates.
    /// This overload exists for callers that do not go through the registration path.
    /// </summary>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(data.id, parsed.Diagnostics);
        Apply(obj, data, parsed);
    }

    /// <summary>
    /// Applies the folded-ladder setup using already parsed properties.
    /// </summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        PropertiesBindResult<FoldedLadderProperties> bound = FoldedLadderProperties.Bind(parsed);
        PropertiesDiagnosticLog.Report(data.id, bound.Diagnostics);
        FoldedLadderProperties props = bound.Value ?? new FoldedLadderProperties();

        ActionableLadder ladder = obj.GetComponent<ActionableLadder>();
        if (ladder == null)
        {
            ModLog.Error(data.id + ": trap-foldedLadder donor has no ActionableLadder.");
            return;
        }

        ladder.maxRange = props.MaxRange;
        IgnorePersistence(ladder);
        DerivePersistentId(ladder, data.id);

        if (string.IsNullOrEmpty(props.OpenFlag))
        {
            // The missing-property warning was already reported above; the ladder stays folded.
            return;
        }

        FoldedLadderBehaviour behaviour = obj.AddComponent<FoldedLadderBehaviour>();
        behaviour.Initialize(ladder, props.OpenFlag);
    }

    /// <summary>Keeps this clone out of the save snapshot, so the flag stays authoritative.</summary>
    /// <param name="ladder">The placed ladder.</param>
    private static void IgnorePersistence(PersistentObject ladder)
    {
        if (_ignorePersistence == null)
        {
            ModLog.Error("Folded ladder: PersistentObject.IgnorePersistence was not found.");
            return;
        }

        _ignorePersistence.SetValue(ladder, true);
    }

    /// <summary>Gives this placement its own persistent id, derived from the edit id.</summary>
    /// <param name="ladder">The placed ladder.</param>
    /// <param name="editId">The edit's <c>id</c>.</param>
    private static void DerivePersistentId(PersistentObject ladder, string editId)
    {
        UniqueId uniqueId = ladder.GetComponent<UniqueId>();
        if (uniqueId == null)
        {
            uniqueId = ladder.gameObject.AddComponent<UniqueId>();
        }

        uniqueId.uniqueId = FoldedLadderState.PersistentId(editId);
    }
}
