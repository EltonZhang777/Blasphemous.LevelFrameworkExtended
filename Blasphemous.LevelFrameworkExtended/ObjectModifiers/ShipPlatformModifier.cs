#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.ModdingAPI;
using Gameplay.GameControllers.Environment.MovingPlatforms;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using System;
using System.Reflection;
using Tools.Playmaker2.Action;
using Tools.Playmaker2.Events;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Wires the boat interaction clone to the cloned moving platform and its trail, and makes one
/// ride a self-contained trip that stops at its destination and returns player control.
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
/// <para>
/// The donor platform is not one-way and its interaction FSM raises the <c>BoatBlock</c> input
/// blocker without ever lowering it. In the shipped scene the boat carries the player to another
/// dock and level flow takes over; a clone in an ordinary room would carry the player back and
/// forth forever and leave them unable to move. The modifier sets the platform's serialized
/// <c>OneWay</c> option so its own Update stops at the destination, and attaches
/// <see cref="ShipPlatformBehaviour"/> to restore the platform layer and release the blocker
/// once that journey has finished.
/// </para>
/// <para>
/// The FSM's <c>InteractableInteractionStarted</c> listens to every interactable in the level by
/// default. That is harmless in the donor scene, where the boat is the only one, but in a loaded
/// room any other interaction would start the boat again. The modifier sets
/// <c>listenOnlySelf</c> so only this clone's own interaction can start its journey.
/// </para>
/// </remarks>
internal sealed class ShipPlatformModifier : IModifier
{
    private const string InteractionFsm = "BoatInteraction";
    private const string TrailsPath = "Body/Trails";
    private const string OneWayFieldName = "OneWay";

    private static readonly FieldInfo? _oneWayField = typeof(StraightMovingPlatform)
        .GetField(OneWayFieldName, BindingFlags.Instance | BindingFlags.NonPublic);

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.type;

        StraightMovingPlatform? platform = obj.GetComponent<StraightMovingPlatform>();
        if (platform == null)
        {
            ModLog.Error(data.id + ": the ship donor has no StraightMovingPlatform.");
            return;
        }

        if (_oneWayField == null)
        {
            ModLog.Error(data.id + ": StraightMovingPlatform." + OneWayFieldName
                + " was not found, so the boat cannot be made a one-way trip.");
            return;
        }

        _oneWayField.SetValue(platform, true);

        foreach (MovingPlatformDestination destination in obj.GetComponentsInChildren<MovingPlatformDestination>(true))
        {
            // The donor component only turns its own GameObject off in Update. Keep the object
            // active so Start can read its position, but disable the component so its Update cannot
            // hide the destination again before Start runs.
            destination.enabled = false;
            destination.gameObject.SetActive(true);
        }

        Transform? trails = obj.transform.Find(TrailsPath);
        if (trails == null)
        {
            ModLog.Error(data.id + ": the ship donor has no '" + TrailsPath
                + "' child, so the boat interaction cannot be wired to the platform.");
            return;
        }

        bool wiredActivation = false;
        bool wiredLayer = false;
        bool wiredTrail = false;
        bool wiredListener = false;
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
                        wiredActivation = true;
                    }
                    else if (action is SetLayer setLayer)
                    {
                        setLayer.gameObject.GameObject.Value = obj;
                        wiredLayer = true;
                    }
                    else if (action is ActivateGameObject activate)
                    {
                        activate.gameObject.GameObject.Value = trails.gameObject;
                        wiredTrail = true;
                    }
                    else if (action is InteractableInteractionStarted listener)
                    {
                        listener.listenOnlySelf.Value = true;
                        wiredListener = true;
                    }
                }
            }
        }

        if (!wiredActivation || !wiredLayer || !wiredTrail || !wiredListener)
        {
            ModLog.Error(data.id + ": the ship donor FSM '" + InteractionFsm
                + "' is missing an expected platform, trail, or self-interaction action to wire; the boat has no working interaction.");
            return;
        }

        ShipPlatformBehaviour behaviour = obj.AddComponent<ShipPlatformBehaviour>();
        behaviour.Initialize(platform);

        DonorIdentity.Assign(obj, data.id, data.type);
    }
}
