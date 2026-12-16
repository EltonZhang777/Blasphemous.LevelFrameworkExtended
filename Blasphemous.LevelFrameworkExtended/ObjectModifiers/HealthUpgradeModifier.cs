#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using Framework.Managers;
using HutongGames.PlayMaker;
using Tools.Playmaker2.Action;
using Tools.Playmaker2.Condition;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Places a health-upgrade clone that grants one of the six vanilla life-upgrade encounters.
/// </summary>
/// <remarks>
/// <para>
/// The donor is the Dagger Lady NPC. Its PlayMaker FSM keeps the encounter index in an integer
/// variable named <c>Location</c>: the value selects which <c>DAGGER_ENCOUNTER_n_DONE</c> flag is
/// checked and later raised, so the mod only has to choose an unused index and write it.
/// </para>
/// <para>
/// Two placements must not grant the same encounter. An explicit <c>location</c> is refused when
/// its flag is already set, and an absent one takes the first unused flag. When all six vanilla
/// encounters are spent, an absent <c>location</c> instead runs the donor under its own
/// per-placement flag: every encounter check and write in the FSM is rebound to that flag, so the
/// clone still grants one life upgrade and never clears or reuses a vanilla encounter flag. An
/// out-of-range explicit location is still refused. The encounter flags, not a <c>UniqueId</c>, are
/// this donor's save record; the NPC carries no <c>UniqueId</c>.
/// </para>
/// </remarks>
internal sealed class HealthUpgradeModifier : IModifier, IPropertiesContract
{
    private const string FsmName = "Interaction with NPC";
    private const string LocationVariable = "Location";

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

    /// <summary>Chooses an unused encounter and writes it onto the donor's FSM.</summary>
    /// <param name="obj">The loaded donor clone.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(parsed);
        PropertiesDiagnosticLog.Report(data.id, bound.Diagnostics);
        HealthUpgradeProperties properties = bound.Value ?? new HealthUpgradeProperties();

        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(
            properties.Location,
            location => Core.Events.GetFlag(HealthUpgradeEncounters.FlagFor(location)));

        string? fallbackFlag = null;
        if (choice.Status == HealthUpgradeLocationStatus.Exhausted)
        {
            // The vanilla Dagger Lady discards herself after the sixth encounter. A placed clone is
            // a new encounter point, so an automatic placement gets its own flag instead of being
            // silently dropped on a completed save. Any valid Location reaches the rebound actions.
            fallbackFlag = HealthUpgradeEncounters.PlacementFlag(data.id, data.type);
            choice = new HealthUpgradeLocation(HealthUpgradeLocationStatus.Resolved, 0, string.Empty);
        }

        if (choice.Status != HealthUpgradeLocationStatus.Resolved)
        {
            Discard(obj, data, choice.Message);
            return;
        }

        if (!DonorPlayMaker.TrySetInt(obj, FsmName, LocationVariable, choice.Location))
        {
            Discard(obj, data, "the donor FSM '" + FsmName + "' has no '" + LocationVariable
                + "' integer variable, so the life-upgrade encounter cannot be chosen.");
            return;
        }

        if (fallbackFlag != null && !RebindEncounterFlags(obj, FsmName, fallbackFlag))
        {
            Discard(obj, data, "the donor FSM '" + FsmName
                + "' no longer checks or writes the vanilla encounter flags, so the granted life upgrade could not be kept separate from vanilla progress.");
            return;
        }

        obj.name = data.type;
        DonorIdentity.Assign(obj, data.id, data.type);
    }

    /// <summary>
    /// Rebinds every vanilla encounter flag action of the donor FSM to one placement-owned flag.
    /// </summary>
    /// <remarks>
    /// The FSM checks the six <c>DAGGER_ENCOUNTER_n_DONE</c> flags once to decide whether the NPC
    /// is still available and again to count previous conversations, then writes the selected one
    /// with <c>FlagModification</c>. All of those checks must see the same placement flag: if the
    /// availability check were rebound alone, the unchanged conversation counter would still read
    /// the six vanilla flags and choose the wrong dialogue.
    /// </remarks>
    private static bool RebindEncounterFlags(GameObject obj, string fsmName, string flag)
    {
        bool rewiredCheck = false;
        bool rewiredWrite = false;
        foreach (PlayMakerFSM component in obj.GetComponentsInChildren<PlayMakerFSM>(true))
        {
            if (component.FsmName != fsmName)
            {
                continue;
            }

            foreach (FsmState state in component.Fsm.States)
            {
                if (state == null)
                {
                    continue;
                }

                foreach (FsmStateAction action in state.Actions)
                {
                    if (action is FlagExists exists
                        && exists.flagName != null
                        && HealthUpgradeEncounters.IsEncounterFlag(exists.flagName.Value))
                    {
                        exists.flagName.Value = flag;
                        rewiredCheck = true;
                    }
                    else if (action is FlagModification modification
                        && modification.flagName != null
                        && HealthUpgradeEncounters.IsEncounterFlag(modification.flagName.Value))
                    {
                        modification.flagName.Value = flag;
                        rewiredWrite = true;
                    }
                }
            }
        }

        return rewiredCheck && rewiredWrite;
    }

    private static void Discard(GameObject obj, ObjectData data, string message)
    {
        obj.SetActive(false);
        Object.Destroy(obj);
        ModLog.Error(data.id + ": " + message);
    }
}
