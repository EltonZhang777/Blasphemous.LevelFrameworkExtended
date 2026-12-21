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

    /// <summary>Plans an encounter and applies the plan to the donor's FSM.</summary>
    /// <param name="obj">The loaded donor clone.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(parsed);
        PropertiesDiagnosticLog.Report(data.id, bound.Diagnostics);
        HealthUpgradeProperties properties = bound.Value ?? new HealthUpgradeProperties();

        HealthUpgradeModifierCore.Apply(
            properties,
            location => Core.Events.GetFlag(HealthUpgradeEncounters.FlagFor(location)),
            data.id,
            data.type,
            new UnityHealthUpgradePlacement(obj));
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

    /// <summary>Adapts the donor clone to the modifier core's Unity-free placement port.</summary>
    private sealed class UnityHealthUpgradePlacement : IHealthUpgradePlacement
    {
        private readonly GameObject _obj;

        internal UnityHealthUpgradePlacement(GameObject obj)
        {
            _obj = obj;
        }

        /// <inheritdoc/>
        public bool TrySetLocation(int location)
        {
            return DonorPlayMaker.TrySetInt(
                _obj,
                HealthUpgradeEncounters.FsmName,
                HealthUpgradeEncounters.LocationVariable,
                location);
        }

        /// <inheritdoc/>
        public bool TryRebindEncounterFlags(string flag)
        {
            return RebindEncounterFlags(_obj, HealthUpgradeEncounters.FsmName, flag);
        }

        /// <inheritdoc/>
        public void Deactivate()
        {
            _obj.SetActive(false);
        }

        /// <inheritdoc/>
        public void Destroy()
        {
            Object.Destroy(_obj);
        }

        /// <inheritdoc/>
        public void SetName(string typeId)
        {
            _obj.name = typeId;
        }

        /// <inheritdoc/>
        public void AssignIdentity(string? editId, string typeId)
        {
            DonorIdentity.Assign(_obj, editId, typeId);
        }

        /// <inheritdoc/>
        public void LogError(string message)
        {
            ModLog.Error(message);
        }
    }
}
