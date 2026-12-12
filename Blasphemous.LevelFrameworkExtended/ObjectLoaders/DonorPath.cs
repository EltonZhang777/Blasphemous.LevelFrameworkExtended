#nullable enable
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>
/// Splits a donor path into the literal object names a <see cref="DonorLoader"/> walks.
/// </summary>
/// <remarks>
/// Unlike the framework's <c>{n}</c> scene paths, a donor path addresses object names only. Index
/// syntax is rejected rather than treated as a name, because a donor is chosen for what it is, not
/// for where a particular copy happens to sit in a donor scene's child list.
/// </remarks>
internal static class DonorPath
{
    /// <summary>Splits a path into segments, or reports why it cannot be walked.</summary>
    /// <param name="path">Slash-separated object names, outermost first.</param>
    /// <param name="segments">The names in hierarchy order, or an empty array on failure.</param>
    /// <param name="error">A description of the first problem, or <see langword="null"/>.</param>
    /// <returns>Whether the path can be walked.</returns>
    internal static bool TryParse(string? path, out string[] segments, out string? error)
    {
        segments = new string[0];
        if (string.IsNullOrEmpty(path))
        {
            error = "The donor path is empty.";
            return false;
        }

        string[] parsed = path!.Split('/');
        List<string> names = new(parsed.Length);
        for (int index = 0; index < parsed.Length; index++)
        {
            string segment = parsed[index];
            if (segment.Length == 0)
            {
                error = "The donor path has an empty segment at position " + index + ".";
                return false;
            }

            if (segment.Length >= 2 && segment[0] == '{' && segment[segment.Length - 1] == '}')
            {
                error = "The donor path uses index syntax '" + segment
                    + "'; donor segments are literal object names.";
                return false;
            }

            names.Add(segment);
        }

        segments = names.ToArray();
        error = null;
        return true;
    }
}
