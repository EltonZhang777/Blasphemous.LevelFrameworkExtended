#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Gameplay.GameControllers.Environment.MovingPlatforms;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using System;
using Tools.Playmaker2.Action;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Wires the boat interaction clone to the cloned moving platform and its trail.
/// </summary>
/// <remarks>
/// <para>
/// The shipped <c>D20Z02S09_LOGIC</c> scene keeps the boat's <see cref="StraightMovingPlatform"/>
/// and its <c>ACT_BoatInteraction</c> in two separate objects. The interaction's PlayMaker FSM
/// points at the original platform and its <c>Body/Trails</c> child by scene reference, and a
/// clone of the interaction alone still holds those references after the donor scene is
/// unloaded. This modifier rewires the three actions that use them:
/// <c>ActionableActivation</c> calls <see cref="StraightMovingPlatform.Use"/> on the platform,
/// <c>SetLayer</c> switches the platform layer while the boat departs, and
/// <c>ActivateGameObject</c> toggles the trail.
/// </para>
/// <para>
/// The platform's <see cref="MovingPlatformDestination"/> disables its own GameObject on its
/// first Update and was therefore already inactive when the donor clone was taken. The modifier
/// re-enables it so <see cref="StraightMovingPlatform.Start"/> can read the destination again.
/// </para>
/// </remarks>
internal sealed class ShipPlatformModifier : IModifier
{
    private const string InteractionFsm = "BoatInteraction";
    private const string TrailsPath = "Body/Trails";

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.type;

        foreach (MovingPlatformDestination destination in obj.GetComponentsInChildren<MovingPlatformDestination>(true))
        {
            destination.gameObject.SetActive(true);
        }

        Transform? trails = obj.transform.Find(TrailsPath);
        if (trails == null)
        {
            ModLog.Error(data.id + ": the ship donor has no '" + TrailsPath
                + "' child, so the boat interaction cannot be wired to the platform.");
            return;
        }

        bool wired = false;
        foreach (PlayMakerFSM component in obj.GetComponentsInChildren<PlayMakerFSM>(true))
        {
            if (component.FsmName != InteractionFsm)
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
                    if (action is ActionableActivation activation)
                    {
                        activation.target.Value = obj;
                        wired = true;
                    }
                    else if (action is SetLayer setLayer)
                    {
                        setLayer.gameObject.GameObject.Value = obj;
                        wired = true;
                    }
                    else if (action is ActivateGameObject activate)
                    {
                        activate.gameObject.GameObject.Value = trails.gameObject;
                        wired = true;
                    }
                }
            }
        }

        if (!wired)
        {
            ModLog.Error(data.id + ": the ship donor FSM '" + InteractionFsm
                + "' had no platform or trail action to wire; the boat has no working interaction.");
            return;
        }

        DonorIdentity.Assign(obj, data.id, data.type);
    }
}
