#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// The activation path of the authentic Chime Ringer behind the canonical
/// <c>enemy-brassRinger</c> registration. It owns the choice to activate or terminally skip one
/// placement; the shared spawn pipeline only stores and honours the returned plan.
/// </summary>
internal sealed class ChimeRingerSpawnModifier : EnemySpawnModifier
{
    /// <param name="entityName">Name used by the game for the spawned enemy.</param>
    /// <param name="lift">Vertical offset applied when the enemy is placed.</param>
    internal ChimeRingerSpawnModifier(string entityName, float lift)
        : base(entityName, lift)
    {
    }

    /// <inheritdoc/>
    protected override void ConfigureMarker(EnemySpawnMarker marker)
    {
        // Capture the edit id now: the marker belongs to this placement, while the enemy is only
        // created later by the native spawn point and handed to the preparation callback.
        string identity = marker.EnemyId;
        marker.PrepareActivation = enemy => ChimeRingerActivationAdapter.Prepare(identity, enemy);
    }
}
