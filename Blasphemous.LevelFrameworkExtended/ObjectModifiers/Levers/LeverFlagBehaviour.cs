#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Framework.Managers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>Mirrors one lever placement's consumed transition into its configured flag.</summary>
/// <remarks>
/// This component is attached only when the placement declared a usable
/// <c>flag_changed_on_trigger</c>. A lever without it has no component to find, so the Harmony
/// adapter cannot write anything for a vanilla lever or for a placement whose declaration was
/// absent or empty.
/// </remarks>
internal sealed class LeverFlagBehaviour : MonoBehaviour
{
    private SwitchFlagPolicy? _policy;
    private SwitchFlagKind _kind;

    /// <summary>Stores the flag and switch family later transitions are judged with.</summary>
    /// <param name="policy">Policy built from the placement's binding; it must be able to write.</param>
    /// <param name="kind">Switch family of the lever variant.</param>
    internal void Initialize(SwitchFlagPolicy policy, SwitchFlagKind kind)
    {
        _policy = policy;
        _kind = kind;
    }

    /// <summary>Writes the flag the policy asks for after one observed gameplay transition.</summary>
    /// <param name="wasConsumed">The lever's persisted consumed state before the interaction.</param>
    /// <param name="isConsumed">The lever's persisted consumed state after the interaction.</param>
    internal void Observe(bool wasConsumed, bool isConsumed)
    {
        SwitchFlagPolicy? policy = _policy;
        if (policy == null || !policy.CanWrite)
            return;

        SwitchFlagDecision decision = policy.Decide(
            _kind,
            new SwitchFlagTransition(wasConsumed, isConsumed));
        if (!decision.ShouldWrite)
            return;

        Core.Events.SetFlag(policy.FlagId!, decision.Value);
    }
}
