using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectLoaders;

/// <summary>The handle chosen for one donor load, or the reason no scene was selected.</summary>
internal readonly struct DonorSceneSelection
{
    private DonorSceneSelection(bool isSelected, int handle, string diagnostic)
    {
        IsSelected = isSelected;
        Handle = handle;
        Diagnostic = diagnostic;
    }

    /// <summary>Whether exactly one valid newly loaded scene was identified.</summary>
    internal bool IsSelected { get; }

    /// <summary>The selected scene handle; zero when the selection failed.</summary>
    /// <remarks>A valid runtime scene handle is non-zero and may be negative.</remarks>
    internal int Handle { get; }

    /// <summary>The diagnostic for a failed selection; empty on success.</summary>
    internal string Diagnostic { get; }

    internal static DonorSceneSelection Selected(int handle)
    {
        return new DonorSceneSelection(true, handle, string.Empty);
    }

    internal static DonorSceneSelection Failed(string diagnostic)
    {
        return new DonorSceneSelection(false, 0, diagnostic);
    }
}

/// <summary>
/// Selects the one scene added by an additive donor load by comparing loaded scene handles.
/// </summary>
/// <remarks>
/// Looking a donor up by name can return an older scene with the same name, including the level
/// being played. This policy never uses a name: the caller snapshots every loaded scene handle
/// before the load and passes both snapshots after it completes. An older scene that remains
/// loaded is excluded even when the new donor has the same name; only the single new handle is
/// accepted. Missing, invalid, and ambiguous additions fail closed with a diagnostic.
/// </remarks>
internal static class DonorSceneSelectionPolicy
{
    /// <summary>Selects exactly one valid handle that is absent from the before snapshot.</summary>
    /// <param name="loadedBefore">Handles of every scene loaded before starting the donor load.</param>
    /// <param name="loadedAfter">Handles of every scene loaded after the donor load completes.</param>
    /// <returns>The selected handle, or a diagnostic explaining why the load cannot be used.</returns>
    internal static DonorSceneSelection Select(
        IEnumerable<int> loadedBefore,
        IEnumerable<int> loadedAfter)
    {
        if (loadedBefore == null)
        {
            throw new ArgumentNullException(nameof(loadedBefore));
        }

        if (loadedAfter == null)
        {
            throw new ArgumentNullException(nameof(loadedAfter));
        }

        HashSet<int> previous = new(loadedBefore);
        List<int> additions = new();
        foreach (int handle in loadedAfter)
        {
            if (!previous.Contains(handle) && !additions.Contains(handle))
            {
                additions.Add(handle);
            }
        }

        if (additions.Count == 0)
        {
            return DonorSceneSelection.Failed("the load did not add a new scene.");
        }

        if (additions.Count > 1)
        {
            return DonorSceneSelection.Failed(
                "the load added more than one new scene (handles "
                + string.Join(", ", additions.ConvertAll(value => value.ToString()).ToArray())
                + ").");
        }

        int selected = additions[0];
        // Scene.GetHashCode exposes the signed native scene handle. Real scenes can have a
        // negative handle; only zero denotes an invalid handle.
        if (selected == 0)
        {
            return DonorSceneSelection.Failed(
                "the only new scene has invalid handle " + selected + ".");
        }

        return DonorSceneSelection.Selected(selected);
    }
}
