#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;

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
/// <c>both</c>, with ASCII case folding for the key and value. Recognized per-side geometry and
/// explicit-anchor rows are parsed here and partitioned away from the original platform binder.
/// A valid selector, with or without overrides, is rejected when the existing FillableProperties
/// binder gives the remaining platform configuration an effective Fill method.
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

        PropertiesEntry? selector = null;
        foreach (PropertiesEntry entry in parsed.Entries)
        {
            if (IsSelectorName(entry.Name))
            {
                selector ??= entry;
                break;
            }
        }

        List<LedgeGrabDiagnostic> issues = [];
        List<PropertiesEntry> platformEntries = new(parsed.Entries.Count);
        List<SideEntry> sideEntries = [];
        foreach (PropertiesEntry entry in parsed.Entries)
        {
            if (IsSelectorName(entry.Name))
            {
                continue;
            }
            if (TryParseSideKey(entry.Name, out LedgeGrabSide side, out SideComponent component))
            {
                sideEntries.Add(new SideEntry(entry, side, component));
            }
            else
            {
                platformEntries.Add(entry);
            }
        }

        bool validSelection = selector != null && IsSupportedValue(selector.Value);
        foreach (PropertiesDiagnostic diagnostic in parsed.Diagnostics)
        {
            if (TryParseSideKey(diagnostic.Name, out _, out SideComponent diagnosticComponent))
            {
                bool isAnchor = IsAnchorComponent(diagnosticComponent);
                switch (diagnostic.Kind)
                {
                    case PropertiesDiagnosticKind.EmptyValue:
                        issues.Add(isAnchor
                            ? LedgeGrabDiagnostic.EmptyAnchorValue(
                                diagnostic.Index,
                                diagnostic.Name!,
                                RawAt(raw, diagnostic.Index))
                            : LedgeGrabDiagnostic.EmptyGeometryValue(
                                diagnostic.Index,
                                diagnostic.Name!,
                                RawAt(raw, diagnostic.Index)));
                        break;
                    case PropertiesDiagnosticKind.DuplicateName:
                        issues.Add(isAnchor
                            ? LedgeGrabDiagnostic.DuplicateAnchorKey(
                                diagnostic.Index,
                                diagnostic.Name!,
                                RawAt(raw, diagnostic.Index))
                            : LedgeGrabDiagnostic.DuplicateGeometryKey(
                                diagnostic.Index,
                                diagnostic.Name!,
                                RawAt(raw, diagnostic.Index)));
                        break;
                }
                continue;
            }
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

        SideGeometry left = new();
        SideGeometry right = new();
        if (validSelection)
        {
            foreach (SideEntry sideEntry in sideEntries)
            {
                PropertiesEntry entry = sideEntry.Entry;
                if (!IsSideSelected(selector!.Value, sideEntry.Side))
                {
                    issues.Add(UnselectedSideIssue(sideEntry, raw));
                    continue;
                }
                bool isAnchor = IsAnchorComponent(sideEntry.Component);
                bool isSize = IsSizeComponent(sideEntry.Component);
                if (!TryParseFiniteValue(entry.Value, out float value) || (!isAnchor && isSize && value <= 0f))
                {
                    issues.Add(isAnchor
                        ? LedgeGrabDiagnostic.InvalidAnchorValue(
                            entry.Index,
                            entry.Name,
                            entry.Value,
                            RawAt(raw, entry.Index))
                        : LedgeGrabDiagnostic.InvalidGeometryValue(
                            entry.Index,
                            entry.Name,
                            entry.Value,
                            isSize ? "a finite number greater than zero" : "a finite number",
                            RawAt(raw, entry.Index)));
                    continue;
                }
                (sideEntry.Side == LedgeGrabSide.Left ? left : right)
                    .Set(sideEntry.Component, value, entry);
            }
        }
        else
        {
            // A parsed non-empty selector that fails validation remains in selector, so its
            // recognized tuning rows belong to an unselected side. An empty selector was already
            // skipped by the shared parser, leaving selector null; tuning rows are then reported
            // as having no selector. Either way every recognized row is a fatal capability error.
            foreach (SideEntry sideEntry in sideEntries)
            {
                issues.Add(selector != null
                    ? UnselectedSideIssue(sideEntry, raw)
                    : MissingSelectorIssue(sideEntry, raw));
            }
        }

        // The original parser runs once. Input without selector or recognized side entries
        // reuses its result; otherwise only those entries are removed and every other entry keeps
        // its order, value, original row index and diagnostic objects.
        PropertiesParseResult platformProperties = selector == null && sideEntries.Count == 0
            ? parsed
            : new PropertiesParseResult(platformEntries, parsed.Diagnostics);
        LedgeGrabPlan? plan = null;
        if (validSelection && issues.Count == 0)
        {
            plan = CreatePlan(raw, selector!.Value, left, right, issues);
        }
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
        if (plan == null)
        {
            throw new InvalidOperationException("A valid selection without issues must produce a ledge-grab plan.");
        }
        return LedgeGrabDecision.Planned(platformProperties, plan);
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
        if (TryParseSideKey(diagnostic.Name, out _, out _))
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

    private static LedgeGrabPlan? CreatePlan(
        string?[]? raw,
        string? value,
        SideGeometry left,
        SideGeometry right,
        List<LedgeGrabDiagnostic> issues)
    {
        bool selectLeft = AsciiEquals(value, "left") || AsciiEquals(value, "both");
        bool selectRight = AsciiEquals(value, "right") || AsciiEquals(value, "both");
        if (!selectLeft && !selectRight)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Unsupported ledge-grab selector value.");
        }

        List<LedgeGrabSidePlan> sides = new(2);
        bool anchorsRepresentable = true;
        if (selectLeft)
        {
            if (TryCreateSidePlan(raw, LedgeGrabSide.Left, left, issues, out LedgeGrabSidePlan? leftPlan))
            {
                sides.Add(leftPlan!);
            }
            else
            {
                anchorsRepresentable = false;
            }
        }
        if (selectRight)
        {
            if (TryCreateSidePlan(raw, LedgeGrabSide.Right, right, issues, out LedgeGrabSidePlan? rightPlan))
            {
                sides.Add(rightPlan!);
            }
            else
            {
                anchorsRepresentable = false;
            }
        }
        return anchorsRepresentable ? LedgeGrabPlan.Create(sides) : null;
    }

    private static bool TryCreateSidePlan(
        string?[]? raw,
        LedgeGrabSide side,
        SideGeometry geometry,
        List<LedgeGrabDiagnostic> issues,
        out LedgeGrabSidePlan? plan)
    {
        if (LedgeGrabSidePlan.TryCreate(
            side,
            geometry.SizeX,
            geometry.SizeY,
            geometry.OffsetX,
            geometry.OffsetY,
            geometry.AnchorX,
            geometry.AnchorY,
            out plan,
            out bool anchorXOutOfRange,
            out bool anchorYOutOfRange))
        {
            return true;
        }

        if (anchorXOutOfRange)
        {
            AddDerivedAnchorIssue(raw, side, "x", geometry.SizeXSource ?? geometry.OffsetXSource, issues);
        }
        if (anchorYOutOfRange)
        {
            AddDerivedAnchorIssue(raw, side, "y", geometry.SizeYSource ?? geometry.OffsetYSource, issues);
        }
        return false;
    }

    private static void AddDerivedAnchorIssue(
        string?[]? raw,
        LedgeGrabSide side,
        string axis,
        PropertiesEntry? source,
        List<LedgeGrabDiagnostic> issues)
    {
        if (source == null)
        {
            throw new InvalidOperationException("A derived default anchor cannot be outside the finite float range.");
        }
        issues.Add(LedgeGrabDiagnostic.DerivedAnchorOutOfRange(
            source.Index,
            source.Name,
            RawAt(raw, source.Index),
            side,
            axis));
    }

    private static bool IsSideSelected(string? selection, LedgeGrabSide side)
    {
        return AsciiEquals(selection, "both")
            || (side == LedgeGrabSide.Left && AsciiEquals(selection, "left"))
            || (side == LedgeGrabSide.Right && AsciiEquals(selection, "right"));
    }

    private static bool TryParseSideKey(
        string? name,
        out LedgeGrabSide side,
        out SideComponent component)
    {
        side = LedgeGrabSide.Left;
        component = SideComponent.SizeX;
        if (name == null)
        {
            return false;
        }

        string suffix;
        if (AsciiStartsWith(name, "ledge_grab_left_"))
        {
            side = LedgeGrabSide.Left;
            suffix = name.Substring("ledge_grab_left_".Length);
        }
        else if (AsciiStartsWith(name, "ledge_grab_right_"))
        {
            side = LedgeGrabSide.Right;
            suffix = name.Substring("ledge_grab_right_".Length);
        }
        else
        {
            return false;
        }

        if (AsciiEquals(suffix, "size_x"))
        {
            component = SideComponent.SizeX;
            return true;
        }
        if (AsciiEquals(suffix, "size_y"))
        {
            component = SideComponent.SizeY;
            return true;
        }
        if (AsciiEquals(suffix, "offset_x"))
        {
            component = SideComponent.OffsetX;
            return true;
        }
        if (AsciiEquals(suffix, "offset_y"))
        {
            component = SideComponent.OffsetY;
            return true;
        }
        if (AsciiEquals(suffix, "anchor_x"))
        {
            component = SideComponent.AnchorX;
            return true;
        }
        if (AsciiEquals(suffix, "anchor_y"))
        {
            component = SideComponent.AnchorY;
            return true;
        }
        return false;
    }

    private static bool TryParseFiniteValue(string? value, out float result)
    {
        if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
        {
            return false;
        }
        return !float.IsNaN(result) && !float.IsInfinity(result);
    }

    private static bool IsSizeComponent(SideComponent component)
    {
        return component == SideComponent.SizeX || component == SideComponent.SizeY;
    }

    private static bool IsAnchorComponent(SideComponent component)
    {
        return component == SideComponent.AnchorX || component == SideComponent.AnchorY;
    }

    private static LedgeGrabDiagnostic UnselectedSideIssue(SideEntry sideEntry, string?[]? raw)
    {
        PropertiesEntry entry = sideEntry.Entry;
        string rawRow = RawAt(raw, entry.Index);
        return IsAnchorComponent(sideEntry.Component)
            ? LedgeGrabDiagnostic.AnchorForUnselectedSide(entry.Index, entry.Name, rawRow)
            : LedgeGrabDiagnostic.GeometryForUnselectedSide(entry.Index, entry.Name, rawRow);
    }

    private static LedgeGrabDiagnostic MissingSelectorIssue(SideEntry sideEntry, string?[]? raw)
    {
        PropertiesEntry entry = sideEntry.Entry;
        string rawRow = RawAt(raw, entry.Index);
        return IsAnchorComponent(sideEntry.Component)
            ? LedgeGrabDiagnostic.AnchorWithoutSelector(entry.Index, entry.Name, rawRow)
            : LedgeGrabDiagnostic.GeometryWithoutSelector(entry.Index, entry.Name, rawRow);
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

    private enum SideComponent
    {
        SizeX,
        SizeY,
        OffsetX,
        OffsetY,
        AnchorX,
        AnchorY,
    }

    private sealed class SideEntry
    {
        internal SideEntry(PropertiesEntry entry, LedgeGrabSide side, SideComponent component)
        {
            Entry = entry;
            Side = side;
            Component = component;
        }

        internal PropertiesEntry Entry { get; }
        internal LedgeGrabSide Side { get; }
        internal SideComponent Component { get; }
    }

    private sealed class SideGeometry
    {
        internal float? SizeX { get; private set; }
        internal float? SizeY { get; private set; }
        internal float? OffsetX { get; private set; }
        internal float? OffsetY { get; private set; }
        internal float? AnchorX { get; private set; }
        internal float? AnchorY { get; private set; }
        internal PropertiesEntry? SizeXSource { get; private set; }
        internal PropertiesEntry? SizeYSource { get; private set; }
        internal PropertiesEntry? OffsetXSource { get; private set; }
        internal PropertiesEntry? OffsetYSource { get; private set; }

        internal void Set(SideComponent component, float value, PropertiesEntry source)
        {
            switch (component)
            {
                case SideComponent.SizeX:
                    SizeX = value;
                    SizeXSource = source;
                    break;
                case SideComponent.SizeY:
                    SizeY = value;
                    SizeYSource = source;
                    break;
                case SideComponent.OffsetX:
                    OffsetX = value;
                    OffsetXSource = source;
                    break;
                case SideComponent.OffsetY:
                    OffsetY = value;
                    OffsetYSource = source;
                    break;
                case SideComponent.AnchorX:
                    AnchorX = value;
                    break;
                case SideComponent.AnchorY:
                    AnchorY = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(component),
                        component,
                        "Unsupported ledge-grab side component.");
            }
        }
    }
}
