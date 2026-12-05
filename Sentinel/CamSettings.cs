using System;
using BepInEx.Configuration;
using UnityEngine;

namespace Sentinel;

public sealed class CamSettings
{
    public const float FovMin = 30f;

    public const float FovMax = 130f;

    public const float FovDefault = 90f;

    public const float SmoothDefault = 0.3f;

    public const float DistanceDefault = 1.6f;

    private static readonly string[] stringArray;

    public readonly ConfigEntry<int> Button;

    public readonly ConfigEntry<float> Distance;

    public readonly ConfigEntry<bool> DoublePress;

    public readonly ConfigEntry<float> Fov;

    public readonly ConfigEntry<bool> HeadLock;

    public readonly ConfigEntry<bool> KeepView;

    public readonly ConfigEntry<int> Mode;

    public readonly ConfigEntry<bool> ShowInShots;

    public readonly ConfigEntry<float> Smooth;

    public readonly ConfigEntry<int> Timer;

    public readonly ConfigEntry<int> VideoFps;

    public readonly ConfigEntry<int> VideoHeight;

    static CamSettings()
    {
        string[] array = new string[4];
        array[0]    = "X";
        array[1]    = "Y";
        array[2]    = "A";
        array[3]    = "B";
        stringArray = array;
    }

    public CamSettings(ConfigFile inputConfig, string inputText = "camera_mod")
    {
        Button      = inputConfig.Bind(inputText, "button",                  1,     CreateConfigDescription("Controller button that brings the camera out or puts it away: 0 X, 1 Y, 2 A, 3 B", new AcceptableValueRange<int>(0, 3), Array.Empty<object>()));
        DoublePress = inputConfig.Bind(inputText, "double_press",            true,  "Press the button twice to bring the camera out (off: once)");
        Mode        = inputConfig.Bind(inputText, "mode",                    0,     "0 first person, 1 selfie, 2 third person");
        Distance    = inputConfig.Bind(inputText, "third_person_distance",   1.6f,  CreateConfigDescription("How far behind you the third person camera sits, in metres", new AcceptableValueRange<float>(0.8f, 3f), Array.Empty<object>()));
        HeadLock    = inputConfig.Bind(inputText, "head_lock",               false, "Roll lock: the camera stays level when you tilt your head sideways");
        Fov         = inputConfig.Bind(inputText, "fov",                     90f,   CreateConfigDescription("Camera field of view in degrees",                                    new AcceptableValueRange<float>(30f, 130f), Array.Empty<object>()));
        Smooth      = inputConfig.Bind(inputText, "smoothing",               0.3f,  CreateConfigDescription("0 instant, 1 very smooth",                                           new AcceptableValueRange<float>(0f,  1f),   Array.Empty<object>()));
        Timer       = inputConfig.Bind(inputText, "picture_timer",           3,     CreateConfigDescription("Seconds to count down before SNAP takes the picture (0 = no timer)", new AcceptableValueRange<int>(0, 10),       Array.Empty<object>()));
        VideoHeight = inputConfig.Bind(inputText, "video_height",            1080,  CreateConfigDescription("Video size: 720 or 1080",                                            new AcceptableValueList<int>(720, 1080),    Array.Empty<object>()));
        VideoFps    = inputConfig.Bind(inputText, "video_fps",               30,    CreateConfigDescription("Video frames per second: 30 or 60",                                  new AcceptableValueList<int>(30,  60),      Array.Empty<object>()));
        ShowInShots = inputConfig.Bind(inputText, "show_camera_in_shots",    true,  "Show the camera tablet in your pictures, videos and on the monitor when it's in view");
        KeepView    = inputConfig.Bind(inputText, "keep_view_when_put_away", true,  "Keep the camera's view (and any recording) going after you put the camera away (off: the monitor goes back to the game's own view)");
    }

    public string ButtonName => stringArray[Mathf.Clamp(Button.Value, 0, stringArray.Length - 1)];

    public void Reset()
    {
        Mode.Value     = 0;
        HeadLock.Value = false;
        Fov.Value      = 90f;
        Smooth.Value   = 0.3f;
    }

    private static ConfigDescription CreateConfigDescription(string inputText, AcceptableValueBase inputAcceptableValueBase, object[] inputObjectArray) => new(inputText, inputAcceptableValueBase, inputObjectArray);
}