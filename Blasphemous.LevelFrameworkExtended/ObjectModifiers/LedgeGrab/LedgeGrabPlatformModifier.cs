#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Blasphemous.ModdingAPI;
using System;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>
/// Opt-in composition for an allowlisted property-bound platform. It participates in the
/// existing properties contract once, partitions the already-parsed result, lets the original
/// platform modifier finish configuring the object, and only then installs a valid grab plan.
/// </summary>
internal sealed class LedgeGrabPlatformModifier : IModifier, IPropertiesContract, IPropertiesDiagnosticOwner
{
    private readonly IPropertiesContract _platform;
    private readonly ILedgeGrabPlanInstaller _installer;
    private readonly Action<string, LedgeGrabDiagnostic> _report;

    internal LedgeGrabPlatformModifier(IPropertiesContract platform)
        : this(platform, new UnityLedgeGrabPlanInstaller(), ReportToLog)
    {
    }

    internal LedgeGrabPlatformModifier(
        IPropertiesContract platform,
        ILedgeGrabPlanInstaller installer,
        Action<string, LedgeGrabDiagnostic> report)
    {
        _platform = platform ?? throw new ArgumentNullException(nameof(platform));
        _installer = installer ?? throw new ArgumentNullException(nameof(installer));
        _report = report ?? throw new ArgumentNullException(nameof(report));
    }

    internal IPropertiesContract Platform => _platform;
    internal ILedgeGrabPlanInstaller Installer => _installer;

    bool IPropertiesDiagnosticOwner.Claims(
        PropertiesDiagnostic diagnostic,
        PropertiesParseResult parsed,
        string?[]? rawProperties)
    {
        return LedgeGrabConfiguration.Claims(diagnostic, parsed, rawProperties);
    }

    /// <summary>
    /// Fallback for callers that bypass registration. Uses the same single parse and reports the
    /// unclaimed shared diagnostics once before evaluating the grab decision.
    /// </summary>
    public void Apply(GameObject obj, ObjectData data)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);
        PropertiesDiagnosticLog.Report(
            data.id,
            PropertiesDiagnosticOwnership.Unclaimed(this, parsed, data.properties));
        Apply(obj, data, parsed);
    }

    /// <summary>
    /// Runs the original platform modifier with its non-grab rows, then installs or reports the
    /// grab consumer's own outcome. No shared parser diagnostic is ever reported a second time.
    /// </summary>
    public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
    {
        LedgeGrabDecision decision = LedgeGrabConfiguration.Decide(data.properties, parsed);

        // The original modifier always gets its valid, non-grab configuration first. A rejected
        // or failed grab never rolls this call back.
        _platform.Apply(obj, data, decision.PlatformProperties);

        if (decision.Status == LedgeGrabDecisionStatus.Disabled)
        {
            return;
        }

        if (decision.Status == LedgeGrabDecisionStatus.Rejected)
        {
            foreach (LedgeGrabDiagnostic diagnostic in decision.Diagnostics)
            {
                _report(data.id, diagnostic);
            }
            return;
        }

        LedgeGrabInstallResult result = _installer.Install(obj, data.id, decision.Plan!);
        if (result.Failure != null)
        {
            _report(data.id, result.Failure);
        }
        foreach (LedgeGrabDiagnostic cleanupFailure in result.CleanupFailures)
        {
            _report(data.id, cleanupFailure);
        }
    }

    private static void ReportToLog(string objectId, LedgeGrabDiagnostic diagnostic)
    {
        ModLog.Error(objectId + ": " + diagnostic.Message);
    }
}
