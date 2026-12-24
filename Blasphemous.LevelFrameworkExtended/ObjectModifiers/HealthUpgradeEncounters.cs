#nullable enable
using System;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Chooses the vanilla Dagger Lady encounter a health-upgrade placement grants, or a placement-owned
/// fallback when all six vanilla encounters are already spent.
/// </summary>
internal static class HealthUpgradeEncounters
{
    /// <summary>Number of life-upgrade encounters in the vanilla game.</summary>
    internal const int Count = 6;

    /// <summary>The donor FSM that runs the Dagger Lady interaction.</summary>
    internal const string FsmName = "Interaction with NPC";

    /// <summary>The integer variable that selects the altar branch in the donor FSM.</summary>
    internal const string LocationVariable = "Location";

    private const string FlagPrefix = "lfx-health-";

    /// <summary>Returns the vanilla flag written after the encounter at <paramref name="location"/>.</summary>
    internal static string FlagFor(int location)
    {
        return "DAGGER_ENCOUNTER_" + (location + 1) + "_DONE";
    }

    /// <summary>Returns the placement-owned flag for an automatic completed-save upgrade.</summary>
    /// <remarks>
    /// The suffix is uppercase UTF-8 hexadecimal of the placement identity, so two different
    /// identities cannot collide after the game uppercases the flag and replaces spaces.
    /// </remarks>
    internal static string PlacementFlag(string? editId, string? typeId)
    {
        return PlacementFlagEncoding.Derive(FlagPrefix, editId, typeId);
    }

    /// <summary>Returns whether <paramref name="flag"/> is one of the six vanilla encounter flags.</summary>
    internal static bool IsEncounterFlag(string? flag)
    {
        for (int location = 0; location < Count; location++)
        {
            if (string.Equals(FlagFor(location), flag, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Plans how a placement grants its life upgrade without changing game state.
    /// </summary>
    /// <param name="requested">The explicit <c>location</c> property, or <c>null</c> when absent.</param>
    /// <param name="isSpent">Returns whether a vanilla encounter flag is already set.</param>
    /// <param name="editId">The placement identity, used only for an automatic completed-save encounter.</param>
    /// <param name="typeId">The registered type, used when the edit id is absent.</param>
    /// <remarks>
    /// An absent location takes the first unused vanilla encounter. Once all six are spent it plans
    /// one placement-owned encounter at location zero; the modifier must then rebind the donor's
    /// encounter flag actions and check that the rebind succeeded. Explicit out-of-range or spent
    /// locations are refused rather than falling back.
    /// </remarks>
    internal static HealthUpgradePlan Plan(
        int? requested,
        Func<int, bool> isSpent,
        string? editId,
        string? typeId)
    {
        if (requested.HasValue)
        {
            int location = requested.Value;
            if (location < 0 || location >= Count)
            {
                return HealthUpgradePlan.Refused(
                    "location " + location + " is outside the six vanilla life-upgrade encounters (0-5).");
            }

            if (isSpent(location))
            {
                return HealthUpgradePlan.Refused(
                    "location " + location + " is already a spent life-upgrade encounter ("
                    + FlagFor(location) + " is set).");
            }

            return HealthUpgradePlan.Vanilla(location);
        }

        for (int location = 0; location < Count; location++)
        {
            if (!isSpent(location))
            {
                return HealthUpgradePlan.Vanilla(location);
            }
        }

        return HealthUpgradePlan.Placement(0, PlacementFlag(editId, typeId));
    }

    /// <summary>
    /// Checks whether the donor actions needed to apply a plan succeeded.
    /// </summary>
    /// <param name="plan">The disposition returned by <see cref="Plan"/>.</param>
    /// <param name="locationWritten">Whether the donor FSM accepted the <c>Location</c> integer.</param>
    /// <param name="encounterFlagsRebound">
    /// Whether every vanilla encounter flag check and write was rebound. Ignored for a vanilla plan.
    /// </param>
    internal static HealthUpgradeOutcome Complete(
        HealthUpgradePlan plan,
        bool locationWritten,
        bool encounterFlagsRebound)
    {
        if (plan.IsRefused)
        {
            return HealthUpgradeOutcome.Refused(plan.Message);
        }

        if (!locationWritten)
        {
            return HealthUpgradeOutcome.Refused(
                "the donor FSM '" + FsmName + "' has no '" + LocationVariable
                + "' integer variable, so the life-upgrade encounter cannot be chosen.");
        }

        if (plan.RequiresPlacementFlag && !encounterFlagsRebound)
        {
            return HealthUpgradeOutcome.Refused(
                "the donor FSM '" + FsmName
                + "' no longer checks or writes the vanilla encounter flags, so the granted life upgrade could not be kept separate from vanilla progress.");
        }

        return HealthUpgradeOutcome.Success();
    }
}

/// <summary>The kind of encounter selected by <see cref="HealthUpgradeEncounters.Plan"/>.</summary>
internal enum HealthUpgradePlanStatus
{
    /// <summary>A vanilla encounter the donor FSM already knows how to grant.</summary>
    VanillaEncounter,

    /// <summary>A placement-owned extra encounter for a completed save.</summary>
    PlacementEncounter,

    /// <summary>An explicit location that must not be granted.</summary>
    Refused,
}

/// <summary>The game-state-free disposition of a health-upgrade placement.</summary>
internal readonly struct HealthUpgradePlan
{
    private HealthUpgradePlan(
        HealthUpgradePlanStatus status,
        int location,
        string flag,
        string message)
    {
        Status = status;
        Location = location;
        Flag = flag;
        Message = message;
    }

    /// <summary>The selected outcome.</summary>
    internal HealthUpgradePlanStatus Status { get; }

    /// <summary>The zero-based encounter branch written into the donor FSM.</summary>
    internal int Location { get; }

    /// <summary>The placement-owned flag for a completed-save encounter; empty otherwise.</summary>
    internal string Flag { get; }

    /// <summary>The diagnostic for a refused plan; empty otherwise.</summary>
    internal string Message { get; }

    /// <summary>Whether the placement must be discarded with <see cref="Message"/>.</summary>
    internal bool IsRefused => Status == HealthUpgradePlanStatus.Refused;

    /// <summary>Whether the modifier must rebind the donor's vanilla flag actions.</summary>
    internal bool RequiresPlacementFlag => Status == HealthUpgradePlanStatus.PlacementEncounter;

    internal static HealthUpgradePlan Vanilla(int location)
    {
        return new HealthUpgradePlan(HealthUpgradePlanStatus.VanillaEncounter, location, string.Empty, string.Empty);
    }

    internal static HealthUpgradePlan Placement(int location, string flag)
    {
        return new HealthUpgradePlan(HealthUpgradePlanStatus.PlacementEncounter, location, flag, string.Empty);
    }

    internal static HealthUpgradePlan Refused(string message)
    {
        return new HealthUpgradePlan(HealthUpgradePlanStatus.Refused, -1, string.Empty, message);
    }
}

/// <summary>The result of applying a health-upgrade plan to a concrete donor FSM.</summary>
internal readonly struct HealthUpgradeOutcome
{
    private HealthUpgradeOutcome(bool granted, string message)
    {
        Granted = granted;
        Message = message;
    }

    /// <summary>Whether the placement stays active and grants its upgrade.</summary>
    internal bool Granted { get; }

    /// <summary>The diagnostic for a discarded placement; empty when granted.</summary>
    internal string Message { get; }

    internal static HealthUpgradeOutcome Success()
    {
        return new HealthUpgradeOutcome(true, string.Empty);
    }

    internal static HealthUpgradeOutcome Refused(string message)
    {
        return new HealthUpgradeOutcome(false, message);
    }
}
