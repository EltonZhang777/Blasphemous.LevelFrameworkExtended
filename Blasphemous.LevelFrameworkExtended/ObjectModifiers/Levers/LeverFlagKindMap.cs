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
/// A new one-shot or elevator variant must be added here. An id this table does not name has no
/// family, and a placement without a family gets no flag writer at all: the fallback is "write
/// nothing", never "behave like the one family that may lower a flag".
/// </para>
/// </remarks>
internal static class LeverFlagKindMap
{
    /// <summary>Tries to resolve the switch family of a lever type id.</summary>
    /// <param name="typeId">Registered lever type id, for example <c>trap-lever</c>.</param>
    /// <param name="kind">
    /// <see cref="SwitchFlagKind.OneShotLever"/> for a lever that stays down,
    /// <see cref="SwitchFlagKind.ElevatorLever"/> for an elevator lever that returns to rest, or
    /// <see cref="SwitchFlagKind.MultipleActivationLever"/> for a lever that can be pulled again.
    /// Unspecified when this method returns <see langword="false"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> when the id is in the table; <see langword="false"/> when it is not,
    /// which means the placement has no flag family and must not carry a writer.
    /// </returns>
    internal static bool TryFor(string typeId, out SwitchFlagKind kind)
    {
        switch (typeId)
        {
            case "trap-lever":
            case "trap-switch-convent-golden":
                kind = SwitchFlagKind.OneShotLever;
                return true;
            case "trap-lever-up":
            case "trap-lever-top-elevator":
            case "trap-lever-bottom-elevator":
                kind = SwitchFlagKind.ElevatorLever;
                return true;
            case "trap-switch-convent-golden-multiple":
            case "trap-lever-multiple":
            case "trap-lever-top":
            case "trap-lever-top-2":
            case "trap-lever-bottom":
            case "trap-lever-down":
                kind = SwitchFlagKind.MultipleActivationLever;
                return true;
            default:
                kind = default;
                return false;
        }
    }
}
