#nullable enable
using System;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// The six vanilla life-upgrade encounters granted by the Dagger Lady NPC.
/// </summary>
/// <remarks>
/// The donor's PlayMaker FSM switches on an integer variable named <c>Location</c>: value 0 raises
/// the event that checks and later writes <c>DAGGER_ENCOUNTER_1_DONE</c>, value 5 the one for
/// <c>DAGGER_ENCOUNTER_6_DONE</c>. The six shipped NPC instances carry values 0 to 5, one per
/// scene, so a placement asks for a location rather than a flag. The flag spelling is the one the
/// donor's FlagModification action writes; the modifier never invents a parallel flag.
/// </remarks>
internal static class HealthUpgradeEncounters
{
    /// <summary>Number of vanilla encounters, one per <c>Location</c> value.</summary>
    internal const int Count = 6;

    /// <summary>Returns the flag that records the encounter at a zero-based location.</summary>
    /// <param name="location">Zero-based encounter index, 0 to 5.</param>
    /// <returns>The vanilla completion flag written by the donor FSM.</returns>
    internal static string FlagFor(int location)
    {
        return "DAGGER_ENCOUNTER_" + (location + 1) + "_DONE";
    }

    /// <summary>
    /// Returns the mod-owned flag for a placement that has to fall back to its own encounter.
    /// </summary>
    /// <remarks>
    /// The donor FSM only knows the six vanilla encounters. Once all six are spent, an absent
    /// <c>location</c> still has to be placeable, so its encounter flags are rewritten to this
    /// per-placement flag. Two placements with different edit ids therefore grant two independent
    /// life upgrades without clearing or sharing any vanilla flag.
    /// </remarks>
    /// <param name="editId">The edit's <c>id</c>.</param>
    /// <param name="typeId">The registered type, used only when the edit id is absent.</param>
    /// <returns>A non-empty flag name unique to the placement.</returns>
    internal static string PlacementFlag(string? editId, string? typeId)
    {
        return "lfx-health-" + DonorIdentity.BaseId(editId, typeId);
    }

    /// <summary>Returns whether a donor flag name is one of the six encounter flags.</summary>
    /// <param name="flagName">The literal flag stored in a donor FSM action.</param>
    /// <returns><see langword="true"/> for the six <c>DAGGER_ENCOUNTER_n_DONE</c> names.</returns>
    internal static bool IsEncounterFlag(string? flagName)
    {
        for (int location = 0; location < Count; location++)
        {
            if (string.Equals(flagName, FlagFor(location), StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Chooses the encounter a placement will grant.</summary>
    /// <param name="requested">The edit's <c>location</c>, or <see langword="null"/> when absent.</param>
    /// <param name="isSpent">Returns whether an encounter flag is already set.</param>
    /// <returns>The chosen location, or a refusal with one diagnostic message.</returns>
    internal static HealthUpgradeLocation Resolve(int? requested, Func<int, bool> isSpent)
    {
        if (requested.HasValue)
        {
            int location = requested.Value;
            if (location < 0 || location >= Count)
            {
                return new HealthUpgradeLocation(
                    HealthUpgradeLocationStatus.OutOfRange,
                    -1,
                    "location " + location + " is outside the six vanilla life-upgrade encounters (0-5).");
            }

            if (isSpent(location))
            {
                return new HealthUpgradeLocation(
                    HealthUpgradeLocationStatus.LocationSpent,
                    location,
                    "location " + location + " is already a spent life-upgrade encounter ("
                        + FlagFor(location) + " is set).");
            }

            return new HealthUpgradeLocation(HealthUpgradeLocationStatus.Resolved, location, string.Empty);
        }

        for (int location = 0; location < Count; location++)
        {
            if (!isSpent(location))
            {
                return new HealthUpgradeLocation(HealthUpgradeLocationStatus.Resolved, location, string.Empty);
            }
        }

        return new HealthUpgradeLocation(
            HealthUpgradeLocationStatus.Exhausted,
            -1,
            "all six vanilla life-upgrade encounters are spent; the health upgrade was discarded.");
    }
}

/// <summary>Outcome of choosing a life-upgrade encounter.</summary>
internal enum HealthUpgradeLocationStatus
{
    /// <summary>The chosen location is unused and can grant its upgrade.</summary>
    Resolved,
    /// <summary>The requested location is not one of the six encounters.</summary>
    OutOfRange,
    /// <summary>The requested location's encounter flag is already set.</summary>
    LocationSpent,
    /// <summary>Every encounter flag is set, so an absent location has nothing left to choose.</summary>
    Exhausted
}

/// <summary>Result of <see cref="HealthUpgradeEncounters.Resolve"/>.</summary>
internal readonly struct HealthUpgradeLocation
{
    /// <summary>What the choice produced.</summary>
    internal HealthUpgradeLocationStatus Status { get; }
    /// <summary>The chosen zero-based location when <see cref="Status"/> is resolved, else -1.</summary>
    internal int Location { get; }
    /// <summary>One diagnostic sentence; empty when the choice resolved.</summary>
    internal string Message { get; }

    internal HealthUpgradeLocation(HealthUpgradeLocationStatus status, int location, string message)
    {
        Status = status;
        Location = location;
        Message = message;
    }
}
