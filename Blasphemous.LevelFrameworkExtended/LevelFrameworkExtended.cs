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
        #endregion Droppable Platforms

        #region Solid Objects
        // solid objects
        new LevelObject("platform-solid-brotherhood",
            new SceneLoader("D17Z01S04_DECO", "MIDDLEGROUND/AfterPlayer/Floor/brotherhood-spritesheet_0"),
            new ColliderModifer("Floor", new Vector2(2f, 1f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-Blood",
            new SceneLoader("D01Z03S05_LOGIC", "LOGIC/{1}/{1}/{0}"),
            new ColliderModifer("Floor", new Vector2(2f, 0.5f), new Vector2(0f, -0.5f))),
        new LevelObject("platform-solid-Boss Ossary",
            new SceneLoader("D01BZ06S01_DECO", "MIDDLEGROUND/AfterPlayer/Props/ossuary-crypt_8"),
            new ColliderModifer("Floor", new Vector2(3.438f, 0.6875f), new Vector2(0f, 0.75f))),
        new LevelObject("platform-solid-Church3-withcarpet",
            new SceneLoader("D01BZ04S01_LOGIC", "LOGIC/INTERACTABLES/ACT_Altar/Interactable Animation_level7/Level6/chapel-spritesheet_61 (1)"),
            new ColliderModifer("Floor", new Vector2(1.625f, 0.75f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Cristern1",
            new SceneLoader("D01Z05S01_DECO", "MIDDLEGROUND/{0}/{1}/{0}"),
            new ColliderModifer("OneWayDown", new Vector2(2f, 0.5f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Cristern1(附件)",
            new SceneLoader("D01Z05S01_DECO", "MIDDLEGROUND/{0}/{1}/sewers-spritesheet_3 (1)"),
            new ColliderModifer("OneWayDown", new Vector2(2f, 0.75f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Cristern2",
            new SceneLoader("D01Z05S01_DECO", "MIDDLEGROUND/{0}/{1}/sewers-spritesheet_0 (1)"),
            new ColliderModifer("Floor", new Vector2(2f, 0.75f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Jibrael's-Cave",
            new SceneLoader("D01Z06S01_DECO", "MIDDLEGROUND/{0}/{1}/{0}"),
            new ColliderModifer("Floor", new Vector2(64f, 1.625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-MercyDreams-Boss",
            new SceneLoader("D01Z04S18_DECO", "AfterPlayer/Floor/{0}"),
            new ColliderModifer("OneWayDown", new Vector2(72.5f, 1.875f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-MercyDreams-Stairs",
            new SceneLoader("D01Z04S01_DECO", "MIDDLEGROUND/{0}/Floor/{0}"),
            new ColliderModifer("Floor", new Vector2(2f, 0.5f), new Vector2(0f, 0.16f), -24.4f)),
        new LevelObject("platform-solid-MercyDreams-Stairs-1",
            new SceneLoader("D01Z04S01_DECO", "MIDDLEGROUND/{0}/Floor/mercy-dreams-spritesheet_0 (1)"),
            new ColliderModifer("Floor", new Vector2(2f, 1.1875f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-MercyDreams-Stairs-2",
            new SceneLoader("D01Z04S01_DECO", "MIDDLEGROUND/{0}/WoodenPlatforms/{0}"),
            new ColliderModifer("OneWayDown", new Vector2(2.1875f, 0.8125f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Santos",
            new SceneLoader("D01BZ07S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/jibrael-room-cave_0"),
            new ColliderModifer("Floor", new Vector2(6f, 1.625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Santos-1",
            new SceneLoader("D01BZ07S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/jibrael-room-cave_0"),
            new ColliderModifer("Floor", new Vector2(6f, 1.625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-SewerpuzzleReward",
            new SceneLoader("D01BZ05S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/pilgrims-hide-out-spritesheet_0"),
            new ColliderModifer("Floor", new Vector2(14.25f, 1.75f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Sheng-Rong",
            new SceneLoader("D01Z04S19_DECO", "MIDDLEGROUND/AfterPlayer/Floor/{0}"),
            new ColliderModifer("Floor", new Vector2(6f, 1.6875f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-TheHolyLand",
            new SceneLoader("D01Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_0 (4)"),
            new ColliderModifer("Floor", new Vector2(4f, 1.625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-TheHolyLand2",
            new SceneLoader("D01Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_2 (3)"),
            new ColliderModifer("Floor", new Vector2(2f, 1.625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-TheHolyLand3",
            new SceneLoader("D01Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_1"),
            new ColliderModifer("Floor", new Vector2(2f, 1.625f), new Vector2(0f, -0.25f))),
        new LevelObject("platform-solid-TheHolyLand4",
            new SceneLoader("D01Z01S02_DECO", "MIDDLEGROUND/{0}/Ruins/forest-spritesheet_51 (1)"),
            new ColliderModifer("OneWayDown", new Vector2(2.0625f, 1.0625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-Village",
            new SceneLoader("D01Z02S01_DECO", "MIDDLEGROUND/{0}/Floor/village-sprite-sheet_31"),
            new ColliderModifer("Floor", new Vector2(59.375f, 1.9375f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-aerbeiluo",
            new SceneLoader("D01Z02S02_DECO", "MIDDLEGROUND/{0}/Floor/village-inside-house-spritesheet_1 (5)"),
            new ColliderModifer("Floor", new Vector2(2f, 1.25f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-brotherhood-slope",
            new SceneLoader("D17Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/brotherhood-spritesheet_3"),
            new ColliderModifer("Floor", new Vector2(2.5f, 0.5f), new Vector2(0f, 0.22f), -28f)),
        new LevelObject("platform-solid-brotherhood1",
            new SceneLoader("D17Z01S04_DECO", "MIDDLEGROUND/AfterPlayer/Floor/brotherhood-spritesheet_0"),
            new ColliderModifer("Floor", new Vector2(2f, 1.125f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-brotherhood2",
            new SceneLoader("D17Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/brotherhood-spritesheet_41"),
            new ColliderModifer("OneWayDown", new Vector2(2f, 1.0625f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-brotherhood3",
            new SceneLoader("D17Z01S13_DECO", "MIDDLEGROUND/AfterPlayer/Floor/chapel-exterior-spritesheet_2"),
            new ColliderModifer("Floor", new Vector2(2.625f, 0.59375f), new Vector2(0f, -0.00312f))),
        new LevelObject("platform-solid-brotherhood4",
            new SceneLoader("D17Z01S13_DECO", "MIDDLEGROUND/AfterPlayer/Floor/chapel-exterior-spritesheet_4"),
            new ColliderModifer("Floor", new Vector2(2.125f, 0.53125f), new Vector2(0f, -0.03437f))),
        new LevelObject("platform-solid-brotherhood5",
            new SceneLoader("D17Z01S13_DECO", "MIDDLEGROUND/AfterPlayer/Floor/chapel-exterior-spritesheet_1"),
            new ColliderModifer("Floor", new Vector2(2.625f, 0.5625f), new Vector2(0f, -0.01875f))),
        new LevelObject("platform-solid-brotherhood6",
            new SceneLoader("D17Z01S15_DECO", "MIDDLEGROUND/AfterPlayer/Floor/mea-culpa-chapel-spritesheet_14"),
            new ColliderModifer("Floor", new Vector2(2f, 0.8125f), new Vector2(0f, 0.10625f))),
        new LevelObject("platform-solid-floor-in-teleport",
            new SceneLoader("D01Z02S06_DECO", "MIDDLEGROUND/{0}/Floor/teleport-spritesheet_0"),
            new ColliderModifer("Floor", new Vector2(2f, 0.60625f), new Vector2(0f, 0.02187f))),
        new LevelObject("platform-solid-ossuary",
            new SceneLoader("D01BZ06S01_DECO", "MIDDLEGROUND/AfterPlayer/Floor/ossuary-crypt_0"),
            new ColliderModifer("Floor", new Vector2(50f, 0.9375f), new Vector2(0f, 0.16875f))),
        new LevelObject("platform-solid-village-cavestone",
            new SceneLoader("D01Z02S04_DECO", "MIDDLEGROUND/{0}/Floor/cave-room-spritesheet_5"),
            new ColliderModifer("Floor", new Vector2(5.8125f, 4.125f), new Vector2(0f, -0.3f))),
        new LevelObject("platform-solid-village-woodenfloor",
            new SceneLoader("D01Z02S03_DECO", "MIDDLEGROUND/{0}/Floor/village-sprite-sheet_27"),
            new ColliderModifer("OneWayDown", new Vector2(1.6875f, 0.53125f), new Vector2(0f, -0.03437f))),
        new LevelObject("platform-solid-wasteLand-floor",
            new SceneLoader("D01Z03S01_DECO", "MIDDLEGROUND/{0}/Floor/churches-field-spritesheet-improved_0"),
            new ColliderModifer("Floor", new Vector2(4.0625f, 0.6875f), new Vector2(0f, 0.04375f))),
        new LevelObject("platform-solid-wasteLand-floor-1",
            new SceneLoader("D01Z03S01_DECO", "MIDDLEGROUND/{0}/Floor/churches-field-spritesheet-improved_1"),
            new ColliderModifer("Floor", new Vector2(4.0625f, 1.075f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-wasteLand-floor-inside-house",
            new SceneLoader("D01Z03S02_DECO", "MIDDLEGROUND/{1}/Floor/{32}"),
            new ColliderModifer("OneWayDown", new Vector2(2f, 0.825f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-wasteLand-floor-inside-house-1",
            new SceneLoader("D01Z03S02_DECO", "MIDDLEGROUND/{1}/Floor/{0}"),
            new ColliderModifer("OneWayDown", new Vector2(4f, 0.7625f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-wasteLand-floor2",
            new SceneLoader("D01Z03S01_DECO", "MIDDLEGROUND/{0}/Floor/churches-field-spritesheet-improved_0 (5)"),
            new ColliderModifer("Floor", new Vector2(4.0625f, 1.075f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-wasteLand-floor3",
            new SceneLoader("D01Z03S05_DECO", "MIDDLEGROUND/{1}/Floor/churches-field-spritesheet-improved_21 (8)"),
            new ColliderModifer("Floor", new Vector2(4.0625f, 0.7625f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-wasteLand-floor4",
            new SceneLoader("D01Z03S05_DECO", "MIDDLEGROUND/{1}/Floor/churches-field-spritesheet-improved_32 (6)"),
            new ColliderModifer("OneWayDown", new Vector2(2.0625f, 0.7625f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-wasteLand-trunkfloor",
            new SceneLoader("D01Z03S01_LOGIC", "LOGIC/{0}/GEO_Block_Actuable_Bridge(128x32)/{1}/{0}"),
            new ColliderModifer("Floor", new Vector2(1.625f, 4.56081f), new Vector2(0.52f, 1.5179f))),
        new LevelObject("platform-solid-水银提交处",
            new SceneLoader("D01Z05S27_DECO", "MIDDLEGROUND/{0}/{1}/{1}"),
            new ColliderModifer("Floor", new Vector2(2f, 1.6375f), new Vector2(0f, -0.15f))),
        new LevelObject("platform-solid-电梯井",
            new SceneLoader("D01Z05S25_DECO", "MIDDLEGROUND/{0}/{1}/tree-metal-tower-spritesheet_0 (1)"),
            new ColliderModifer("Floor", new Vector2(2.0625f, 0.60625f), new Vector2(0f, -0.13438f))),
        new LevelObject("platform-Rooftop-大电梯",
            new SceneLoader("D06Z01S01_LOGIC", "LOGIC/ACT_BridgeElevator"),
            new ColliderModifer("Floor", new Vector2(12f, 6f), new Vector2(2f, -3f))),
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
}
