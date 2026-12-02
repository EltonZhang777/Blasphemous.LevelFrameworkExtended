using Blasphemous.Framework.Levels.Loaders;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.ModdingAPI;
using System.Collections.Generic;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended;

///<inheritdoc/>
public class LevelFrameworkExtended : BlasMod
{

    #region LevelObject Creators
    private static readonly List<LevelObject> _creators =
    [
        #region Spikes
        // spikes
        new LevelObject("spikes-jondo-tiny",
            new SceneLoader("D03Z02S02_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Spikes/inverted-bell-spritesheet_56"),
            new SpikeModifier(new Vector2(0.9f, 0.8f))),
        new LevelObject("spikes-jondo",
            new SceneLoader("D03Z02S03_DECO", "MIDDLEGROUND/AfterPlayer/Spikes/inverted-bell-spritesheet_23"),
            new SpikeModifier()),
        new LevelObject("spikes-jondo-long",
            new SceneLoader("D03Z02S03_DECO", "MIDDLEGROUND/AfterPlayer/Spikes/inverted-bell-spritesheet_25"),
            new SpikeModifier(new Vector2(4f, 0.8f))),
        new LevelObject("spikes-patio",
            new SceneLoader("D04Z01S02_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Spikes/{0}"),
            new SpikeModifier(new Vector2(2.6f, 0.8f))),
        new LevelObject("spikes-canvases",
            new SceneLoader("D05Z02S01_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Spikes/{0}"),
            new SpikeModifier(new Vector2(3f, 0.8f))),
        new LevelObject("spikes-rooftops",
            new SceneLoader("D06Z01S04_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Spikes/{0}"),
            new SpikeModifier()),
        new LevelObject("spikes-brotherhood",
            new SceneLoader("D17BZ02S01_DECO", "MIDDLEGROUND (1)/AfterPlayer/Spikes/{0}"),
            new SpikeModifier()),
        new LevelObject("spikes-miriam",
            new SceneLoader("D23Z01S05_DECO", "MIDDLEGROUND/AfterPlayer/Spikes/{0}"),
            new SpikeModifier()),
        new LevelObject("spikes-wasteland",
            new SceneLoader("D01Z03S01_DECO", "MIDDLEGUROUND/AfterPlayer/Spikes/{0}"),
            new SpikeModifier()),
        #endregion Spikes

        # region Traps
        // other traps
        new LevelObject("bell-face",
            new SceneLoader("D03Z02S06_LOGIC", "TRAPS/TRAP_SHOCK_ENEMY"),
            new NoModifier("Face bell")),
        #endregion Traps

        #region Ladders
        // ladders
        new LevelObject("ladder-jondo",
            new SceneLoader("D03Z02S02_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Ladders/{0}"),
            new LadderModifier(0.8f)),
        new LevelObject("ladder-brotherhood",
            new SceneLoader("D17Z01S04_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Ladders/brotherhood-spritesheet_43"),
            new LadderModifier(1.6f)),
        #endregion Ladders

        #region Droppable Platforms
        // droppable platforms
        new LevelObject("platform-droppable-library",
            new SceneLoader("D05Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/library_spritesheet_34"),
            new ColliderModifer("OneWayDown", new Vector2(2f, 1f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-droppable-brotherhood",
            new SceneLoader("D17Z01S04_DECO", "MIDDLEGROUND/AfterPlayer/Floor/brotherhood-spritesheet_41"),
            new ColliderModifer("OneWayDown", new Vector2(2f, 1f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-droppable-Verdical-Graveryard",
            new SceneLoader("D02Z02S04_LOGIC", "TRAPS/GEO_ElusiveBlock_Deco_SnowyWood (64x32) (3)"),
            new NoModifier("platform-droppable-Verdical-Graveryard")),
        new LevelObject("platform-droppable-Theborder",
            new SceneLoader("D03Z01S01_LOGIC", "LOGIC/INTERACTABLES/GEO_ElusiveBlock_TheBorder (64x32) (3)"),
            new NoModifier("platform-droppable-Theborder")),
        new LevelObject("platform-droppable-Theborder2",
            new SceneLoader("D03Z02S02_LOGIC", "LOGIC/{0}/GEO_BlockOWD_Moving4"),
            new MovingPlatformModifier()),
        new LevelObject("platform-droppable-Garden",
            new SceneLoader("D04Z01S01_LOGIC", "LOGIC/INTERACTABLES/GEO_ElusiveBlock_Deco_Wood (64x32)"),
            new NoModifier("platform-droppable-Garden")),
        new LevelObject("platform-droppable-Garden2",
            new SceneLoader("D04Z01S01_LOGIC", "TRAPS/{3}/{2}"),
            new ColliderModifer("OneWayDown", new Vector2(2.9375f, 0.9375f), Vector2.zero)),
        new LevelObject("platform-droppable-Garden-1",
            new SceneLoader("D03Z03S05_LOGIC", "LOGIC/{0}/{0}"),
            new NoModifier("platform-droppable-Garden-1")),
        #endregion Droppable Platforms

        #region Solid Objects
        // solid objects
        new LevelObject("platform-solid-brotherhood",
            new SceneLoader("D17Z01S04_DECO", "MIDDLEGROUND/AfterPlayer/Floor/brotherhood-spritesheet_0"),
            new ColliderModifer("Floor", new Vector2(2f, 1f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Church1",
            new SceneLoader("D01BZ04S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/chapel-spritesheet_13"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Church2",
            new SceneLoader("D01BZ04S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/chapel-spritesheet_9"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Church3",
            new SceneLoader("D01BZ04S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/chapel-spritesheet_12"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-SewerpuzzleReward",
            new SceneLoader("D01BZ05S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/pilgrims-hide-out-spritesheet_0"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Church3-withcarpet",
            new SceneLoader("D01BZ04S01_LOGIC", "LOGIC/INTERACTABLES/ACT_Altar/Interactable Animation_level7/Level6/chapel-spritesheet_61 (1)"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-ossuary",
            new SceneLoader("D01BZ06S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/ossuary-crypt_0"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Santos", //喇叭哥
            new SceneLoader("D01BZ07S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/jibrael-room-cave_0"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Boss Ossary", //死歌
            new SceneLoader("D01BZ08S01_DECO", "FrontWalls (1)/FLOOR_DARK"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-TheHolyLand",
            new SceneLoader("D01Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_0 (4)"),
            new ColliderModifer("Floor", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-TheHolyLand2",
            new SceneLoader("D01Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_2 (3)"),
            new ColliderModifer("OneWayDown", new Vector2(1, 1), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-TheHolyLand3",
            new SceneLoader("D01Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_1"),
            new ColliderModifer("OneWayDown", new Vector2(1, 1), new Vector2(0f, -0.3f))),



        #endregion Solid Objects
        //Dalin's work
        //Wip:ShelfModifer
        #region Shelf
        new LevelObject("shelf01",
            new SceneLoader("D01BZ02S01_DECO","MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf01"),
            new NoModifier("shelf01")),
        new LevelObject("shelf02",
            new SceneLoader("D01BZ02S01_DECO","MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf02"),
            new NoModifier("shelf02")),
        new LevelObject("shelf03",
            new SceneLoader("D01BZ02S01_DECO","MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf03"),
            new NoModifier("shelf03"))
        #endregion Shelf

        
    ];
    #endregion LevelObject Creators

    internal LevelFrameworkExtended() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    ///<inheritdoc/>
    protected override void OnRegisterServices(ModServiceProvider provider)
    {
        foreach (LevelObject entry in _creators)
            entry.Register(provider);
    }

    ///<inheritdoc/>
    protected override void OnLevelLoaded(string oldLevel, string newLevel)
    {
#if DEBUG
        if (newLevel == "D08Z01S01")
            LogDroppablePlatformColliders();
#endif
    }

#if DEBUG
    private static readonly string[] _droppablePlatformObjectNames =
    [
        "test_levelobject_1",
        "test_levelobject_2",
        "platform-droppable-Verdical-Graveryard",
        "platform-droppable-Theborder",
        "platform-droppable-Theborder2",
        "platform-droppable-Garden",
        "test_levelobject_7",
        "platform-droppable-Garden-1"
    ];

    private static void LogDroppablePlatformColliders()
    {
        foreach (string objectName in _droppablePlatformObjectNames)
        {
            GameObject obj = GameObject.Find(objectName);
            if (obj == null)
            {
                ModLog.Error($"DROPPABLE_EVIDENCE missing_object={objectName}");
                continue;
            }

            Collider2D[] colliders = obj.GetComponentsInChildren<Collider2D>(true);
            int activeCount = 0;
            foreach (Collider2D collider in colliders)
            {
                if (collider.enabled && collider.gameObject.activeInHierarchy)
                    activeCount++;
            }

            ModLog.Info(
                $"DROPPABLE_EVIDENCE object={objectName} position={obj.transform.position} " +
                $"active_colliders={activeCount} total_colliders={colliders.Length}");

            foreach (Collider2D collider in colliders)
            {
                string geometry = collider switch
                {
                    BoxCollider2D box => $"size={box.size} offset={box.offset}",
                    CircleCollider2D circle => $"radius={circle.radius} offset={circle.offset}",
                    _ => $"bounds_size={collider.bounds.size} bounds_center={collider.bounds.center}"
                };

                ModLog.Info(
                    $"DROPPABLE_EVIDENCE_COLLIDER object={objectName} type={collider.GetType().Name} " +
                    $"enabled={collider.enabled} active={collider.gameObject.activeInHierarchy} " +
                    $"trigger={collider.isTrigger} layer={collider.gameObject.layer} {geometry}");
            }
        }
    }
#endif
}