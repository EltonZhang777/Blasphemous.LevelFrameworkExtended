#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>Identifies why the ledge-grab consumer rejected or could not install a plan.</summary>
internal enum LedgeGrabDiagnosticKind
{
    /// <summary>A recognized selector supplied no value.</summary>
    EmptySelector,

    /// <summary>The selector was declared more than once, possibly with different casing or values.</summary>
    DuplicateSelector,

    /// <summary>A non-empty selector value is not one of the supported side selections.</summary>
    UnsupportedSelector,

    /// <summary>A row attributable to the grab namespace is missing its equals separator.</summary>
    MalformedGrabRow,

    /// <summary>A valid selector cannot be combined with the platform's effective Fill method.</summary>
    UnsupportedFillCombination,

    /// <summary>Creating, binding or committing the native grab resources failed.</summary>
    InstallFailed,

    /// <summary>Rolling back resources after a failed install also failed.</summary>
    CleanupFailed,
}

/// <summary>The installation phase in which a grab transaction failed.</summary>
internal enum LedgeGrabInstallStage
{
    /// <summary>The side's root resources could not be created.</summary>
    CreateSide,

    /// <summary>The native collider, CliffLede or root-target anchor could not be bound.</summary>
    BindSide,

    /// <summary>The fully bound sides could not be committed.</summary>
    Commit,
}

/// <summary>
/// An error owned by the ledge-grab consumer. Shared stage-one diagnostics are never copied into
/// this type: the consumer reports only its own rejection or resource failure.
/// </summary>
internal sealed class LedgeGrabDiagnostic
{
    private LedgeGrabDiagnostic(
        LedgeGrabDiagnosticKind kind,
        string message,
        int propertyIndex,
        string? key,
        string? rawRow,
        LedgeGrabInstallStage? stage,
        LedgeGrabSide? side,
        Exception? exception)
    {
        Kind = kind;
        Message = message;
        PropertyIndex = propertyIndex;
        Key = key;
        RawRow = rawRow;
        Stage = stage;
        Side = side;
        Exception = exception;
    }

    internal LedgeGrabDiagnosticKind Kind { get; }
    internal string Message { get; }
    internal int PropertyIndex { get; }
    internal string? Key { get; }
    internal string? RawRow { get; }
    internal LedgeGrabInstallStage? Stage { get; }
    internal LedgeGrabSide? Side { get; }
    internal Exception? Exception { get; }
    internal PropertiesDiagnosticSeverity Severity => PropertiesDiagnosticSeverity.Error;

    internal static LedgeGrabDiagnostic EmptySelector(int index, string key, string rawRow)
    {
        return ConfigurationError(
            LedgeGrabDiagnosticKind.EmptySelector,
            index,
            key,
            rawRow,
            $"properties[{index}]: the ledge-grab selector '{key}' has an empty value; expected 'left', 'right' or 'both', so no ledge grab was installed.");
    }

    internal static LedgeGrabDiagnostic DuplicateSelector(int index, string key, string rawRow)
    {
        return ConfigurationError(
            LedgeGrabDiagnosticKind.DuplicateSelector,
            index,
            key,
            rawRow,
            $"properties[{index}]: the ledge-grab selector '{key}' was declared more than once; expected exactly one selector, so no ledge grab was installed.");
    }

    internal static LedgeGrabDiagnostic UnsupportedSelector(int index, string key, string value, string rawRow)
    {
        return ConfigurationError(
            LedgeGrabDiagnosticKind.UnsupportedSelector,
            index,
            key,
            rawRow,
            $"properties[{index}]: the ledge-grab selector '{key}' has unsupported value '{value}'; supported values are 'left', 'right' and 'both', so no ledge grab was installed.");
    }

    internal static LedgeGrabDiagnostic MalformedGrabRow(int index, string token, string rawRow)
    {
        return ConfigurationError(
            LedgeGrabDiagnosticKind.MalformedGrabRow,
            index,
            token,
            rawRow,
            $"properties[{index}]: row '{rawRow}' starts with the ledge-grab key '{token}' but has no '=' separator, so no ledge grab was installed.");
    }

    internal static LedgeGrabDiagnostic UnsupportedFillCombination(
        int index,
        string key,
        string value,
        string rawRow)
    {
        return ConfigurationError(
            LedgeGrabDiagnosticKind.UnsupportedFillCombination,
            index,
            key,
            rawRow,
            $"properties[{index}]: ledge-grab cannot be combined with the effective platform configuration object_method=fill; conflicting Fill configuration '{key} = {value}' was kept, and no ledge grab was installed.");
    }

    internal static LedgeGrabDiagnostic InstallFailure(
        LedgeGrabInstallStage stage,
        LedgeGrabSide? side,
        Exception exception)
    {
        string location = side == null ? "the grab plan" : $"the {side.Value} side";
        return InstallationError(
            LedgeGrabDiagnosticKind.InstallFailed,
            stage,
            side,
            exception,
            $"ledge-grab installation failed during {stage} of {location}: {Describe(exception)}; rolling back grab resources owned by this attempt.");
    }

    internal static LedgeGrabDiagnostic CleanupFailure(LedgeGrabSide side, Exception exception)
    {
        return InstallationError(
            LedgeGrabDiagnosticKind.CleanupFailed,
            null,
            side,
            exception,
            $"Cleanup of ledge-grab side {side} failed: {Describe(exception)}.");
    }

    private static LedgeGrabDiagnostic ConfigurationError(
        LedgeGrabDiagnosticKind kind,
        int index,
        string key,
        string rawRow,
        string message)
    {
        return new(kind, message, index, key, rawRow, null, null, null);
    }

    private static LedgeGrabDiagnostic InstallationError(
        LedgeGrabDiagnosticKind kind,
        LedgeGrabInstallStage? stage,
        LedgeGrabSide? side,
        Exception exception,
        string message)
    {
        return new(kind, message, -1, null, null, stage, side, exception);
    }

    private static string Describe(Exception exception) => $"{exception.GetType().Name}: {exception.Message}";
}
