using System;
using System.Runtime.CompilerServices;
using BepInEx.Configuration;
using UnityEngine;

namespace Training;

public sealed class Settings
{
    public const int Route = 0;

    public const int Laps = 1;

    public const int Stopwatch = 2;

    public const int SeeThrough = 0;

    public const int Solid = 1;

    public const int Hands = 2;

    public const int ClearAll = 0;

    public const int Rush = 1;

    public const int Endless = 2;

    public const int Reaction = 3;

    public const int AroundYou = 0;

    public const int OwnLayout = 1;

    public const int TreeRouteLayout = 2;

    public const int WholeMap = 3;

    public const int Chased = 0;

    public const int Chasing = 1;

    public const int QuickOff = 0;

    public const int QuickStick = 1;

    public const int QuickA = 2;

    public const int QuickB = 3;

    public const int BeatOff = 50;

    public static readonly float[] RingSizes;

    public static readonly float[] TargetSizes;

    public static readonly float[] TargetAreas;

    public static readonly int[] RandomRings;

    public static readonly int[] RandomHoops;

    public static readonly float[] RandomReach;

    public static readonly float[] WatchTilts;

    public static readonly float[] TagRounds;

    public readonly ConfigEntry<int> Against;

    public readonly ConfigEntry<int> Button;

    public readonly ConfigEntry<bool> DoublePress;

    public readonly ConfigEntry<float> GhostSpeed;

    public readonly ConfigEntry<bool> GuideLine;

    public readonly ConfigEntry<bool> HandTaps;

    public readonly ConfigEntry<bool> Hoops;

    public readonly ConfigEntry<int> HoopSize;

    public readonly ConfigEntry<bool> JumpMeter;

    public readonly ConfigEntry<bool> Lava;

    public readonly ConfigEntry<int> Look;

    public readonly ConfigEntry<int> Mode;

    public readonly ConfigEntry<int> QuickButton;

    public readonly ConfigEntry<bool> QuickReturnEnabled;

    public readonly ConfigEntry<bool> Race;

    public readonly ConfigEntry<int> RingSize;

    public readonly ConfigEntry<int> RouteSize;

    public readonly ConfigEntry<int> Slot;

    public readonly ConfigEntry<bool> Sounds;

    public readonly ConfigEntry<int> Splits;

    public readonly ConfigEntry<int> SwingBpm;

    public readonly ConfigEntry<int> TagBots;

    public readonly ConfigEntry<bool> TagMoves;

    public readonly ConfigEntry<int> TagRole;

    public readonly ConfigEntry<int> TagRound;

    public readonly ConfigEntry<int> TagSkill;

    public readonly ConfigEntry<bool> TagWarn;

    public readonly ConfigEntry<int> TargetArea;

    public readonly ConfigEntry<bool> TargetChain;

    public readonly ConfigEntry<int> TargetCount;

    public readonly ConfigEntry<int> TargetLayout;

    public readonly ConfigEntry<int> TargetMode;

    public readonly ConfigEntry<bool> TargetMoving;

    public readonly ConfigEntry<int> TargetSize;

    public readonly ConfigEntry<bool> Trail;

    public readonly ConfigEntry<int> TreeRoutePick;

    public readonly ConfigEntry<int> Units;

    public readonly ConfigEntry<int> WallKind;

    public readonly ConfigEntry<int> WatchFace;

    public readonly ConfigEntry<bool> Wrist;

    static Settings()
    {
        float[] array = new float[3];
        array     = new[] { 0.800000012f, 1.20000005f, 1.79999995f, };
        RingSizes = array;
        float[] array2 = new float[3];
        array2      = new[] { 0.129999995f, 0.200000003f, 0.300000012f, };
        TargetSizes = array2;
        float[] array3 = new float[3];
        array3      = new[] { 6f, 12f, 20f, };
        TargetAreas = array3;
        int[] array4 = new int[3];
        array4      = new[] { 3, 5, 8, };
        RandomRings = array4;
        int[] array5 = new int[3];
        array5      = new[] { 4, 6, 10, };
        RandomHoops = array5;
        float[] array6 = new float[3];
        array6      = new[] { 25f, 45f, 150f, };
        RandomReach = array6;
        float[] array7 = new float[4];
        array7     = new[] { 0f, 35f, 70f, 180f, };
        WatchTilts = array7;
        float[] array8 = new float[3];
        array8    = new[] { 30f, 60f, 120f, };
        TagRounds = array8;
    }

    public Settings(ConfigFile inputConfig)
    {
        Button             = inputConfig.Bind("Menu",    "Button",             3,     CreateConfigDescription("Button that opens the menu: 0 X, 1 Y, 2 A, 3 B", new AcceptableValueRange<int>(0, 3), Array.Empty<object>()));
        DoublePress        = inputConfig.Bind("Menu",    "PressTwice",         false, "Press the button twice to open or close the menu");
        Mode               = inputConfig.Bind("Timer",   "Mode",               0,     CreateConfigDescription("0 route, 1 laps, 2 stopwatch",                                          new AcceptableValueRange<int>(0, 2), Array.Empty<object>()));
        Slot               = inputConfig.Bind("Timer",   "Route",              0,     CreateConfigDescription("Which saved route is in use (0-2)",                                     new AcceptableValueRange<int>(0, 2), Array.Empty<object>()));
        Splits             = inputConfig.Bind("Timer",   "Splits",             1,     CreateConfigDescription("Checkpoint times: 0 off, 1 against your best, 2 against your last run", new AcceptableValueRange<int>(0, 2), Array.Empty<object>()));
        RingSize           = inputConfig.Bind("Timer",   "RingSize",           1,     CreateConfigDescription("0 small, 1 normal, 2 big",                                              new AcceptableValueRange<int>(0, 2), Array.Empty<object>()));
        Race               = inputConfig.Bind("Ghost",   "Race",               false, "Race a ghost of a past run");
        Against            = inputConfig.Bind("Ghost",   "Against",            0,     CreateConfigDescription("0 your best run, 1 your last run",     new AcceptableValueRange<int>(0, 1),         Array.Empty<object>()));
        Look               = inputConfig.Bind("Ghost",   "Look",               0,     CreateConfigDescription("0 see-through, 1 solid, 2 hands only", new AcceptableValueRange<int>(0, 2),         Array.Empty<object>()));
        GhostSpeed         = inputConfig.Bind("Ghost",   "Speed",              1f,    CreateConfigDescription("Playback speed of the ghost",          new AcceptableValueRange<float>(0.5f, 1.5f), Array.Empty<object>()));
        Trail              = inputConfig.Bind("Ghost",   "Trail",              true,  "Draw a line along the ghost's route");
        Wrist              = inputConfig.Bind("Display", "Wrist",              true,  "Show the time, your speed and the training clock on a watch on your left wrist");
        GuideLine          = inputConfig.Bind("Display", "GuideLine",          true,  "Arrows of light from you to the next target, ring or hoop");
        WatchFace          = inputConfig.Bind("Display", "WatchFace",          1,     CreateConfigDescription("Where the watch screen faces: 0 back of the wrist, 1 tilted towards you, 2 thumb side, 3 inside of the wrist", new AcceptableValueRange<int>(0, 3), Array.Empty<object>()));
        Units              = inputConfig.Bind("Display", "Units",              0,     CreateConfigDescription("0 m/s, 1 km/h, 2 mph",                                                                                         new AcceptableValueRange<int>(0, 2), Array.Empty<object>()));
        Sounds             = inputConfig.Bind("Display", "Sounds",             true,  "Beeps for start, checkpoints and finish");
        TargetMode         = inputConfig.Bind("Targets", "Mode",               0,     CreateConfigDescription("0 clear all, 1 60 s rush, 2 endless, 3 reaction",                                                          new AcceptableValueRange<int>(0, 3),  Array.Empty<object>()));
        TargetLayout       = inputConfig.Bind("Targets", "Layout",             0,     CreateConfigDescription("0 random spots around you, 1 the ones you placed, 2 a tree route",                                         new AcceptableValueRange<int>(0, 2),  Array.Empty<object>()));
        TreeRoutePick      = inputConfig.Bind("Targets", "TreeRoute",          0,     CreateConfigDescription("Which tree route: 0 tree house tour, 1 west side, 2 long jumps, 3 big gaps, 4 canopy run, 5 tallest tree", new AcceptableValueRange<int>(0, 5),  Array.Empty<object>()));
        TargetCount        = inputConfig.Bind("Targets", "Count",              10,    CreateConfigDescription("How many targets in Clear all",                                                                            new AcceptableValueRange<int>(3, 30), Array.Empty<object>()));
        TargetSize         = inputConfig.Bind("Targets", "Size",               1,     CreateConfigDescription("0 small, 1 normal, 2 big",                                                                                 new AcceptableValueRange<int>(0, 2),  Array.Empty<object>()));
        TargetArea         = inputConfig.Bind("Targets", "Area",               1,     CreateConfigDescription("How far away they can appear: 0 close, 1 medium, 2 far, 3 the whole map",                                  new AcceptableValueRange<int>(0, 3),  Array.Empty<object>()));
        TargetMoving       = inputConfig.Bind("Targets", "Moving",             false, "Targets drift back and forth");
        TargetChain        = inputConfig.Bind("Targets", "OneAtATime",         false, "Clear all: the next target only appears after you break one");
        TagRole            = inputConfig.Bind("TagBot",  "Role",               0,     CreateConfigDescription("0 the bots chase you, 1 you chase the bots",                                        new AcceptableValueRange<int>(0, 1), Array.Empty<object>()));
        TagSkill           = inputConfig.Bind("TagBot",  "Skill",              1,     CreateConfigDescription("0 easy, 1 normal, 2 hard, 3 pro",                                                   new AcceptableValueRange<int>(0, 3), Array.Empty<object>()));
        TagBots            = inputConfig.Bind("TagBot",  "Bots",               1,     CreateConfigDescription("How many bots at once",                                                             new AcceptableValueRange<int>(1, 4), Array.Empty<object>()));
        TagRound           = inputConfig.Bind("TagBot",  "Round",              1,     CreateConfigDescription("Round length: 0 30 s, 1 60 s, 2 2 min, 3 no end (they keep coming until you stop)", new AcceptableValueRange<int>(0, 3), Array.Empty<object>()));
        TagMoves           = inputConfig.Bind("TagBot",  "YourMoves",          false, "Bots copy the arm swings from your saved runs (off: each bot runs in its own style)");
        TagWarn            = inputConfig.Bind("TagBot",  "CloseWarning",       true,  "Your controllers buzz when a chasing bot gets close");
        QuickReturnEnabled = inputConfig.Bind("Drills",  "QuickReturnEnabled", false, "Explicitly enable the optional return-to-save-spot shortcut");
        QuickButton        = inputConfig.Bind("Drills",  "QuickButton",        0,     CreateConfigDescription("Go back to your save spot with: 0 off, 1 right stick click, 2 A twice, 3 B twice (hold it 1 s to save a new spot)", new AcceptableValueRange<int>(0, 3), Array.Empty<object>()));
        Lava               = inputConfig.Bind("Drills",  "FloorIsLava",        false, "Touching anything below the lava line sends you back to your save spot");
        Hoops              = inputConfig.Bind("Drills",  "HoopCourse",         false, "Show the hoops you placed and time flying through them in order");
        JumpMeter          = inputConfig.Bind("Drills",  "JumpMeter",          false, "Distance, height and air time after each jump");
        HandTaps           = inputConfig.Bind("Drills",  "HandTaps",           false, "A dot where each hand hits, fading after a few seconds");
        RouteSize          = inputConfig.Bind("Timer",   "RandomRoute",        0,     CreateConfigDescription("Random route: 0 short (3 checkpoints within 25 m), 1 medium (5 within 45 m), 2 the whole map (8)",  new AcceptableValueRange<int>(0,  2),   Array.Empty<object>()));
        HoopSize           = inputConfig.Bind("Drills",  "RandomHoops",        0,     CreateConfigDescription("Random hoop course: 0 short (4 hoops within 25 m), 1 medium (6 within 45 m), 2 the whole map (10)", new AcceptableValueRange<int>(0,  2),   Array.Empty<object>()));
        SwingBpm           = inputConfig.Bind("Drills",  "SwingBeat",          50,    CreateConfigDescription("Beats per minute for the swing beat (50 = off)",                                                    new AcceptableValueRange<int>(50, 200), Array.Empty<object>()));
        WallKind           = inputConfig.Bind("Moves",   "WallTrainer",        0,     CreateConfigDescription("Wall trainer: 0 vertical, 1 Lucio, 2 slip slap",                                                    new AcceptableValueRange<int>(0,  2),   Array.Empty<object>()));
    }

    public int QuickReturnMode
    {
        get
        {
            if (!QuickReturnEnabled.Value)
            {
                return 0;
            }

            return QuickButton.Value;
        }
    }

    public float TagRoundSeconds => TagRounds[Mathf.Clamp(TagRound.Value, 0, TagRounds.Length - 1)];

    public bool TagEndless => TagRound.Value >= TagRounds.Length;

    public float RingRadius => RingSizes[Mathf.Clamp(RingSize.Value, 0, RingSizes.Length - 1)];

    public float TargetRadius => TargetSizes[Mathf.Clamp(TargetSize.Value, 0, TargetSizes.Length - 1)];

    public float TargetReach => TargetAreas[Mathf.Clamp(TargetArea.Value, 0, TargetAreas.Length - 1)];

    public bool TargetsWholeMap => TargetArea.Value == 3;

    public string ButtonName => Button.Value switch
                                {
                                        1     => "Y",
                                        2     => "A",
                                        3     => "B",
                                        var _ => "X",
                                };

    public string Speed(float metresPerSecond) =>
            Units.Value switch
            {
                    2     => BuildSettingsText((metresPerSecond * 2.237f).ToString("0"), " mph"),
                    1     => BuildSettingsText((metresPerSecond * 3.6f).ToString("0"),   " km/h"),
                    var _ => BuildSettingsText(metresPerSecond.ToString("0.0"),          " m/s"),
            };

    private static ConfigDescription CreateConfigDescription(string inputText, AcceptableValueBase inputAcceptableValueBase, object[] inputObjectArray) => new(inputText, inputAcceptableValueBase, inputObjectArray);

    private static string BuildSettingsText(string inputText, string inputText2) => inputText + inputText2;

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);
}