#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>The outcome of deciding what one platform's ledge-grab properties request.</summary>
internal enum LedgeGrabDecisionStatus
{
    /// <summary>No selector was supplied; the original platform modifier runs alone.</summary>
    Disabled,

    /// <summary>A valid supported selector produced a plan.</summary>
    Planned,

    /// <summary>The grab namespace was used but rejected; no grab resource may be installed.</summary>
    Rejected,
}

/// <summary>
/// A pure decision over one already-parsed property document. The platform properties are still
/// meant for the existing platform binder; grab diagnostics belong only to the new consumer.
/// </summary>
internal sealed class LedgeGrabDecision
{
    private LedgeGrabDecision(
        LedgeGrabDecisionStatus status,
        LedgeGrabPlan? plan,
        PropertiesParseResult platformProperties,
        IList<LedgeGrabDiagnostic> diagnostics)
    {
        Status = status;
        Plan = plan;
        PlatformProperties = platformProperties;
        Diagnostics = diagnostics;
    }

    internal LedgeGrabDecisionStatus Status { get; }
    internal LedgeGrabPlan? Plan { get; }
    internal PropertiesParseResult PlatformProperties { get; }
    internal IList<LedgeGrabDiagnostic> Diagnostics { get; }

    internal static LedgeGrabDecision Disabled(PropertiesParseResult platformProperties)
    {
        return new(LedgeGrabDecisionStatus.Disabled, null, platformProperties, new LedgeGrabDiagnostic[0]);
    }

    internal static LedgeGrabDecision Planned(PropertiesParseResult platformProperties, LedgeGrabPlan plan)
    {
        return new(LedgeGrabDecisionStatus.Planned, plan, platformProperties, new LedgeGrabDiagnostic[0]);
    }

    internal static LedgeGrabDecision Rejected(
        PropertiesParseResult platformProperties,
        IList<LedgeGrabDiagnostic> diagnostics)
    {
        return new(LedgeGrabDecisionStatus.Rejected, null, platformProperties, diagnostics);
    }
}

/// <summary>
/// Selector validation and partitioning. The selector accepts <c>left</c>, <c>right</c> or
/// <c>both</c>, with ASCII case folding for the key and value. A valid selector is rejected when
/// the existing FillableProperties binder gives the platform configuration an effective Fill
/// method. Geometry overrides and anchor overrides are outside this slice; those rows stay
/// unknown to the grab consumer.
/// </summary>
internal static class LedgeGrabConfiguration
{
    private const string Selector = "ledge_grab";
    private const string MethodProperty = "object_method";

    /// <summary>Decides whether to disable, plan or reject the grab for one parsed document.</summary>
    /// <param name="raw">The original rows, used to locate attributable malformed input.</param>
    /// <param name="parsed">The single shared stage-one result.</param>
    internal static LedgeGrabDecision Decide(string?[]? raw, PropertiesParseResult parsed)
    {
        if (parsed == null)
        {
            throw new ArgumentNullException(nameof(parsed));
        }

        List<LedgeGrabDiagnostic> issues = [];
        List<PropertiesEntry> platformEntries = new(parsed.Entries.Count);
        PropertiesEntry? selector = null;
        foreach (PropertiesEntry entry in parsed.Entries)
        {
            if (IsSelectorName(entry.Name))
            {
                selector ??= entry;
            }
            else
            {
                platformEntries.Add(entry);
            }
        }

        bool validSelection = selector != null && IsSupportedValue(selector.Value);
        foreach (PropertiesDiagnostic diagnostic in parsed.Diagnostics)
        {
            if (!ClaimsDiagnostic(diagnostic, validSelection, raw))
            {
                continue;
            }

            switch (diagnostic.Kind)
            {
                case PropertiesDiagnosticKind.EmptyValue:
                    issues.Add(LedgeGrabDiagnostic.EmptySelector(
                        diagnostic.Index,
                        diagnostic.Name!,
                        RawAt(raw, diagnostic.Index)));
                    break;
                case PropertiesDiagnosticKind.DuplicateName:
                    issues.Add(LedgeGrabDiagnostic.DuplicateSelector(
                        diagnostic.Index,
                        diagnostic.Name!,
                        RawAt(raw, diagnostic.Index)));
                    break;
                case PropertiesDiagnosticKind.MissingSeparator:
                    string rawRow = RawAt(raw, diagnostic.Index);
                    issues.Add(LedgeGrabDiagnostic.MalformedGrabRow(
                        diagnostic.Index,
                        FirstToken(rawRow),
                        rawRow));
                    break;
            }
        }

        if (selector != null && !validSelection)
        {
            issues.Add(LedgeGrabDiagnostic.UnsupportedSelector(
                selector.Index,
                selector.Name,
                selector.Value,
                RawAt(raw, selector.Index)));
        }

        // The original parser runs once. Disabled input reuses its result; enabled or rejected
        // input removes only the already-parsed selector entries and keeps every other entry in
        // order, with the same diagnostic objects and original row indexes.
        PropertiesParseResult platformProperties = selector == null
            ? parsed
            : new PropertiesParseResult(platformEntries, parsed.Diagnostics);
        if (issues.Count > 0)
        {
            return LedgeGrabDecision.Rejected(platformProperties, issues);
        }
        if (!validSelection)
        {
            return LedgeGrabDecision.Disabled(platformProperties);
        }
        if (UsesEffectiveFill(platformProperties))
        {
            PropertiesEntry method = EffectiveMethodEntry(platformProperties.Entries);
            issues.Add(LedgeGrabDiagnostic.UnsupportedFillCombination(
                method.Index,
                method.Name,
                method.Value,
                RawAt(raw, method.Index)));
            return LedgeGrabDecision.Rejected(platformProperties, issues);
        }
        return LedgeGrabDecision.Planned(platformProperties, CreateDefaultPlan(selector!.Value));
    }

    /// <summary>Checks a property name against the reserved selector with ASCII-only folding.</summary>
    internal static bool IsSelectorName(string? name) => AsciiEquals(name, Selector);

    /// <summary>
    /// Checks whether this consumer takes ownership of one shared diagnostic. Only diagnostics
    /// caused by the grab selector or by a reserved malformed row next to a valid enabling
    /// selector are claimed. Malformed reserved rows without a valid selector stay with the
    /// original shared report, just like every unrelated diagnostic.
    /// </summary>
    /// <param name="diagnostic">The shared stage-one diagnostic under consideration.</param>
    /// <param name="parsed">The complete already-parsed result; it is inspected, never parsed again.</param>
    /// <param name="raw">The original rows, used only to identify a reserved malformed token.</param>
    internal static bool Claims(
        PropertiesDiagnostic diagnostic,
        PropertiesParseResult parsed,
        string?[]? raw)
    {
        bool validSelection = HasSupportedSelector(parsed.Entries);
        return ClaimsDiagnostic(diagnostic, validSelection, raw);
    }

    private static bool ClaimsDiagnostic(
        PropertiesDiagnostic diagnostic,
        bool validSelection,
        string?[]? raw)
    {
        if (IsSelectorName(diagnostic.Name))
        {
            return diagnostic.Kind == PropertiesDiagnosticKind.EmptyValue
                || diagnostic.Kind == PropertiesDiagnosticKind.DuplicateName;
        }
        if (diagnostic.Kind != PropertiesDiagnosticKind.MissingSeparator || !validSelection)
        {
            return false;
        }
        if (raw == null || diagnostic.Index < 0 || diagnostic.Index >= raw.Length)
        {
            return false;
        }

        string? element = raw[diagnostic.Index];
        return element != null && IsReservedGrabToken(FirstToken(element));
    }

    private static bool HasSupportedSelector(IList<PropertiesEntry> entries)
    {
        foreach (PropertiesEntry entry in entries)
        {
            if (IsSelectorName(entry.Name) && IsSupportedValue(entry.Value))
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Uses the same stage-two binding as the platform modifier, including defaults, accepted
    /// spelling and declared numeric enum values. Binding diagnostics stay with that modifier;
    /// only the effective method is inspected here and no diagnostic is reported by this call.
    /// </summary>
    private static bool UsesEffectiveFill(PropertiesParseResult platformProperties)
    {
        PropertiesBindResult<FillableProperties> binding =
            PropertiesBinder.Bind<FillableProperties>(platformProperties);
        return binding.Value != null
            && binding.Value.Method == FillableProperties.ObjectMethod.Fill;
    }

    /// <summary>
    /// The parsed document already keeps only the surviving declaration, so the effective method
    /// row is the single remaining recognized key regardless of its spelling or numeric form.
    /// </summary>
    private static PropertiesEntry EffectiveMethodEntry(IList<PropertiesEntry> entries)
    {
        foreach (PropertiesEntry entry in entries)
        {
            if (string.Equals(entry.Name, MethodProperty, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }
        throw new InvalidOperationException("An effective Fill method requires a surviving object_method entry.");
    }

    private static bool IsSupportedValue(string? value)
    {
        return AsciiEquals(value, "left")
            || AsciiEquals(value, "right")
            || AsciiEquals(value, "both");
    }

    private static LedgeGrabPlan CreateDefaultPlan(string? value)
    {
        if (AsciiEquals(value, "left"))
        {
            return LedgeGrabPlan.CreateDefaultLeft();
        }
        if (AsciiEquals(value, "right"))
        {
            return LedgeGrabPlan.CreateDefaultRight();
        }
        if (AsciiEquals(value, "both"))
        {
            return LedgeGrabPlan.CreateDefaultBoth();
        }
        throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported ledge-grab selector value.");
    }

    private static string RawAt(string?[]? raw, int index)
    {
        return raw != null && index >= 0 && index < raw.Length ? raw[index] ?? string.Empty : string.Empty;
    }

    private static string FirstToken(string row)
    {
        int start = 0;
        while (start < row.Length && char.IsWhiteSpace(row[start]))
        {
            start++;
        }
        int end = start;
        while (end < row.Length && !char.IsWhiteSpace(row[end]))
        {
            end++;
        }
        return row.Substring(start, end - start);
    }

    private static bool IsReservedGrabToken(string token)
    {
        return AsciiEquals(token, Selector) || AsciiStartsWith(token, Selector + "_");
    }

    private static bool AsciiStartsWith(string value, string prefix)
    {
        if (value.Length < prefix.Length)
        {
            return false;
        }
        for (int i = 0; i < prefix.Length; i++)
        {
            if (LowerAscii(value[i]) != LowerAscii(prefix[i]))
            {
                return false;
            }
        }
        return true;
    }

    private static bool AsciiEquals(string? left, string? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }
        if (left == null || right == null || left.Length != right.Length)
        {
            return false;
        }
        for (int i = 0; i < left.Length; i++)
        {
            if (LowerAscii(left[i]) != LowerAscii(right[i]))
            {
                return false;
            }
        }
        return true;
    }

    private static char LowerAscii(char value)
    {
        return value >= 'A' && value <= 'Z' ? (char)(value + ('a' - 'A')) : value;
    }
}
