#nullable enable
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Parses <c>ObjectData.properties</c> elements as a flat list of scalar key/value pairs.
/// </summary>
/// <remarks>
/// This is the single stage-one parser described by ADR 0004. It only splits text: it knows
/// nothing about target types, never converts value case, and never throws. Every problem is
/// returned as a diagnostic so the caller decides whether to log it or abandon the object.
/// </remarks>
public static class PropertiesParser
{
    /// <summary>
    /// Splits a raw properties array into ordered key/value pairs plus diagnostics.
    /// </summary>
    /// <param name="raw">
    /// Elements to split. A <see langword="null"/> array is treated as an empty array, and a
    /// <see langword="null"/> element is skipped with a diagnostic.
    /// </param>
    /// <returns>The parsed pairs and every problem found while parsing.</returns>
    public static PropertiesParseResult Parse(string?[]? raw)
    {
        List<PropertiesEntry> entries = [];
        List<PropertiesDiagnostic> diagnostics = [];
        Dictionary<string, int> indexByName = new(StringComparer.OrdinalIgnoreCase);
        if (raw == null)
        {
            return new PropertiesParseResult(entries, diagnostics);
        }

        for (int index = 0; index < raw.Length; index++)
        {
            string? element = raw[index];
            if (element == null)
            {
                diagnostics.Add(Diagnostic(
                    index,
                    PropertiesDiagnosticKind.NullElement,
                    PropertiesDiagnosticSeverity.Error,
                    null,
                    $"properties[{index}]: element is null"));
                continue;
            }

            int separator = element.IndexOf('=');
            if (separator < 0)
            {
                diagnostics.Add(Diagnostic(
                    index,
                    PropertiesDiagnosticKind.MissingSeparator,
                    PropertiesDiagnosticSeverity.Error,
                    null,
                    $"properties[{index}]: element '{element.Trim()}' has no '=' separator"));
                continue;
            }

            string name = element.Substring(0, separator).Trim();
            if (name.Length == 0)
            {
                diagnostics.Add(Diagnostic(
                    index,
                    PropertiesDiagnosticKind.EmptyName,
                    PropertiesDiagnosticSeverity.Error,
                    null,
                    $"properties[{index}]: element '{element.Trim()}' has an empty name"));
                continue;
            }

            string value = element.Substring(separator + 1).Trim();
            if (value.Length == 0)
            {
                diagnostics.Add(Diagnostic(
                    index,
                    PropertiesDiagnosticKind.EmptyValue,
                    PropertiesDiagnosticSeverity.Warning,
                    name,
                    $"properties[{index}]: '{name}' has an empty value"));
                continue;
            }

            if (indexByName.TryGetValue(name, out int existing))
            {
                diagnostics.Add(Diagnostic(
                    index,
                    PropertiesDiagnosticKind.DuplicateName,
                    PropertiesDiagnosticSeverity.Error,
                    name,
                    $"properties[{index}]: '{name}' was already declared at properties[{entries[existing].Index}]; the later value wins"));
                entries[existing] = new PropertiesEntry(index, name, value);
                continue;
            }

            indexByName.Add(name, entries.Count);
            entries.Add(new PropertiesEntry(index, name, value));
        }

        return new PropertiesParseResult(entries, diagnostics);
    }

    private static PropertiesDiagnostic Diagnostic(
        int index,
        PropertiesDiagnosticKind kind,
        PropertiesDiagnosticSeverity severity,
        string? name,
        string message) =>
        new(index, kind, severity, name, message);
}

/// <summary>Result of parsing a raw properties array.</summary>
public sealed class PropertiesParseResult
{
    /// <summary>Successfully parsed pairs, in declaration order.</summary>
    /// <remarks>
    /// Each name appears at most once, matched ignoring case. A duplicate declaration replaces the
    /// pair in place, so the surviving entry keeps the position of the first declaration while
    /// carrying the last declaration's name and value text.
    /// </remarks>
    public List<PropertiesEntry> Entries { get; }
    /// <summary>Problems found while parsing, in element order.</summary>
    public List<PropertiesDiagnostic> Diagnostics { get; }

    internal PropertiesParseResult(List<PropertiesEntry> entries, List<PropertiesDiagnostic> diagnostics)
    {
        Entries = entries;
        Diagnostics = diagnostics;
    }
}

/// <summary>One parsed scalar property pair.</summary>
public sealed class PropertiesEntry
{
    /// <summary>Zero-based index of the raw element this pair's value came from.</summary>
    public int Index { get; }
    /// <summary>The name exactly as the author wrote it; matched ignoring case.</summary>
    public string Name { get; }
    /// <summary>The value with surrounding whitespace trimmed and its case preserved.</summary>
    public string Value { get; }

    internal PropertiesEntry(int index, string name, string value)
    {
        Index = index;
        Name = name;
        Value = value;
    }
}

/// <summary>Raised severity level of a <see cref="PropertiesDiagnostic"/>.</summary>
/// <remarks>
/// Stage one reports an empty value as <see cref="Warning"/> because the rest of the properties
/// still bind. Every other stage-one problem is an <see cref="Error"/>; stage two also uses this
/// vocabulary for its non-fatal findings, such as the unknown-key warning ADR 0004 introduces.
/// </remarks>
public enum PropertiesDiagnosticSeverity
{
    /// <summary>
    /// The element was ignored and no pair was produced. Missing separators, empty names, null
    /// elements and duplicate declarations are always this level.
    /// </summary>
    Error,
    /// <summary>
    /// The problem is not fatal. An empty value is skipped while the remaining properties still
    /// bind; stage two also reports non-fatal findings at this level.
    /// </summary>
    Warning
}

/// <summary>Category of problem reported by <see cref="PropertiesDiagnostic"/>.</summary>
public enum PropertiesDiagnosticKind
{
    /// <summary>The element contains no <c>=</c> separator.</summary>
    MissingSeparator,
    /// <summary>The text before the separator is empty after trimming.</summary>
    EmptyName,
    /// <summary>
    /// The text after the separator is empty after trimming. The pair is skipped and the input is
    /// treated as a <see cref="PropertiesDiagnosticSeverity.Warning"/>: the level still loads.
    /// </summary>
    EmptyValue,
    /// <summary>The array element is <see langword="null"/>.</summary>
    NullElement,
    /// <summary>An earlier element declares the same name ignoring case; the later one wins.</summary>
    DuplicateName,
    /// <summary>The target type declares no such name; the pair was ignored. Stage two only.</summary>
    UnknownKey,
    /// <summary>One property's value could not be converted; the others still bind. Stage two only.</summary>
    FieldBindFailed,
    /// <summary>
    /// A property the target object requires was not supplied; the object keeps the default its
    /// type declares. Stage two only.
    /// </summary>
    MissingRequired,
    /// <summary>No instance could be produced at all. Stage two only.</summary>
    DocumentBindFailed,
    /// <summary>
    /// The value is usable but the game rewrites it before reading or writing it; the rewritten
    /// form is what will be used. Stage two only.
    /// </summary>
    NormalisedValue
}

/// <summary>One problem found while parsing properties.</summary>
public sealed class PropertiesDiagnostic
{
    /// <summary>Zero-based index of the offending element in the raw array.</summary>
    public int Index { get; }
    /// <summary>Problem category.</summary>
    public PropertiesDiagnosticKind Kind { get; }
    /// <summary>Severity used by consumers to decide between warning and failure.</summary>
    public PropertiesDiagnosticSeverity Severity { get; }
    /// <summary>Name involved in the problem, or <see langword="null"/> when no name could be read.</summary>
    public string? Name { get; }
    /// <summary>Human-readable description for logging.</summary>
    public string Message { get; }

    internal PropertiesDiagnostic(
        int index,
        PropertiesDiagnosticKind kind,
        PropertiesDiagnosticSeverity severity,
        string? name,
        string message)
    {
        Index = index;
        Kind = kind;
        Severity = severity;
        Name = name;
        Message = message;
    }
}
