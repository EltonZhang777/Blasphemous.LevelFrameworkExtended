using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using Framework.Managers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Places a health-upgrade clone that grants one of the six vanilla life-upgrade encounters.
/// </summary>
/// <remarks>
/// <para>
/// The donor is the Dagger Lady NPC. Its PlayMaker FSM keeps the encounter index in an integer
/// variable named <c>Location</c>: the value selects which <c>DAGGER_ENCOUNTER_n_DONE</c> flag is
/// checked and later raised, so the mod only has to choose an unused index and write it.
/// </para>
/// <para>
/// Two placements must not grant the same encounter. An explicit <c>location</c> is refused when
/// its flag is already set, an absent one takes the first unused flag, and an exhausted pool
/// discards the placement with one diagnostic. The encounter flags, not a <c>UniqueId</c>, are this
/// donor's save record; the NPC carries no <c>UniqueId</c>.
/// </para>
/// </remarks>
internal sealed class HealthUpgradeModifier : IModifier, IPropertiesContract
{
    private const string FsmName = "Interaction with NPC";
    private const string LocationVariable = "Location";

    /// <summary>
    /// Parses this object's properties, reports their diagnostics and delegates.
    /// This overload exists for callers that do not go through the registration path.
    /// </summary>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(data.id, parsed.Diagnostics);
        Apply(obj, data, parsed);
    }

    /// <summary>Chooses an unused encounter and writes it onto the donor's FSM.</summary>
    /// <param name="obj">The loaded donor clone.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(parsed);
        PropertiesDiagnosticLog.Report(data.id, bound.Diagnostics);
        HealthUpgradeProperties properties = bound.Value ?? new HealthUpgradeProperties();

        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(
            properties.Location,
            location => Core.Events.GetFlag(HealthUpgradeEncounters.FlagFor(location)));

        if (choice.Status != HealthUpgradeLocationStatus.Resolved)
        {
            Discard(obj, data, choice.Message);
            return;
        }

        if (!DonorPlayMaker.TrySetInt(obj, FsmName, LocationVariable, choice.Location))
        {
            Discard(obj, data, "the donor FSM '" + FsmName + "' has no '" + LocationVariable
                + "' integer variable, so the life-upgrade encounter cannot be chosen.");
            return;
        }

        obj.name = data.type;
        DonorIdentity.Assign(obj, data.id, data.type);
    }

    private static void Discard(GameObject obj, ObjectData data, string message)
    {
        obj.SetActive(false);
        Object.Destroy(obj);
        ModLog.Error(data.id + ": " + message);
    }
}
