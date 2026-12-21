#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Game-facing operations through which a health-upgrade placement is applied or discarded.
/// </summary>
/// <remarks>
/// The modifier core chooses and validates the encounter without referencing Unity. The production
/// adapter wraps the loaded donor clone; tests use a recording fake to observe this boundary.
/// </remarks>
internal interface IHealthUpgradePlacement
{
    /// <summary>Writes the selected encounter branch into the donor FSM.</summary>
    /// <param name="location">Zero-based vanilla encounter branch, 0 to 5.</param>
    /// <returns>Whether the FSM accepted the integer.</returns>
    bool TrySetLocation(int location);

    /// <summary>Rebinds every vanilla encounter check and write to the placement-owned flag.</summary>
    /// <param name="flag">Encoded placement-owned flag.</param>
    /// <returns>Whether at least one encounter check and one encounter write were rebound.</returns>
    bool TryRebindEncounterFlags(string flag);

    /// <summary>Deactivates a clone that must not remain usable.</summary>
    void Deactivate();

    /// <summary>Destroys a clone that must not remain usable.</summary>
    void Destroy();

    /// <summary>Names the clone as its registered object type.</summary>
    /// <param name="typeId">Registered type id.</param>
    void SetName(string typeId);

    /// <summary>Assigns the clone's per-placement save identity.</summary>
    /// <param name="editId">Placement identity from the edit.</param>
    /// <param name="typeId">Registered type id used when the edit id is absent.</param>
    void AssignIdentity(string? editId, string typeId);

    /// <summary>Reports the diagnostic for a discarded clone.</summary>
    /// <param name="message">Diagnostic, including the placement id.</param>
    void LogError(string message);
}

/// <summary>
/// Owns the complete modifier-facing health-upgrade sequence: plan, write, rebind, decide, and
/// either finalize or discard the placement.
/// </summary>
/// <remarks>
/// This type deliberately has no Unity or PlayMaker references. The production modifier supplies
/// an adapter for the concrete clone, while the regression tests supply a recording placement and
/// exercise the same plan, rebind requirement, completion rule, and side-effect ordering.
/// </remarks>
internal static class HealthUpgradeModifierCore
{
    /// <summary>Applies one health-upgrade placement through the supplied game-facing port.</summary>
    /// <param name="properties">Properties already bound by the production property pipeline.</param>
    /// <param name="isSpent">Returns whether a vanilla encounter flag is already set.</param>
    /// <param name="editId">Placement identity, used for automatic flags and diagnostics.</param>
    /// <param name="typeId">Registered type id, used as a naming and identity fallback.</param>
    /// <param name="placement">Operations on the concrete donor clone.</param>
    /// <returns>The completion disposition. A non-granted outcome has already been discarded.</returns>
    internal static HealthUpgradeOutcome Apply(
        HealthUpgradeProperties properties,
        Func<int, bool> isSpent,
        string editId,
        string typeId,
        IHealthUpgradePlacement placement)
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(properties.Location, isSpent, editId, typeId);
        if (plan.IsRefused)
        {
            Discard(placement, editId, plan.Message);
            return HealthUpgradeOutcome.Refused(plan.Message);
        }

        bool locationWritten = placement.TrySetLocation(plan.Location);

        // The vanilla Dagger Lady discards herself after the sixth encounter. A placed clone on a
        // completed save gets one placement-owned encounter instead of being silently dropped. All
        // encounter checks and writes must move together; a partial rebind would still read or
        // clear a vanilla progress flag.
        bool encounterFlagsRebound = !plan.RequiresPlacementFlag
            || (locationWritten && placement.TryRebindEncounterFlags(plan.Flag));

        HealthUpgradeOutcome outcome = HealthUpgradeEncounters.Complete(
            plan,
            locationWritten,
            encounterFlagsRebound);
        if (!outcome.Granted)
        {
            Discard(placement, editId, outcome.Message);
            return outcome;
        }

        placement.SetName(typeId);
        placement.AssignIdentity(editId, typeId);
        return outcome;
    }

    private static void Discard(IHealthUpgradePlacement placement, string editId, string message)
    {
        placement.Deactivate();
        placement.Destroy();
        placement.LogError(editId + ": " + message);
    }
}
