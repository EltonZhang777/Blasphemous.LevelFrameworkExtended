using Gameplay.GameControllers.Enemies.MeltedLady.Attack;
using Gameplay.GameControllers.Entities;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// Spawns one of the MeltedLady enemies together with the teleport points its behaviour
/// requires. <c>MeltedLadyBehaviour.OnStart</c> looks the points up once and switches its
/// own entity off when it finds none, which is why a teleport layout has to travel with
/// the spawn configuration instead of the level data.
/// </summary>
/// <remarks>
/// This modifier only declares the layout. <see cref="EnemySpawnModifier"/> stores it on
/// <see cref="EnemySpawnMarker"/> while the enemy does not exist yet, and the activator
/// invokes <see cref="EnemySpawnMarker.OnEnemyReady"/> once it does. The creation itself
/// also lives here rather than in the activator, so the shared spawn pipeline never has
/// to know what a teleport point is.
/// </remarks>
internal sealed class MeltedLadySpawnModifier : EnemySpawnModifier
{
    /// <summary>
    /// Fewest teleport points that work. The behaviour always excludes the point it stands
    /// on, so a lone point leaves the second lookup without a target and the attack
    /// position dereferences null.
    /// </summary>
    internal const int MinimumTeleportPoints = 2;

    /// <summary>Teleport points created when a creator does not ask for another layout.</summary>
    internal const int DefaultTeleportPoints = 4;

    /// <summary>Radius of the ring those points are spread on.</summary>
    internal const float DefaultTeleportRadius = 2.5f;

    private readonly int _teleportPoints;
    private readonly float _teleportRadius;

    /// <param name="entityName">Name used by the game for the spawned enemy.</param>
    /// <param name="lift">Vertical offset applied when the enemy is placed.</param>
    /// <param name="teleportPoints">How many points to create; clamped to <see cref="MinimumTeleportPoints"/>.</param>
    /// <param name="teleportRadius">Radius of the ring the points are spread on.</param>
    internal MeltedLadySpawnModifier(
        string entityName,
        float lift,
        int teleportPoints = DefaultTeleportPoints,
        float teleportRadius = DefaultTeleportRadius)
        : base(entityName, lift)
    {
        _teleportPoints = teleportPoints < MinimumTeleportPoints ? MinimumTeleportPoints : teleportPoints;
        _teleportRadius = teleportRadius;
    }

    /// <inheritdoc/>
    protected override void ConfigureMarker(EnemySpawnMarker marker)
    {
        marker.OnEnemyReady = AttachTeleportPoints;
    }

    /// <summary>
    /// Attaches the teleport points the layout asks for. They are children of the enemy, so
    /// they leave with it and a re-entered level never accumulates orphans.
    /// </summary>
    private void AttachTeleportPoints(Enemy enemy)
    {
        for (int i = 0; i < _teleportPoints; i++)
        {
            float angle = 2f * Mathf.PI * i / _teleportPoints;
            GameObject teleportPoint = new GameObject($"{enemy.name}TeleportPoint{i}");
            teleportPoint.transform.SetParent(enemy.transform, false);
            teleportPoint.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * _teleportRadius,
                Mathf.Sin(angle) * _teleportRadius,
                0f);

            // The vanilla points all keep the random spread at zero; it stays off here too.
            teleportPoint.AddComponent<MeltedLadyTeleportPoint>();
        }
    }
}
