using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Places a fervour-upgrade clone that reads and writes its own save flag.
/// </summary>
/// <remarks>
/// The donor is the baptismal font. Its PlayMaker FSM keeps the save flag in a string variable
/// named <c>Flag Name</c>; the FlagExists action reads it and the FlagModification action writes
/// it, so writing the variable is what makes each placement grant a separate upgrade. The donor's
/// own <c>UniqueId</c> is rewritten as well, because both the flag and the object record must be
/// per placement.
/// </remarks>
internal sealed class FervourUpgradeModifier : IModifier, IPropertiesContract
{
    private const string FsmName = "FSM";
    private const string FlagVariable = "Flag Name";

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

    /// <summary>Writes the placement's flag onto the donor's FSM and gives it its own identity.</summary>
    /// <param name="obj">The loaded donor clone.</param>
    /// <param name="data">The level data of the object.</param>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/> before this call.</param>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        PropertiesBindResult<FervourUpgradeProperties> bound =
            PropertiesBinder.Bind<FervourUpgradeProperties>(parsed);
        PropertiesDiagnosticLog.Report(data.id, bound.Diagnostics);
        FervourUpgradeProperties properties = bound.Value ?? new FervourUpgradeProperties();

        string flag = FervourUpgradeFlag.Resolve(properties.Flag, data.id, data.type);
        if (!DonorPlayMaker.TrySetString(obj, FsmName, FlagVariable, flag))
        {
            obj.SetActive(false);
            Object.Destroy(obj);
            ModLog.Error(data.id + ": the donor FSM '" + FsmName + "' has no '" + FlagVariable
                + "' string variable, so the fervour upgrade cannot be kept separate.");
            return;
        }

        obj.name = data.type;
        DonorIdentity.Assign(obj, data.id, data.type);
    }
}
