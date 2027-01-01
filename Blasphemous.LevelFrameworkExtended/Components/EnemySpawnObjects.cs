using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Loaders;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Framework.Managers;
using Gameplay.GameControllers.Enemies.Framework.IA;
using Gameplay.GameControllers.Entities;
using System.Collections;
using System.Collections.Generic;
using Tools.Level.Layout;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// Level objects that spawn one enemy per JSON entry, for example:
/// <code>{ "type": "enemy-chainedAngel", "id": "angel-1", "position": { "x": 370, "y": 133 } }</code>
/// The spawn point is cloned from the enemy's vanilla scene, so the enemy prefab
/// reference is already serialized on it. <see cref="EnemySpawnActivator"/> places
/// and enables the enemy one frame later, after the level's colliders exist.
/// </summary>
internal static class EnemySpawnObjects
{
    /// <summary>One level object per enemy that has a reusable EnemySpawnPoint template.</summary>
    internal static IEnumerable<LevelObject> CreateAll()
    {
        return new LevelObject[]
        {
        new LevelObject("enemy-newFlagellant", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("NewFlagellant", 0.10f)),
        new LevelObject("enemy-acolyte", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (10)"), new EnemySpawnModifier("Acolyte", 1.78f)),
        new LevelObject("enemy-bellCarrier", new SceneLoader("D03Z01S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("Bell Carrier", 1.64f)),
        new LevelObject("enemy-bellGhost", new SceneLoader("D02Z01S05_LOGIC", "CHARACTERS/ENEMIES/SPAWN (8)"), new EnemySpawnModifier("BellGhost", 0.10f)),
        new LevelObject("enemy-stoners", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (9)"), new EnemySpawnModifier("Stoners", 1.21f)),
        new LevelObject("enemy-ghostKnight", new SceneLoader("D03Z03S03_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("GhostKnight", 0.10f)),
        new LevelObject("enemy-reekLeader", new SceneLoader("D01Z05S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (3)"), new EnemySpawnModifier("ReekLeader", 0.14f)), // target summoned by ReekLeader
        new LevelObject("enemy-headThrower", new SceneLoader("D05Z01S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("HeadThrower", 0.34f)),
        new LevelObject("enemy-rangedWallEnemy", new SceneLoader("D03Z03S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("RangedWallEnemy", 0.70f)),
        new LevelObject("enemy-nun", new SceneLoader("D02Z03S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("Nun", 0.15f)),
        new LevelObject("enemy-crossCrawler", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (19)"), new EnemySpawnModifier("CrossCrawler", 0.10f)),
        new LevelObject("enemy-bishop", new SceneLoader("D01Z04S06_LOGIC", "CHARACTERS/ENEMIES/SPAWN (9)"), new EnemySpawnModifier("Bishop", 2.35f)),
        new LevelObject("enemy-menina", new SceneLoader("D01Z03S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (9)"), new EnemySpawnModifier("Menina", 0.15f)),
        new LevelObject("enemy-shooterProcessioner", new SceneLoader("D04Z01S04_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("ShooterProcessioner", 0.10f)),
        new LevelObject("enemy-rangedBoomerang", new SceneLoader("D03Z01S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (6)"), new EnemySpawnModifier("RangedBoomerang", 0.17f)),
        new LevelObject("enemy-roller", new SceneLoader("D03Z01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (3)"), new EnemySpawnModifier("Roller", 0.10f)),
        new LevelObject("enemy-axeRoller", new SceneLoader("D20Z02S03_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("Axe Roller", 0.10f)),
        new LevelObject("enemy-homingTurret", new SceneLoader("D20Z02S04_LOGIC", "CHARACTERS/ENEMIES/SPAWN (5)"), new EnemySpawnModifier("HomingTurret", 0.10f)),
        new LevelObject("enemy-drownedCorpse", new SceneLoader("D20Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (7)"), new EnemySpawnModifier("Drowned Corpse", 0.10f)),
        new LevelObject("enemy-fireThrower", new SceneLoader("D02Z03S05_LOGIC", "CHARACTERS/ENEMIES/SPAWN (6)"), new EnemySpawnModifier("Firethrower", 0.20f)),
        new LevelObject("enemy-jumper", new SceneLoader("D02Z03S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("Jumper", 0.10f)),
        new LevelObject("enemy-flyingPortrait", new SceneLoader("D05Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (3)"), new EnemySpawnModifier("FlyingPortrait", 0.10f)),
        new LevelObject("enemy-shieldMaiden", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (6)"), new EnemySpawnModifier("ShieldMaiden", 0.10f)),
        new LevelObject("enemy-viciousDasher", new SceneLoader("D04Z02S05_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("ViciousDasher", 0.10f)),
        new LevelObject("enemy-meltedLady", new SceneLoader("D02Z03S06_LOGIC", "CHARACTERS/ENEMIES/SPAWN (6)"), new MeltedLadySpawnModifier("MeltedLady", 0.18f)),
        new LevelObject("enemy-undergroundCaveSwimmer", new SceneLoader("D02Z01S03_LOGIC", "CHARACTERS/ENEMIES/SPAWN (3)"), new EnemySpawnModifier("UndergroundCaveSwimmer", 0.10f)),
        new LevelObject("enemy-cowardTrapper", new SceneLoader("D04Z01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("CowardTrapper", 0.10f)),
        new LevelObject("enemy-lanceAngel", new SceneLoader("D06Z01S06_LOGIC", "CHARACTERS/ENEMIES/SPAWN (6)"), new EnemySpawnModifier("LanceAngel", 0.94f)),
        new LevelObject("enemy-jarThrower", new SceneLoader("D02Z01S03_LOGIC", "SPAWN"), new EnemySpawnModifier("JarThrower", 0.17f)),
        new LevelObject("enemy-runner", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (3)"), new EnemySpawnModifier("Runner", 0.10f)),
        new LevelObject("enemy-flagellantVariantB", new SceneLoader("D02Z01S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("FlagellantVariant_B", 1.83f)),
        new LevelObject("enemy-acolyteVariantB", new SceneLoader("D04Z02S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (1)"), new EnemySpawnModifier("AcolyteVariant_B", 1.78f)),
        new LevelObject("enemy-bellGhostVariantB", new SceneLoader("D01BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (17)"), new EnemySpawnModifier("BellGhostVariant_B", 0.10f)),
        new LevelObject("enemy-mudCrawler", new SceneLoader("D01Z01S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (8)"), new EnemySpawnModifier("MudCrawler", 0.10f)),
        new LevelObject("enemy-wheelCarrier", new SceneLoader("D01Z01S01_LOGIC", "ENEMIES/SPAWN (15)"), new EnemySpawnModifier("WheelCarrier", 0.11f)),
        new LevelObject("enemy-fool", new SceneLoader("D01Z01S01_LOGIC", "ENEMIES/SPAWN"), new EnemySpawnModifier("Fool", 0.12f)),
        new LevelObject("enemy-sewerCrawler", new SceneLoader("D01Z05S03_LOGIC", "CHARACTERS/ENEMIES/SPAWN (5)"), new EnemySpawnModifier("SewerCrawler", 0.10f)),
        new LevelObject("enemy-brassRinger", new SceneLoader("D03Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (1)"), new ChimeRingerSpawnModifier("Brass Ringer", 0.10f)),
        new LevelObject("enemy-cauldronNun", new SceneLoader("D02Z03S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("Cauldron Nun", 0.10f)),
        new LevelObject("enemy-wallEnemySnow", new SceneLoader("D02Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("WallEnemySnow", 0.70f)),
        new LevelObject("enemy-patrollingFlyingEnemy", new SceneLoader("D03Z01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN_PATROLLING (3)"), new EnemySpawnModifier("PatrollingFlyingEnemy", 0.10f)),
        new LevelObject("enemy-inkLady", new SceneLoader("D05Z01S07_LOGIC", "CHARACTERS/ENEMIES/SPAWN (4)"), new MeltedLadySpawnModifier("InkLady", 0.18f)),
        new LevelObject("enemy-lionHead", new SceneLoader("D09BZ01S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (1)"), new EnemySpawnModifier("LionHead", 0.15f)),
        new LevelObject("enemy-goldenCorpse", new SceneLoader("D05Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("GoldenCorpse", 0.12f)),
        new LevelObject("enemy-walkingTombKing", new SceneLoader("D02Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (1)"), new EnemySpawnModifier("WalkingTomb_King", 0.16f)),
        new LevelObject("enemy-rangedBoomerangVar", new SceneLoader("D05Z01S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN (5)"), new EnemySpawnModifier("RangedBoomerang_Var", 0.17f)),
        new LevelObject("enemy-shooterProcessionerAngel", new SceneLoader("D06Z01S13_LOGIC", "CHARACTERS/ENEMIES/SPAWN (4)"), new EnemySpawnModifier("ShooterProcessioner_AngelVariation", 0.10f)),
        new LevelObject("enemy-jumperVariant", new SceneLoader("D04Z02S09_LOGIC", "CHARACTERS/ENEMIES/SPAWN (7)"), new EnemySpawnModifier("JumperVariant", 0.10f)),
        new LevelObject("enemy-isabel", new SceneLoader("D05Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("Isabel", 0.10f)),
        new LevelObject("enemy-chainedAngel", new SceneLoader("D06Z01S07_LOGIC", "CHARACTERS/ENEMIES/SPAWN (2)"), new EnemySpawnModifier("ChainedAngel", 0.10f)),
        new LevelObject("enemy-patrollingFlyingEnemyCannon", new SceneLoader("D06Z01S04_LOGIC", "CHARACTERS/ENEMIES/SPAWN_PATROLLING"), new EnemySpawnModifier("PatrollingFlyingEnemyCannon", 0.10f)),
        };
    }
}

/// <summary>Configures a cloned spawn point: enemy name, lift and deferred activation.</summary>
internal class EnemySpawnModifier : IModifier
{
    private readonly string _entityName;
    private readonly float _lift;

    /// <param name="entityName">Name used by the game for the spawned enemy.</param>
    /// <param name="lift">Vertical offset applied when the enemy is placed, computed from its collider/probes.</param>
    internal EnemySpawnModifier(string entityName, float lift)
    {
        _entityName = entityName;
        _lift = lift;
    }

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = string.IsNullOrEmpty(data.id) ? "EnemySpawn" : data.id;

        EnemySpawnPoint point = obj.GetComponent<EnemySpawnPoint>();
        if (point == null)
        {
            ModLog.Warn($"Object '{obj.name}' has no {nameof(EnemySpawnPoint)}, so enemy '{_entityName}' cannot be spawned from it");
            return;
        }

        // Keep the enemy inactive; EnemySpawnActivator activates it one frame later.
        point.SpawnEnabledEnemy = false;
        point.SpawnOnArena = false;
        point.EnableBehaviourOnLoad = true;
        point.EnablePersistence = false;
        point.EnemySpawnDisabled = false;
        point.EntityName = _entityName;

        EnemySpawnMarker marker = obj.AddComponent<EnemySpawnMarker>();
        marker.EnemyId = data.id;
        marker.Lift = _lift;
        ConfigureMarker(marker);

        foreach (SpriteRenderer renderer in obj.GetComponentsInChildren<SpriteRenderer>(true))
            renderer.enabled = false;
    }

    /// <summary>
    /// Stores this modifier's own configuration on the marker. Subclasses that need more
    /// than a name and a lift override this instead of the whole placement pipeline.
    /// </summary>
    protected virtual void ConfigureMarker(EnemySpawnMarker marker)
    {
    }
}

/// <summary>Marks a cloned spawn point and stores where its enemy should be placed.</summary>
internal sealed class EnemySpawnMarker : MonoBehaviour
{
    /// <summary>Gets or sets the level edit id, used only for diagnostics.</summary>
    internal string EnemyId { get; set; }

    /// <summary>Gets or sets the vertical offset applied when placing the enemy.</summary>
    internal float Lift { get; set; } = 0.1f;

    /// <summary>
    /// Gets or sets a hook that runs once the enemy exists but before it is enabled.
    /// </summary>
    /// <remarks>
    /// An enemy that needs something attached to it before its behaviour starts can
    /// attach it here. The behaviour of several enemies looks its surroundings up
    /// exactly once on <c>Start</c> and disables the entity when the lookup is empty,
    /// so anything they depend on has to be in place before <c>SetActive(true)</c>.
    /// </remarks>
    internal System.Action<Enemy> OnEnemyReady { get; set; }

    /// <summary>
    /// Gets or sets an optional creator-owned preparation that decides whether this placement may
    /// be activated. It runs after <see cref="OnEnemyReady"/> and while the enemy is still inactive.
    /// </summary>
    /// <remarks>
    /// This is the opt-in pre-activation boundary. Generic enemies leave it unset and keep the
    /// default activation path. A creator that sets it returns a plan describing either normal
    /// activation or a terminal skip whose cleanup the activator must honour.
    /// </remarks>
    internal System.Func<Enemy, EnemyActivationPlan> PrepareActivation { get; set; }
}

/// <summary>
/// Places and enables every marked enemy one frame after a level loads, once the
/// physics scene exists. Ground enemies spawned at floor height would otherwise
/// write float.MinValue into Y when their ground probes start inside the floor.
/// </summary>
internal sealed class EnemySpawnActivator : MonoBehaviour
{
    /// <summary>Creates the activator for the current level if it does not exist yet.</summary>
    internal static void Ensure()
    {
        if (Object.FindObjectOfType<EnemySpawnActivator>() == null)
            new GameObject("EnemySpawnActivator").AddComponent<EnemySpawnActivator>();
    }

    private IEnumerator Start()
    {
        yield return null;

        EnemySpawnMarker[] markers = Object.FindObjectsOfType<EnemySpawnMarker>();
        for (int i = 0; i < markers.Length; i++)
        {
            EnemySpawnPoint point = markers[i].GetComponent<EnemySpawnPoint>();
            if (point == null || point.SpawnedEnemy == null)
            {
                ModLog.Warn($"Enemy '{markers[i].EnemyId}' could not be activated: " +
                    (point == null ? $"its spawn point lost its {nameof(EnemySpawnPoint)}" : "no enemy was created for it"));
                continue;
            }

            float lift = markers[i].Lift > 0f ? markers[i].Lift : 0.1f;
            point.SpawnedEnemy.transform.position = point.transform.position + new Vector3(0f, lift, 0f);

            // Runs while the enemy is still disabled. Anything a behaviour looks up on
            // Start has to exist by now, because it only gets that one look.
            markers[i].OnEnemyReady?.Invoke(point.SpawnedEnemy);

            // Creators that need a guarded activation opt in here. The shared pipeline only
            // honours their plan and performs generic ordering and cleanup; it owns no
            // knowledge of what the guard protects or why a placement was discarded.
            EnemyActivationPlan plan = markers[i].PrepareActivation != null
                ? markers[i].PrepareActivation(point.SpawnedEnemy)
                : EnemyActivationPlan.Activate;
            if (plan.Decision != EnemyActivationDecision.Activate)
            {
                try
                {
                    plan.EnsureCleanedUp();
                }
                finally
                {
                    // A discarded placement must leave no activation marker or callback behind.
                    // This is generic terminal hygiene; only opting-in creators return this plan.
                    markers[i].OnEnemyReady = null;
                    markers[i].PrepareActivation = null;
                    DestroyImmediate(markers[i]);
                }

                continue;
            }

            point.SpawnedEnemy.gameObject.SetActive(true);
            WakeLateSpawn(point.SpawnedEnemy);
        }

        Destroy(gameObject);
    }

    /// <summary>
    /// Many enemies disable their behaviour in OnAwake and only re-enable it from
    /// <c>SpawnManager.OnPlayerSpawn</c>, which has already fired by the time a level edit
    /// spawns anything. ChainedAngel, BellGhost, LanceAngel, Legionary, WalkingTomb,
    /// JarThrower, CowardTrapper, Roller, Runner, ShieldMaiden, FloatingLady,
    /// ShooterProcessioner, RangedBoomerang, BellCarrier, PietyMonster and
    /// BejeweledSaintHead all follow that pattern and would otherwise stand still.
    /// Replay the two steps those handlers perform, on this enemy only.
    /// </summary>
    private static void WakeLateSpawn(Enemy enemy)
    {
        if (enemy.Target == null && Core.Logic.Penitent != null)
            enemy.Target = Core.Logic.Penitent.gameObject;

        EnemyBehaviour[] behaviours = enemy.GetComponentsInChildren<EnemyBehaviour>(true);
        for (int i = 0; i < behaviours.Length; i++)
        {
            if (!behaviours[i].enabled)
                behaviours[i].enabled = true;
        }
    }
}
