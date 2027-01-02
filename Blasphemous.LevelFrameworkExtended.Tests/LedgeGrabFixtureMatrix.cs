#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabFixtureTests;

internal enum FixtureCategory
{
    Positive,
    Rejected,
    ExploratoryOnly,
}

internal enum ExpectedDisposition
{
    Disabled,
    Planned,
    Rejected,
    OutOfSupport,
}

internal enum SharedOrigin
{
    DecoratorUnclaimed,
    PlatformBinder,
}

internal sealed class ExpectedVector
{
    public ExpectedVector(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public float X { get; }
    public float Y { get; }
    public float Z { get; }
}

internal sealed class ExpectedSide
{
    public ExpectedSide(
        LedgeGrabSide side,
        float sizeX,
        float sizeY,
        float offsetX,
        float offsetY,
        float anchorX,
        float anchorY)
    {
        Side = side;
        SizeX = sizeX;
        SizeY = sizeY;
        OffsetX = offsetX;
        OffsetY = offsetY;
        AnchorX = anchorX;
        AnchorY = anchorY;
    }

    public LedgeGrabSide Side { get; }
    public float SizeX { get; }
    public float SizeY { get; }
    public float OffsetX { get; }
    public float OffsetY { get; }
    public float AnchorX { get; }
    public float AnchorY { get; }
}

internal sealed class ExpectedGrabDiagnostic
{
    public ExpectedGrabDiagnostic(
        LedgeGrabDiagnosticKind kind,
        int propertyIndex,
        string key,
        string rawRow,
        string messageFragment)
    {
        Kind = kind;
        PropertyIndex = propertyIndex;
        Key = key;
        RawRow = rawRow;
        MessageFragment = messageFragment;
    }

    public LedgeGrabDiagnosticKind Kind { get; }
    public int PropertyIndex { get; }
    public string Key { get; }
    public string RawRow { get; }
    public string MessageFragment { get; }
}

internal sealed class ExpectedSharedDiagnostic
{
    public ExpectedSharedDiagnostic(
        PropertiesDiagnosticKind kind,
        int index,
        PropertiesDiagnosticSeverity severity,
        string? name,
        string message,
        SharedOrigin origin)
    {
        Kind = kind;
        Index = index;
        Severity = severity;
        Name = name;
        Message = message;
        Origin = origin;
    }

    public PropertiesDiagnosticKind Kind { get; }
    public int Index { get; }
    public PropertiesDiagnosticSeverity Severity { get; }
    public string? Name { get; }
    public string Message { get; }
    public SharedOrigin Origin { get; }
}

internal sealed class ExpectedBinding
{
    public ExpectedBinding(
        FillableProperties.ObjectMethod method = FillableProperties.ObjectMethod.Single,
        FillableProperties.BoundaryType xBoundary = FillableProperties.BoundaryType.None,
        FillableProperties.BoundaryType yBoundary = FillableProperties.BoundaryType.None,
        FillableProperties.XAdjustDirection xAdjust = FillableProperties.XAdjustDirection.Left,
        FillableProperties.YAdjustDirection yAdjust = FillableProperties.YAdjustDirection.Top,
        float? top = null,
        float? bottom = null,
        float? left = null,
        float? right = null)
    {
        Method = method;
        XBoundary = xBoundary;
        YBoundary = yBoundary;
        XAdjust = xAdjust;
        YAdjust = yAdjust;
        Top = top;
        Bottom = bottom;
        Left = left;
        Right = right;
    }

    public FillableProperties.ObjectMethod Method { get; }
    public FillableProperties.BoundaryType XBoundary { get; }
    public FillableProperties.BoundaryType YBoundary { get; }
    public FillableProperties.XAdjustDirection XAdjust { get; }
    public FillableProperties.YAdjustDirection YAdjust { get; }
    public float? Top { get; }
    public float? Bottom { get; }
    public float? Left { get; }
    public float? Right { get; }
}

internal sealed class ExpectedObject
{
    public ExpectedObject(
        string typeId,
        string id,
        string[]? properties,
        ExpectedDisposition disposition,
        ExpectedSide[]? sides,
        string[]? platformProperties,
        ExpectedGrabDiagnostic[]? diagnostics,
        ExpectedSharedDiagnostic[]? sharedDiagnostics,
        ExpectedBinding? binding,
        ExpectedVector? rotation = null,
        ExpectedVector? scale = null)
    {
        TypeId = typeId;
        Id = id;
        Properties = properties;
        Disposition = disposition;
        Sides = sides ?? [];
        PlatformProperties = platformProperties ?? [];
        Diagnostics = diagnostics ?? [];
        SharedDiagnostics = sharedDiagnostics ?? [];
        Binding = binding;
        Rotation = rotation;
        Scale = scale;
    }

    public string TypeId { get; }
    public string Id { get; }
    public string[]? Properties { get; }
    public ExpectedDisposition Disposition { get; }
    public ExpectedSide[] Sides { get; }
    public string[] PlatformProperties { get; }
    public ExpectedGrabDiagnostic[] Diagnostics { get; }
    public ExpectedSharedDiagnostic[] SharedDiagnostics { get; }
    public ExpectedBinding? Binding { get; }
    public ExpectedVector? Rotation { get; }
    public ExpectedVector? Scale { get; }
}

internal sealed class FixtureExpectation
{
    public FixtureExpectation(FixtureCategory category, params ExpectedObject[] objects)
    {
        Category = category;
        Objects = objects;
    }

    public FixtureCategory Category { get; }
    public ExpectedObject[] Objects { get; }
}

/// <summary>
/// The single readable expectation table for the checked-in LevelEdit fixtures. Raw rows below are
/// expected fixture inputs, not substitutes for them: tests read the real JSON files, compare the
/// actual arrays with these rows, then give the values read from disk to production code. Geometry
/// outcomes are offline configuration expectations only, never gameplay observations.
/// </summary>
internal static class LedgeGrabFixtureMatrix
{
    public static readonly IReadOnlyDictionary<string, FixtureExpectation> Fixtures =
        new Dictionary<string, FixtureExpectation>(StringComparer.Ordinal)
        {
            ["positive-unconfigured-control"] = Positive(
                Allowlisted(ExpectedDisposition.Disabled,
                    "platform-solid-brotherhood-1", "lg-unconfigured-control",
                    ["x_boundary = outer"],
                    platformProperties: ["x_boundary = outer"],
                    binding: new ExpectedBinding(xBoundary: FillableProperties.BoundaryType.Outer))),

            ["positive-out-of-support"] = Positive(
                new ExpectedObject(
                    "platform-droppable-peaks", "lg-out-of-support", null,
                    ExpectedDisposition.OutOfSupport, null, null, null, null, null)),

            ["positive-left-right-both-defaults"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-default-left",
                    ["ledge_grab = left"],
                    sides: [Left(1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f)]),
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-default-right",
                    ["ledge_grab = right"],
                    sides: [Right(1f, 1f, 0f, -0.5f, -0.15625f, -2.09375f)]),
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-default-both",
                    ["ledge_grab = both"],
                    sides:
                    [
                        Left(1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f),
                        Right(1f, 1f, 0f, -0.5f, -0.15625f, -2.09375f),
                    ])),

            ["positive-swapped-sides"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-droppable-brotherhood", "lg-swapped-right-wide",
                    [
                        "ledge_grab = right",
                        "ledge_grab_right_size_x = 4",
                        "ledge_grab_right_size_y = 2",
                        "ledge_grab_right_offset_x = -0.5",
                        "ledge_grab_right_offset_y = -1",
                        "ledge_grab_right_anchor_x = -3.5",
                    ],
                    sides: [Right(4f, 2f, -0.5f, -1f, -3.5f, -4.1875f)]),
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-droppable-brotherhood", "lg-swapped-left-tall",
                    [
                        "ledge_grab = left",
                        "ledge_grab_left_size_x = 2",
                        "ledge_grab_left_size_y = 4",
                        "ledge_grab_left_offset_x = 0.5",
                        "ledge_grab_left_offset_y = -2",
                    ],
                    sides: [Left(2f, 4f, 0.5f, -2f, 0.8125f, -8.375f)])),

            ["positive-per-side-mixed-anchors"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-per-side-mixed-anchors",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_size_x = 2",
                        "ledge_grab_left_offset_x = -0.25",
                        "ledge_grab_left_anchor_y = -1",
                        "ledge_grab_right_size_y = 1.2",
                        "ledge_grab_right_offset_y = -0.6",
                        "ledge_grab_right_anchor_x = -3.25",
                    ],
                    sides:
                    [
                        Left(2f, 1f, -0.25f, -0.5f, 0.0625f, -1f),
                        Right(1f, 1.2f, 0f, -0.6f, -3.25f, -2.5125f),
                    ])),

            ["positive-anchor-x-only"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-anchor-x-only",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_anchor_x = 1.375",
                        "ledge_grab_right_anchor_x = -1.625",
                    ],
                    sides:
                    [
                        Left(1f, 1f, 0f, -0.5f, 1.375f, -2.09375f),
                        Right(1f, 1f, 0f, -0.5f, -1.625f, -2.09375f),
                    ])),

            ["positive-anchor-y-only"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-anchor-y-only",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_size_x = 1.5",
                        "ledge_grab_left_offset_x = 0.125",
                        "ledge_grab_left_anchor_y = -1.25",
                        "ledge_grab_right_size_x = 2",
                        "ledge_grab_right_offset_x = -0.3125",
                        "ledge_grab_right_anchor_y = -2.25",
                    ],
                    sides:
                    [
                        Left(1.5f, 1f, 0.125f, -0.5f, 0.359375f, -1.25f),
                        Right(2f, 1f, -0.3125f, -0.5f, -0.625f, -2.25f),
                    ])),

            ["positive-explicit-anchors"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-both-anchors-explicit",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_size_x = 3",
                        "ledge_grab_left_size_y = 2",
                        "ledge_grab_left_offset_x = 0.25",
                        "ledge_grab_left_offset_y = -1",
                        "ledge_grab_left_anchor_x = 3.0625",
                        "ledge_grab_left_anchor_y = -1",
                        "ledge_grab_right_size_x = 2",
                        "ledge_grab_right_size_y = 3",
                        "ledge_grab_right_offset_x = -0.5",
                        "ledge_grab_right_offset_y = -1.25",
                        "ledge_grab_right_anchor_x = -3.25",
                        "ledge_grab_right_anchor_y = -2",
                    ],
                    sides:
                    [
                        Left(3f, 2f, 0.25f, -1f, 3.0625f, -1f),
                        Right(2f, 3f, -0.5f, -1.25f, -3.25f, -2f),
                    ])),

            ["positive-size-only"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-size-only",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_size_x = 1.5",
                        "ledge_grab_left_size_y = 1.125",
                        "ledge_grab_right_size_x = 1.125",
                        "ledge_grab_right_size_y = 1.25",
                    ],
                    sides:
                    [
                        Left(1.5f, 1.125f, 0f, -0.5f, 0.234375f, -2.29296875f),
                        Right(1.125f, 1.25f, 0f, -0.5f, -0.17578125f, -2.4921875f),
                    ])),

            ["positive-offset-only"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-offset-only",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_offset_x = -0.09375",
                        "ledge_grab_left_offset_y = -0.25",
                        "ledge_grab_right_offset_x = 0.09375",
                        "ledge_grab_right_offset_y = -0.375",
                    ],
                    sides:
                    [
                        Left(1f, 1f, -0.09375f, -0.25f, 0.0625f, -1.84375f),
                        Right(1f, 1f, 0.09375f, -0.375f, -0.0625f, -1.96875f),
                    ])),

            ["positive-combined-geometry"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-combined-geometry",
                    [
                        "ledge_grab = both",
                        "ledge_grab_left_size_x = 1.5",
                        "ledge_grab_left_size_y = 1.25",
                        "ledge_grab_left_offset_x = 0.125",
                        "ledge_grab_left_offset_y = -0.375",
                        "ledge_grab_right_size_x = 1.25",
                        "ledge_grab_right_size_y = 1.125",
                        "ledge_grab_right_offset_x = -0.125",
                        "ledge_grab_right_offset_y = -0.4375",
                    ],
                    sides:
                    [
                        Left(1.5f, 1.25f, 0.125f, -0.375f, 0.359375f, -2.3671875f),
                        Right(1.25f, 1.125f, -0.125f, -0.4375f, -0.3203125f, -2.23046875f),
                    ])),

            ["positive-unrelated-malformed-row"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-unrelated-malformed-row",
                    ["ledge_grab = left", "unrelated malformed row"],
                    sides: [Left(1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f)],
                    shared:
                    [
                        Shared(
                            PropertiesDiagnosticKind.MissingSeparator, 1,
                            PropertiesDiagnosticSeverity.Error, null,
                            "properties[1]: element 'unrelated malformed row' has no '=' separator",
                            SharedOrigin.DecoratorUnclaimed),
                    ])),

            ["positive-unknown-key-warning"] = Positive(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-unknown-key-warning",
                    ["ledge_grab = left", "ledge_grab_typo = 2"],
                    sides: [Left(1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f)],
                    platformProperties: ["ledge_grab_typo = 2"],
                    shared:
                    [
                        Shared(
                            PropertiesDiagnosticKind.UnknownKey, 1,
                            PropertiesDiagnosticSeverity.Warning, "ledge_grab_typo",
                            "Unknown property 'ledge_grab_typo'; it was ignored.",
                            SharedOrigin.PlatformBinder),
                    ])),

            ["reject-empty-values"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-empty-selector",
                    ["ledge_grab ="],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.EmptySelector,
                            0, "ledge_grab", "ledge_grab =",
                            "the ledge-grab selector 'ledge_grab' has an empty value"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-empty-size",
                    ["ledge_grab = left", "ledge_grab_left_size_x ="],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.EmptyGeometryValue,
                            1, "ledge_grab_left_size_x", "ledge_grab_left_size_x =",
                            "the ledge-grab geometry key 'ledge_grab_left_size_x' has an empty value"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-empty-anchor",
                    ["ledge_grab = both", "ledge_grab_right_anchor_y ="],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.EmptyAnchorValue,
                            1, "ledge_grab_right_anchor_y", "ledge_grab_right_anchor_y =",
                            "the ledge-grab anchor key 'ledge_grab_right_anchor_y' has an empty value"),
                    ])),

            ["reject-malformed-numbers"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-number-text",
                    ["ledge_grab = left", "ledge_grab_left_size_x = not-a-number"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.InvalidGeometryValue,
                            1, "ledge_grab_left_size_x",
                            "ledge_grab_left_size_x = not-a-number",
                            "has invalid value 'not-a-number'; it must be a finite number greater than zero"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-number-zero-size",
                    ["ledge_grab = right", "ledge_grab_right_size_y = 0"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.InvalidGeometryValue,
                            1, "ledge_grab_right_size_y", "ledge_grab_right_size_y = 0",
                            "has invalid value '0'; it must be a finite number greater than zero"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-number-offset-nan",
                    ["ledge_grab = left", "ledge_grab_left_offset_y = NaN"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.InvalidGeometryValue,
                            1, "ledge_grab_left_offset_y", "ledge_grab_left_offset_y = NaN",
                            "has invalid value 'NaN'; it must be a finite number"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-number-anchor-infinity",
                    ["ledge_grab = right", "ledge_grab_right_anchor_x = Infinity"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.InvalidAnchorValue,
                            1, "ledge_grab_right_anchor_x", "ledge_grab_right_anchor_x = Infinity",
                            "has invalid value 'Infinity'; it must be a finite number"),
                    ])),

            ["reject-invalid-enums"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-enum-off",
                    ["ledge_grab = off"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.UnsupportedSelector,
                            0, "ledge_grab", "ledge_grab = off",
                            "unsupported value 'off'; supported values are 'left', 'right' and 'both'"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-enum-none",
                    ["ledge_grab = none"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.UnsupportedSelector,
                            0, "ledge_grab", "ledge_grab = none",
                            "unsupported value 'none'; supported values are 'left', 'right' and 'both'"),
                    ])),

            ["reject-duplicate-keys"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-duplicate-selector",
                    ["ledge_grab = left", "ledge_grab = right"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.DuplicateSelector,
                            1, "ledge_grab", "ledge_grab = right",
                            "selector 'ledge_grab' was declared more than once"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-duplicate-geometry",
                    [
                        "ledge_grab = left",
                        "ledge_grab_left_size_x = 2",
                        "ledge_grab_left_size_x = 3",
                    ],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.DuplicateGeometryKey,
                            2, "ledge_grab_left_size_x", "ledge_grab_left_size_x = 3",
                            "geometry key 'ledge_grab_left_size_x' was declared more than once"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-duplicate-anchor-case",
                    [
                        "ledge_grab = right",
                        "ledge_grab_right_anchor_y = -2",
                        "LEDGE_GRAB_RIGHT_ANCHOR_Y = -3",
                    ],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.DuplicateAnchorKey,
                            2, "LEDGE_GRAB_RIGHT_ANCHOR_Y", "LEDGE_GRAB_RIGHT_ANCHOR_Y = -3",
                            "anchor key 'LEDGE_GRAB_RIGHT_ANCHOR_Y' was declared more than once"),
                    ])),

            ["reject-reserved-missing-separator"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-reserved-geometry-missing-equals",
                    ["ledge_grab = left", "ledge_grab_left_size_x 2"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.MalformedGrabRow,
                            1, "ledge_grab_left_size_x", "ledge_grab_left_size_x 2",
                            "row 'ledge_grab_left_size_x 2' starts with the ledge-grab key 'ledge_grab_left_size_x' but has no '=' separator"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-reserved-anchor-missing-equals",
                    ["ledge_grab = right", "ledge_grab_right_anchor_x -2"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.MalformedGrabRow,
                            1, "ledge_grab_right_anchor_x", "ledge_grab_right_anchor_x -2",
                            "row 'ledge_grab_right_anchor_x -2' starts with the ledge-grab key 'ledge_grab_right_anchor_x' but has no '=' separator"),
                    ])),

            ["reject-tuning-unselected-side"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-tuning-other-side-both-kinds",
                    [
                        "ledge_grab = right",
                        "ledge_grab_left_size_x = 2",
                        "ledge_grab_left_anchor_y = 4",
                    ],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.GeometryForUnselectedSide,
                            1, "ledge_grab_left_size_x", "ledge_grab_left_size_x = 2",
                            "geometry key 'ledge_grab_left_size_x' targets a side that the selector does not enable"),
                        Grab(LedgeGrabDiagnosticKind.AnchorForUnselectedSide,
                            2, "ledge_grab_left_anchor_y", "ledge_grab_left_anchor_y = 4",
                            "anchor key 'ledge_grab_left_anchor_y' targets a side that the selector does not enable"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-tuning-other-side-offset",
                    ["ledge_grab = left", "ledge_grab_right_offset_y = 1.5"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.GeometryForUnselectedSide,
                            1, "ledge_grab_right_offset_y", "ledge_grab_right_offset_y = 1.5",
                            "geometry key 'ledge_grab_right_offset_y' targets a side that the selector does not enable"),
                    ])),

            ["reject-tuning-without-selector"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-geometry-without-selector",
                    ["ledge_grab_left_size_x = 2", "object_method = single"],
                    platformProperties: ["object_method = single"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.GeometryWithoutSelector,
                            0, "ledge_grab_left_size_x", "ledge_grab_left_size_x = 2",
                            "geometry key 'ledge_grab_left_size_x' was supplied without a 'ledge_grab' selector"),
                    ]),
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-santos", "lg-anchor-without-selector",
                    [
                        "object_method = single",
                        "ledge_grab_right_anchor_x = -1.5",
                        "x_boundary = outer",
                    ],
                    platformProperties: ["object_method = single", "x_boundary = outer"],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.AnchorWithoutSelector,
                            1, "ledge_grab_right_anchor_x", "ledge_grab_right_anchor_x = -1.5",
                            "anchor key 'ledge_grab_right_anchor_x' was supplied without a 'ledge_grab' selector"),
                    ],
                    binding: new ExpectedBinding(xBoundary: FillableProperties.BoundaryType.Outer))),

            ["reject-grab-with-fill"] = Rejected(
                Allowlisted(ExpectedDisposition.Rejected,
                    "platform-solid-brotherhood-1", "lg-grab-with-fill",
                    [
                        "ledge_grab = both",
                        "object_method = fill",
                        "x_boundary = inner",
                        "x_adjust = left",
                        "left = -63",
                        "right = -57",
                    ],
                    platformProperties:
                    [
                        "object_method = fill",
                        "x_boundary = inner",
                        "x_adjust = left",
                        "left = -63",
                        "right = -57",
                    ],
                    diagnostics:
                    [
                        Grab(LedgeGrabDiagnosticKind.UnsupportedFillCombination,
                            1, "object_method", "object_method = fill",
                            "object_method=fill; conflicting Fill configuration 'object_method = fill' was kept"),
                    ],
                    binding: new ExpectedBinding(
                        method: FillableProperties.ObjectMethod.Fill,
                        xBoundary: FillableProperties.BoundaryType.Inner,
                        xAdjust: FillableProperties.XAdjustDirection.Left,
                        left: -63f,
                        right: -57f))),

            ["exploratory-transformed-platforms"] = Exploratory(
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-moveable-duskMountains", "lg-exploratory-moving",
                    ["ledge_grab = both"],
                    sides:
                    [
                        Left(1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f),
                        Right(1f, 1f, 0f, -0.5f, -0.15625f, -2.09375f),
                    ]),
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-brotherhood-1", "lg-exploratory-rotated",
                    ["ledge_grab = right"],
                    sides: [Right(1f, 1f, 0f, -0.5f, -0.15625f, -2.09375f)],
                    rotation: new ExpectedVector(0f, 0f, 15f)),
                Allowlisted(ExpectedDisposition.Planned,
                    "platform-solid-santos", "lg-exploratory-nonuniform-scale",
                    ["ledge_grab = both"],
                    sides:
                    [
                        Left(1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f),
                        Right(1f, 1f, 0f, -0.5f, -0.15625f, -2.09375f),
                    ],
                    scale: new ExpectedVector(2f, 1f, 1f))),
        };

    private static FixtureExpectation Positive(params ExpectedObject[] objects) =>
        new(FixtureCategory.Positive, objects);

    private static FixtureExpectation Rejected(params ExpectedObject[] objects) =>
        new(FixtureCategory.Rejected, objects);

    private static FixtureExpectation Exploratory(params ExpectedObject[] objects) =>
        new(FixtureCategory.ExploratoryOnly, objects);

    private static ExpectedObject Allowlisted(
        ExpectedDisposition disposition,
        string typeId,
        string id,
        string[] properties,
        ExpectedSide[]? sides = null,
        string[]? platformProperties = null,
        ExpectedGrabDiagnostic[]? diagnostics = null,
        ExpectedSharedDiagnostic[]? shared = null,
        ExpectedBinding? binding = null,
        ExpectedVector? rotation = null,
        ExpectedVector? scale = null) =>
        new(
            typeId, id, properties, disposition, sides, platformProperties, diagnostics, shared,
            binding ?? new ExpectedBinding(), rotation, scale);

    private static ExpectedSide Left(
        float sizeX, float sizeY, float offsetX, float offsetY, float anchorX, float anchorY) =>
        new(LedgeGrabSide.Left, sizeX, sizeY, offsetX, offsetY, anchorX, anchorY);

    private static ExpectedSide Right(
        float sizeX, float sizeY, float offsetX, float offsetY, float anchorX, float anchorY) =>
        new(LedgeGrabSide.Right, sizeX, sizeY, offsetX, offsetY, anchorX, anchorY);

    private static ExpectedGrabDiagnostic Grab(
        LedgeGrabDiagnosticKind kind,
        int propertyIndex,
        string key,
        string rawRow,
        string messageFragment) =>
        new(kind, propertyIndex, key, rawRow, messageFragment);

    private static ExpectedSharedDiagnostic Shared(
        PropertiesDiagnosticKind kind,
        int index,
        PropertiesDiagnosticSeverity severity,
        string? name,
        string message,
        SharedOrigin origin) =>
        new(kind, index, severity, name, message, origin);
}
