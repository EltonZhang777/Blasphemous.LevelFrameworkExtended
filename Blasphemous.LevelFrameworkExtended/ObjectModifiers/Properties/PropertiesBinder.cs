#nullable enable
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;

/// <summary>
/// Binds parsed scalar key/value pairs onto a type that declares its keys through
/// <see cref="JsonPropertyAttribute"/>.
/// </summary>
/// <remarks>
/// <para>
/// This is the single stage-two binder described by ADR 0004. Stage one
/// (<see cref="PropertiesParser"/>) only splits text and knows nothing about types; this stage
/// takes those pairs and produces a typed instance. The set of known names is derived by
/// reflecting <see cref="JsonPropertyAttribute"/> on <c>T</c>, so no schema is maintained by hand
/// and the two cannot drift apart.
/// </para>
/// <para>
/// The schema is read from public instance properties only, which is what the property types this
/// contract serves declare. A <see cref="JsonPropertyAttribute"/> placed on a field or on a
/// non-public property is therefore not part of the schema and its value is reported as unknown
/// rather than bound.
/// </para>
/// <para>
/// Binding never throws. A name that <c>T</c> does not declare is reported at
/// <see cref="PropertiesDiagnosticSeverity.Warning"/> and ignored. A value that cannot be
/// converted - an unknown enumeration member, an unparsable number - is reported as an error that
/// names only that one property, and every other property still binds; the failed property keeps
/// the default value declared by its type. This mirrors ADR 0004: the binder reports, it never
/// destroys an object and never decides what a caller should do about a diagnostic.
/// </para>
/// <para>
/// Enumeration values are validated against the members the enum actually declares. Text that the
/// converter accepts as a raw number - <c>object_method = 42</c> - would otherwise bind silently to
/// an undefined member, which the contract forbids; such a property is undone and reported instead.
/// A combined <see cref="System.FlagsAttribute"/> value is not a declared member either, so it is
/// rejected the same way; no enumeration reached by this contract is a flags enum.
/// </para>
/// <para>
/// Failures are isolated with the <c>Path</c> that Newtonsoft reports. An unparsable number throws
/// <see cref="JsonReaderException"/> while a bad enumeration member throws
/// <see cref="JsonSerializationException"/>; the two are siblings rather than one being a subclass
/// of the other, so both are read explicitly. Document-level problems - a type that cannot be
/// constructed at all - report an empty <c>Path</c> and end the attempt.
/// </para>
/// </remarks>
public static class PropertiesBinder
{
    /// <summary>
    /// Declared names per bound type, keyed by name ignoring case and mapping to the member that
    /// declares it.
    /// </summary>
    /// <remarks>
    /// Only read after construction; once an entry is stored it is never edited again, so callers
    /// borrowing the instance cannot observe a partial schema.
    /// </remarks>
    private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> _schemaCache = new();

    /// <summary>
    /// Binds an already parsed set of pairs onto <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">Type whose <see cref="JsonPropertyAttribute"/> declarations are the schema.</typeparam>
    /// <param name="parsed">Result of the stage-one parser.</param>
    /// <returns>The bound instance, or a null value when the document itself could not be bound.</returns>
    public static PropertiesBindResult<T> Bind<T>(PropertiesParseResult parsed) where T : class
    {
        List<PropertiesDiagnostic> diagnostics = [];
        if (parsed is null)
        {
            diagnostics.Add(Diagnostic(
                -1,
                PropertiesDiagnosticKind.DocumentBindFailed,
                PropertiesDiagnosticSeverity.Error,
                null,
                "No stage-one result was supplied."));
            return new PropertiesBindResult<T>(null, diagnostics);
        }

        Dictionary<string, PropertyInfo> known = GetSchema<T>();
        Dictionary<string, int> indexByName = new(StringComparer.OrdinalIgnoreCase);
        JObject jObject = new();
        foreach (PropertiesEntry entry in parsed.Entries)
        {
            if (!known.ContainsKey(entry.Name))
            {
                diagnostics.Add(Diagnostic(
                    entry.Index,
                    PropertiesDiagnosticKind.UnknownKey,
                    PropertiesDiagnosticSeverity.Warning,
                    entry.Name,
                    "Unknown property '" + entry.Name + "'; it was ignored."));
                continue;
            }

            // The pair is handed on under the author's own key text, which is what ADR 0004
            // prescribes and what the binding library matches ignoring case.
            jObject[entry.Name] = entry.Value;
            indexByName[entry.Name] = entry.Index;
        }

        while (true)
        {
            T? value;
            try
            {
                value = jObject.ToObject<T>();
            }
            catch (JsonException error)
            {
                string? failedName = RemoveProperty(jObject, ReadPath(error));
                if (failedName is null)
                {
                    diagnostics.Add(Diagnostic(
                        -1,
                        PropertiesDiagnosticKind.DocumentBindFailed,
                        PropertiesDiagnosticSeverity.Error,
                        null,
                        "Properties could not be bound to " + typeof(T).Name + ": " + error.Message));
                    return new PropertiesBindResult<T>(null, diagnostics);
                }

                diagnostics.Add(Diagnostic(
                    indexByName.TryGetValue(failedName, out int index) ? index : -1,
                    PropertiesDiagnosticKind.FieldBindFailed,
                    PropertiesDiagnosticSeverity.Error,
                    failedName,
                    "Property '" + failedName + "' could not be bound: " + error.Message));
                continue;
            }

            if (value is null)
            {
                diagnostics.Add(Diagnostic(
                    -1,
                    PropertiesDiagnosticKind.DocumentBindFailed,
                    PropertiesDiagnosticSeverity.Error,
                    null,
                    "Properties could not be bound to " + typeof(T).Name + "."));
                return new PropertiesBindResult<T>(null, diagnostics);
            }

            // The converter accepts numeric text without checking that the enum declares it, so a
            // successfully bound member still has to be validated against the declared members.
            string? undefinedEnum = FindUndefinedEnum(value, jObject, known, out string enumMessage);
            if (undefinedEnum is null)
            {
                return new PropertiesBindResult<T>(value, diagnostics);
            }

            jObject.Remove(undefinedEnum);
            diagnostics.Add(Diagnostic(
                indexByName.TryGetValue(undefinedEnum, out int enumIndex) ? enumIndex : -1,
                PropertiesDiagnosticKind.FieldBindFailed,
                PropertiesDiagnosticSeverity.Error,
                undefinedEnum,
                enumMessage));
        }
    }

    /// <summary>
    /// Splits a raw properties array and binds it onto <typeparamref name="T"/> in one call.
    /// </summary>
    /// <typeparam name="T">Type whose <see cref="JsonPropertyAttribute"/> declarations are the schema.</typeparam>
    /// <param name="raw">Elements to split, exactly as stored on <c>ObjectData.properties</c>.</param>
    /// <returns>The bound instance and the diagnostics of both stages, stage one first.</returns>
    public static PropertiesBindResult<T> Bind<T>(string?[]? raw) where T : class
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(raw);
        PropertiesBindResult<T> bound = Bind<T>(parsed);
        List<PropertiesDiagnostic> diagnostics = [.. parsed.Diagnostics, .. bound.Diagnostics];
        return new PropertiesBindResult<T>(bound.Value, diagnostics);
    }

    /// <summary>Reads the failing member path from whichever sibling reports one.</summary>
    /// <param name="error">Exception raised by the binding library.</param>
    /// <returns>The path, or <see langword="null"/> when no path is available.</returns>
    private static string? ReadPath(JsonException error)
    {
        switch (error)
        {
            case JsonReaderException reader:
                return reader.Path;
            case JsonSerializationException serialization:
                return serialization.Path;
            default:
                return null;
        }
    }

    /// <summary>Removes the property a failure named, so the rest can still be bound.</summary>
    /// <param name="jObject">Object being bound.</param>
    /// <param name="path">Path reported by the binding library.</param>
    /// <returns>The removed property name, or <see langword="null"/> when nothing could be isolated.</returns>
    private static string? RemoveProperty(JObject jObject, string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        string root = path!;
        int separator = root.IndexOf('.');
        if (separator >= 0)
        {
            root = root.Substring(0, separator);
        }

        string? match = null;
        foreach (JProperty property in jObject.Properties())
        {
            if (string.Equals(property.Name, root, StringComparison.OrdinalIgnoreCase))
            {
                match = property.Name;
                break;
            }
        }

        if (match is null)
        {
            return null;
        }

        return jObject.Remove(match) ? match : null;
    }

    /// <summary>
    /// Finds a bound enum property whose value the enum does not declare.
    /// </summary>
    /// <typeparam name="T">Type the pairs were bound to.</typeparam>
    /// <param name="value">Instance that was just bound.</param>
    /// <param name="jObject">Object the instance came from; only present names are inspected.</param>
    /// <param name="known">Schema of <typeparamref name="T"/>.</param>
    /// <param name="message">Description of the first offending property.</param>
    /// <returns>The offending property name, or <see langword="null"/> when every value is declared.</returns>
    /// <remarks>
    /// Only names still present on <paramref name="jObject"/> are inspected, and every offender is
    /// removed before the next attempt, so the set of candidates strictly shrinks and binding
    /// cannot loop forever.
    /// </remarks>
    private static string? FindUndefinedEnum<T>(
        T value,
        JObject jObject,
        Dictionary<string, PropertyInfo> known,
        out string message) where T : class
    {
        message = string.Empty;
        foreach (JProperty present in jObject.Properties())
        {
            if (!known.TryGetValue(present.Name, out PropertyInfo? declared))
            {
                continue;
            }

            Type memberType = declared.PropertyType;
            Type enumType = Nullable.GetUnderlyingType(memberType) ?? memberType;
            if (!enumType.IsEnum)
            {
                continue;
            }

            // A write-only member binds without a getter, so reading it back to validate the value
            // would raise ArgumentException and escape this method. Its value cannot be inspected,
            // so it is skipped rather than risking the no-throw contract.
            if (!declared.CanRead)
            {
                continue;
            }

            object? bound = declared.GetValue(value, null);
            if (bound is null || Enum.IsDefined(enumType, bound))
            {
                continue;
            }

            message = "Property '" + present.Name + "' was bound to '" + bound
                + "', which is not a declared member of '" + enumType.Name
                + "'; the value was ignored and the default kept.";
            return present.Name;
        }

        return null;
    }

    /// <summary>Recovers the set of names <typeparamref name="T"/> declares, keyed ignoring case.</summary>
    /// <typeparam name="T">Type whose <see cref="JsonPropertyAttribute"/> declarations are the schema.</typeparam>
    /// <returns>Declared name to the property that declares it.</returns>
    private static Dictionary<string, PropertyInfo> GetSchema<T>()
    {
        Type type = typeof(T);
        lock (_schemaCache)
        {
            if (_schemaCache.TryGetValue(type, out Dictionary<string, PropertyInfo>? existing))
            {
                return existing;
            }

            Dictionary<string, PropertyInfo> schema = new(StringComparer.OrdinalIgnoreCase);
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (property.GetIndexParameters().Length > 0)
                {
                    continue;
                }

                AddDeclaredName(schema, property);
            }

            _schemaCache[type] = schema;
            return schema;
        }
    }

    /// <summary>Adds a property to the schema when it carries a <see cref="JsonPropertyAttribute"/>.</summary>
    /// <param name="schema">Schema being built.</param>
    /// <param name="property">Property to inspect.</param>
    private static void AddDeclaredName(Dictionary<string, PropertyInfo> schema, PropertyInfo property)
    {
        foreach (object attribute in property.GetCustomAttributes(typeof(JsonPropertyAttribute), true))
        {
            if (attribute is not JsonPropertyAttribute declared)
            {
                continue;
            }

            string name = declared.PropertyName ?? property.Name;
            if (!schema.ContainsKey(name))
            {
                schema[name] = property;
            }
        }
    }

    /// <summary>Builds a stage-two diagnostic.</summary>
    /// <param name="index">Source element index, or -1 when no single element caused the problem.</param>
    /// <param name="kind">Problem category.</param>
    /// <param name="severity">Severity used by consumers to decide between warning and failure.</param>
    /// <param name="name">Name involved in the problem, or <see langword="null"/> when none applies.</param>
    /// <param name="message">Human-readable description for logging.</param>
    /// <returns>The diagnostic.</returns>
    private static PropertiesDiagnostic Diagnostic(
        int index,
        PropertiesDiagnosticKind kind,
        PropertiesDiagnosticSeverity severity,
        string? name,
        string message) =>
        new(index, kind, severity, name, message);
}

/// <summary>Result of binding parsed scalar properties onto a type.</summary>
/// <typeparam name="T">Type the pairs were bound to.</typeparam>
public sealed class PropertiesBindResult<T> where T : class
{
    /// <summary>
    /// The bound instance, or <see langword="null"/> when the document itself could not be bound.
    /// </summary>
    /// <remarks>
    /// A null value means no instance was produced at all; a property that failed on its own keeps
    /// its declared default and does not make this null.
    /// </remarks>
    public T? Value { get; }
    /// <summary>Problems found while binding, in the order they were found.</summary>
    public List<PropertiesDiagnostic> Diagnostics { get; }

    internal PropertiesBindResult(T? value, List<PropertiesDiagnostic> diagnostics)
    {
        Value = value;
        Diagnostics = diagnostics;
    }
}
