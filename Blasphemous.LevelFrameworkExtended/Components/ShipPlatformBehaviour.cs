using Framework.Managers;
using Gameplay.GameControllers.Environment.MovingPlatforms;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// Releases the boat input blocker once a placed boat has completed its one-way trip.
/// </summary>
/// <remarks>
/// The donor interaction FSM's <c>Block Player</c> state raises the <c>BoatBlock</c> input blocker
/// and changes the platform's layer, but no donor state lowers either: in the shipped scene the
/// boat carries the player to another dock and level flow takes over. A modded boat can be placed
/// in any room, so this component watches the platform that <c>ShipPlatformModifier</c> made
/// one-way and, when <see cref="StraightMovingPlatform.IsRunning"/> turns false at the end of that
/// trip, restores the layer captured at placement and clears the blocker. It also clears an
/// unfinished ride when the boat is destroyed by a level change, so the blocker cannot leak into
/// the next scene.
/// </remarks>
internal sealed class ShipPlatformBehaviour : MonoBehaviour
{
    private const string InputBlockName = "BoatBlock";

    private StraightMovingPlatform _platform;
    private int _restingLayer;
    private bool _travelling;

    /// <summary>Captures the platform and the layer it has before the interaction changes it.</summary>
    /// <param name="platform">The one-way platform on the same GameObject.</param>
    internal void Initialize(StraightMovingPlatform platform)
    {
        _platform = platform;
        _restingLayer = platform.gameObject.layer;
    }

    private void Update()
    {
        if (_platform == null)
        {
            return;
        }

        if (_platform.IsRunning)
        {
            _travelling = true;
            return;
        }

        if (_travelling)
        {
            ReleaseControl();
        }
    }

    private void ReleaseControl()
    {
        _travelling = false;
        if (gameObject.layer != _restingLayer)
        {
            gameObject.layer = _restingLayer;
        }

        if (Core.Input != null)
        {
            Core.Input.SetBlocker(InputBlockName, false);
        }
    }

    private void OnDestroy()
    {
        if (_travelling || gameObject.layer != _restingLayer)
        {
            ReleaseControl();
        }
    }
}
