using Blasphemous.ModdingAPI;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Reports <see cref="PropertiesDiagnostic"/> instances as log entries.
/// </summary>
/// <remarks>
/// This is the only place where a diagnostic's severity becomes a log level, so the rule
/// "malformed input and binding failures are errors, unknown names are warnings" is defined once.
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
        if (diagnostics == null)
        {
            return;
        }

        foreach (PropertiesDiagnostic diagnostic in diagnostics)
        {
            if (diagnostic.Severity == PropertiesDiagnosticSeverity.Error)
            {
                ModLog.Error(id + ": " + diagnostic.Message);
            }
            else
            {
                ModLog.Warn(id + ": " + diagnostic.Message);
            }
        }
    }
}
