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
            new NoModifier("shelf03")),
        #endregion Shelf

        #region Doors
        new LevelObject("Door-stone",
            new SceneLoader("D01BZ09S01_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Doors"),
            new DoorObjectModifier("Door-stone",
                new[]
                {
                    new Rect(-405.375f, -41.3125f, 1.1875f, 1.375f)
                },
                "pilgrims-hide-out-spritesheet_1@-404.8125,-43.25",
                "pilgrims-hide-out-spritesheet_3@-404.25,-42.8125")),
        new LevelObject("Door-brotherhood",
            new SceneLoader("D01Z01S07_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Doors"),
            new DoorObjectModifier("Door-brotherhood",
                new Rect[0],
                new[]
                {
                    new[]
                    {
                        new Vector2(-808.5f, 7.75f),
                        new Vector2(-798.1875f, 7.75f),
                        new Vector2(-798.1875f, 9.1875f),
                        new Vector2(-801.1875f, 9.1875f),
                        new Vector2(-804.5f, 11.4375f),
                        new Vector2(-808.5f, 11.4375f)
                    }
                },
                "brotherhood-entrance-spritesheet_1@-807.28125,14.75",
                "brotherhood-entrance-spritesheet_0@-803.8125,13.09375")),
        new LevelObject("Door-aerbeiluo",
            new SceneLoader("D01Z02S01_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Doors"),
            new DoorObjectModifier("Door-aerbeiluo",
                new[]
                {
                    new Rect(-492.71875f, 14.25f, 5.34375f, 1.5625f)
                },
                "village-sprite-sheet_19@-491.90625,10.875",
                "village-sprite-sheet_18@-491.96875,12.65625",
                "village-sprite-sheet_17@-491.3125,12.71875",
                "village-sprite-sheet_17 (1)@-488.6875,12.71875")),
        new LevelObject("Door-inner-aerbeiluo",
            new SceneLoader("D01Z02S02_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Doors"),
            new DoorObjectModifier("Door-inner-aerbeiluo",
                new[]
                {
                    new Rect(-490.284f, 13.0625f, 1.375f, 2.5f)
                },
                "village-inside-house-spritesheet_12@-489.59375,12.375",
                "village-inside-house-spritesheet_13@-486.78125,11.1875")),
        new LevelObject("Door-wallhole",
            new SceneLoader("D01Z02S02_DECO", "MIDDLEGROUND/AfterPlayer/WallHole"),
            new DoorObjectModifier("Door-wallhole",
                new[]
                {
                    new Rect(-471.123f, -3f, 1.625f, 1.814f)
                },
                "village-inside-house-spritesheet_29@-470.1875,-4.21875",
                "village-inside-house-spritesheet_30@-470.3125,-3.78125")),
        new LevelObject("Door-aerbeiluo2",
            new SceneLoader("D01Z02S03_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Doors"),
            new DoorObjectModifier("Door-aerbeiluo2",
                new[]
                {
                    new Rect(-472.5938f, 20.85f, 5.3126f, 1.4f)
                },
                "village-sprite-sheet_28@-468.6875,19.375",
                "village-sprite-sheet_28 (1)@-471.28125,19.375",
                "village-sprite-sheet_18@-468.03125,19.5")),
        new LevelObject("Door-地下",
            new SceneLoader("D01Z02S03_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/Doors"),
            new DoorObjectModifier("Door-地下",
                new[]
                {
                    new Rect(-472.5938f, 13.2f, 5.3126f, 1.1125f)
                },
                "village-sprite-sheet_17@-468.6875,11.21875",
                "village-sprite-sheet_17 (1)@-471.28125,11.21875",
                "village-sprite-sheet_18@-468.03125,11.59375",
                "village-sprite-sheet_19@-468.03125,9.8125")),
        #endregion Doors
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
