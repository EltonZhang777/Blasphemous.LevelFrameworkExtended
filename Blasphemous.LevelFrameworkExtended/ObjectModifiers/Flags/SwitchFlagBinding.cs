#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;

/// <summary>
/// Binds the single <see cref="SwitchFlagProperties.Key"/> property into the flag id the game will
/// actually use, and reports the stage-two diagnostics for that key.
/// </summary>
/// <remarks>
/// <para>
/// Binding goes through <see cref="PropertiesBinder"/>, so a name this type does not declare keeps
/// the binder's existing <see cref="PropertiesDiagnosticKind.UnknownKey"/> warning and no input
/// throws. This class adds only the decisions the generic binder cannot make: a missing key is
/// silent, an empty or whitespace-only value yields no flag id, and a value the game would rewrite
/// becomes one warning plus the rewritten spelling.
/// </para>
/// <para>
/// The rewritten spelling mirrors the game's own <c>EventManager.GetFormattedId</c>:
/// <c>id.Replace(' ', '_').ToUpper()</c>. That method is culture-sensitive, so this one is too;
/// using an invariant casing here would name a spelling the game may not use.
/// </para>
/// </remarks>
public static class SwitchFlagBinding
{
    /// <summary>Binds a raw <c>ObjectData.properties</c> array.</summary>
    /// <param name="raw">
    /// Elements to parse. A <see langword="null"/> array behaves like an empty array.
    /// </param>
    /// <returns>
    /// The flag id to write, or no flag, together with stage one's diagnostics followed by this
    /// binder's stage-two diagnostics.
    /// </returns>
    public static SwitchFlagBindResult Bind(string?[]? raw)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(raw);
        SwitchFlagBindResult stageTwo = Bind(parsed);
        if (parsed.Diagnostics.Count == 0)
        {
            return stageTwo;
        }

        List<PropertiesDiagnostic> diagnostics =
            new(parsed.Diagnostics.Count + stageTwo.Diagnostics.Count);
        diagnostics.AddRange(parsed.Diagnostics);
        diagnostics.AddRange(stageTwo.Diagnostics);
        return new SwitchFlagBindResult(stageTwo.FlagId, diagnostics);
    }

    /// <summary>Binds pairs that stage one has already produced.</summary>
    /// <param name="parsed">Pairs produced by <see cref="PropertiesParser"/>.</param>
    /// <returns>
    /// The flag id to write, or no flag, together with this binder's stage-two diagnostics only.
    /// Stage-one diagnostics stay with the caller that owns the parse.
    /// </returns>
    public static SwitchFlagBindResult Bind(PropertiesParseResult? parsed)
    {
        if (parsed == null)
        {
            PropertiesBindResult<SwitchFlagProperties> missing =
                PropertiesBinder.Bind<SwitchFlagProperties>((PropertiesParseResult)null!);
            return new SwitchFlagBindResult(null, new List<PropertiesDiagnostic>(missing.Diagnostics));
        }

        PropertiesBindResult<SwitchFlagProperties> bound =
            PropertiesBinder.Bind<SwitchFlagProperties>(parsed);
        List<PropertiesDiagnostic> diagnostics = new(bound.Diagnostics);

        string? declared = bound.Value?.FlagChangedOnTrigger;
        if (string.IsNullOrEmpty(declared) || declared!.Trim().Length == 0)
        {
            return new SwitchFlagBindResult(null, diagnostics);
        }

        string normalised = Normalize(declared);
        if (!string.Equals(declared, normalised, StringComparison.Ordinal))
        {
            diagnostics.Add(new PropertiesDiagnostic(
                FindIndex(parsed, SwitchFlagProperties.Key),
                PropertiesDiagnosticKind.NormalisedValue,
                PropertiesDiagnosticSeverity.Warning,
                SwitchFlagProperties.Key,
                "Property '" + SwitchFlagProperties.Key + "' value '" + declared
                    + "' will be normalised by the game to '" + normalised
                    + "'; that normalised spelling will be written."));
        }

        return new SwitchFlagBindResult(normalised, diagnostics);
    }

    /// <summary>Formats a flag id the way the game's <c>EventManager.GetFormattedId</c> does.</summary>
    /// <param name="flagId">Flag id to format; may be empty.</param>
    /// <returns>The formatted spelling, with spaces replaced by underscores and the case raised.</returns>
    public static string Normalize(string? flagId)
    {
        if (flagId == null)
        {
            return string.Empty;
        }

        return flagId.Replace(' ', '_').ToUpper();
    }

    /// <summary>Finds the source element index of the declared key.</summary>
    /// <param name="parsed">Pairs supplied to the binder.</param>
    /// <param name="name">Declared key to locate.</param>
    /// <returns>The element index, or -1 when the pair is not present.</returns>
    private static int FindIndex(PropertiesParseResult parsed, string name)
    {
        foreach (PropertiesEntry entry in parsed.Entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry.Index;
            }
        }

        return -1;
    }
}

/// <summary>Result of binding the switch flag property.</summary>
public sealed class SwitchFlagBindResult
{
    /// <summary>
    /// The game-normalised flag id to write, or <see langword="null"/> when the key is absent or
    /// unusable. A <see langword="null"/> value always means "write nothing".
    /// </summary>
    public string? FlagId { get; }
    /// <summary>Problems found while binding; the raw overload also forwards stage one's diagnostics.</summary>
    public List<PropertiesDiagnostic> Diagnostics { get; }

    internal SwitchFlagBindResult(string? flagId, List<PropertiesDiagnostic> diagnostics)
    {
        FlagId = flagId;
        Diagnostics = diagnostics;
    }
}
