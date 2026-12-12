using Framework.Managers;
using System;
using Tools.Level.Actionables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// Unfolds one placed folded ladder when its flag is true, and never closes it again.
/// </summary>
/// <remarks>
/// <para>
/// The folded-ladder modifier attaches this component and hands it the ladder and its
/// <c>open_flag</c>. The flag can turn true after the room has loaded, so the component subscribes
/// to <see cref="EventManager.OnFlagChanged"/>; it also re-reads the flag on a short interval until
/// the ladder has unfolded once, because restoring a save writes flag values without raising that
/// event, and the ladder may have been placed before the values were restored.
/// </para>
/// <para>
/// Opening goes through <see cref="ActionableLadder.Use"/>, the vanilla path that starts the grow
/// animation over the ladder's own <c>maxSeconds</c>. <c>Use</c> toggles, so it is only called for a
/// ladder that reports itself as closed; after the first unfold this component stops, because the
/// ladder is a one-way latch and nothing in this mod closes it.
/// </para>
/// </remarks>
internal sealed class FoldedLadderBehaviour : MonoBehaviour
{
    /// <summary>How often the flag is re-read while the ladder is still folded.</summary>
    private const float PollInterval = 0.5f;

    private readonly FoldedLadderState _state = new();

    private ActionableLadder _ladder;
    private string _formattedFlag = string.Empty;
    private float _pollTimer;
    private bool _subscribed;

    /// <summary>Starts watching the flag and unfolds the ladder if it is already true.</summary>
    /// <param name="ladder">The placed ladder that owns this component.</param>
    /// <param name="openFlag">The configured <c>open_flag</c>, as the author wrote it.</param>
    internal void Initialize(ActionableLadder ladder, string openFlag)
    {
        _ladder = ladder;
        _formattedFlag = Core.Events.GetFormattedId(openFlag);
        Core.Events.OnFlagChanged += OnFlagChanged;
        _subscribed = true;
        UnfoldIfFlagIsTrue();
    }

    private void Update()
    {
        if (_state.HasOpened)
        {
            return;
        }

        _pollTimer += Time.unscaledDeltaTime;
        if (_pollTimer < PollInterval)
        {
            return;
        }

        _pollTimer = 0f;
        UnfoldIfFlagIsTrue();
    }

    private void OnFlagChanged(string flag, bool flagActive)
    {
        if (!flagActive || !string.Equals(flag, _formattedFlag, StringComparison.Ordinal))
        {
            return;
        }

        UnfoldIfFlagIsTrue();
    }

    private void UnfoldIfFlagIsTrue()
    {
        if (_ladder == null)
        {
            return;
        }

        if (!_state.TryOpen(Core.Events.GetFlag(_formattedFlag), _ladder.IsOpenOrActivated()))
        {
            return;
        }

        _ladder.Use();
    }

    private void OnDestroy()
    {
        if (!_subscribed)
        {
            return;
        }

        Core.Events.OnFlagChanged -= OnFlagChanged;
        _subscribed = false;
    }
}
