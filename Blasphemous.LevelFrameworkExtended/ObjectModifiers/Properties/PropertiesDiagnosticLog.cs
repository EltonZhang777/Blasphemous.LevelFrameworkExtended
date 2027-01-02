using Blasphemous.ModdingAPI;
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Reports <see cref="PropertiesDiagnostic"/> instances as log entries.
/// </summary>
/// <remarks>
/// This is the only place where a diagnostic's severity becomes a log level, so the rule is
/// defined once: malformed input and binding failures are errors, while unknown names and empty
/// values are warnings. <see cref="PropertiesParser"/> emits <c>EmptyValue</c> at
/// <see cref="PropertiesDiagnosticSeverity.Warning"/>, so a blank
/// <c>flag_changed_on_trigger</c> reaches the player as exactly one warning and never fails a scene.
/// <see cref="PropertiesParser"/> and <see cref="PropertiesBinder"/> never reference logging: they
/// return data, and the caller decides whether to report it, abandon an object or carry on.
/// </remarks>
public static class PropertiesDiagnosticLog
{
    /// <summary>Reports every diagnostic of one object at the level its severity names.</summary>
    /// <param name="id">Identifier of the object the properties belong to.</param>
    /// <param name="diagnostics">Diagnostics from either stage; may be empty.</param>
    public static void Report(string id, List<PropertiesDiagnostic> diagnostics)
    {
        Report(id, diagnostics, Write);
    }

    /// <summary>Reports each diagnostic through an explicit severity-to-output writer.</summary>
    /// <param name="id">Identifier of the object the properties belong to.</param>
    /// <param name="diagnostics">Diagnostics to report; a null list is ignored.</param>
    /// <param name="write">Receives the object id, original severity and original message of each entry.</param>
    internal static void Report(
        string id,
        List<PropertiesDiagnostic> diagnostics,
        Action<string, PropertiesDiagnosticSeverity, string> write)
    {
        if (diagnostics == null)
        {
            return;
        }
        if (write == null)
        {
            throw new ArgumentNullException(nameof(write));
        }

        foreach (PropertiesDiagnostic diagnostic in diagnostics)
        {
            write(id, diagnostic.Severity, diagnostic.Message);
        }
    }

    private static void Write(string id, PropertiesDiagnosticSeverity severity, string message)
    {
        if (severity == PropertiesDiagnosticSeverity.Error)
        {
            ModLog.Error(id + ": " + message);
        }
        else
        {
            ModLog.Warn(id + ": " + message);
        }
    }
}
