#nullable enable
namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// One-way latch a placed folded ladder follows, plus the persistent id its placement derives.
/// </summary>
/// <remarks>
/// This type holds no Unity reference on purpose: the rule "unfold at most once, and never toggle
/// the ladder closed again" is pure state and is tested without a game object. Opening goes through
/// the vanilla <c>ActionableLadder.Use()</c>, which toggles, so calling it on a ladder that is
/// already open would close it; <see cref="TryOpen"/> exists to make that call impossible.
/// </remarks>
internal sealed class FoldedLadderState
{
    /// <summary>Prefix of the persistent id a placed ladder derives from its edit id.</summary>
    public const string PersistentIdPrefix = "LADDER-";

    /// <summary>Gets whether this placement has already been unfolded.</summary>
    public bool HasOpened { get; private set; }

    /// <summary>Builds the persistent id of the ladder placed by one edit.</summary>
    /// <param name="editId">The edit's <c>id</c>, unique per placement within a level file.</param>
    /// <returns>The id in the form <c>LADDER-&lt;edit id&gt;</c>.</returns>
    public static string PersistentId(string editId) => PersistentIdPrefix + editId;

    /// <summary>
    /// Decides whether the caller has to unfold the ladder now.
    /// </summary>
    /// <param name="flagValue">Current value of the configured <c>open_flag</c>.</param>
    /// <param name="ladderIsOpen">Whether the ladder already reports itself as open.</param>
    /// <returns>
    /// <see langword="true"/> exactly once, when a folded ladder has to be unfolded. It is
    /// <see langword="false"/> for a false flag, for a ladder that is already open (which is
    /// adopted as opened, so it is never toggled closed), and for every call after the first
    /// unfold.
    /// </returns>
    public bool TryOpen(bool flagValue, bool ladderIsOpen)
    {
        if (HasOpened)
        {
            return false;
        }

        if (ladderIsOpen)
        {
            HasOpened = true;
            return false;
        }

        if (!flagValue)
        {
            return false;
        }

        HasOpened = true;
        return true;
    }
}
