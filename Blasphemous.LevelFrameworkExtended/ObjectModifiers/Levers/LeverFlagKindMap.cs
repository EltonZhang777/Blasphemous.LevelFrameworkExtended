#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>
/// Maps a registered lever type id to the flag family its behaviour belongs to.
/// </summary>
/// <remarks>
/// <para>
/// This is the only place that decides which levers may lower a flag again. It is read while the
/// registry builds its creators, not per placement at runtime, and it lives beside
/// <see cref="LeverModifier"/> because the lever variant is the fact the decision depends on.
/// </para>
/// <para>
/// A new one-shot or elevator variant must be added here; every id this table does not name is
/// treated as a multiple-activation lever, which is the only family that writes false.
/// </para>
/// </remarks>
internal static class LeverFlagKindMap
{
    /// <summary>Returns the switch family of a lever type id.</summary>
    /// <param name="typeId">Registered lever type id, for example <c>trap-lever</c>.</param>
    /// <returns>
    /// <see cref="SwitchFlagKind.OneShotLever"/> for a lever that stays down,
    /// <see cref="SwitchFlagKind.ElevatorLever"/> for an elevator lever that returns to rest, and
    /// <see cref="SwitchFlagKind.MultipleActivationLever"/> for every other lever.
    /// </returns>
    internal static SwitchFlagKind For(string typeId)
    {
        switch (typeId)
        {
            case "trap-lever":
            case "trap-switch-convent-golden":
                return SwitchFlagKind.OneShotLever;
            case "trap-lever-up":
            case "trap-lever-top-elevator":
            case "trap-lever-bottom-elevator":
                return SwitchFlagKind.ElevatorLever;
            default:
                return SwitchFlagKind.MultipleActivationLever;
        }
    }
}
