using System.Collections.Generic;
using Tools.Level.Interactables;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Remembers which loaded doors were configured by <see cref="DoorTeleportAnchorModifier"/>.
/// </summary>
/// <remarks>
/// The use-time destination check must only affect anchor doors. A base-game door that happens to
/// carry the same fields keeps the base game's path because it was never registered here. Doors are
/// held by instance, so a recycled Unity instance id cannot reclassify another door.
/// </remarks>
internal static class DoorTeleportAnchorRegistry
{
    private static readonly HashSet<Door> Configured = new HashSet<Door>();

    /// <summary>Records a door that the anchor modifier configured successfully.</summary>
    /// <param name="door">The configured door component.</param>
    public static void Register(Door door)
    {
        if (door != null)
        {
            Configured.Add(door);
        }
    }

    /// <summary>Determines whether a loaded door was configured by the anchor modifier.</summary>
    /// <param name="door">The door to look up.</param>
    /// <returns><see langword="true"/> when the modifier registered this instance.</returns>
    public static bool IsRegistered(Door door)
    {
        return door != null && Configured.Contains(door);
    }
}
