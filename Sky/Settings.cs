using System;
using BepInEx.Configuration;
using UnityEngine;

namespace Sky;

public sealed class Settings
{

    public readonly ConfigEntry<float>  Brightness;
    public readonly ConfigEntry<string> Choice;

    public readonly ConfigEntry<bool> Clouds;

    public readonly ConfigEntry<float> Hue;

    public readonly ConfigEntry<KeyCode> Key;

    public readonly ConfigEntry<bool> TintFog;

    public Settings(ConfigFile inputConfig)
    {
        Key        = inputConfig.Bind("Menu", "Key",            KeyCode.F8, "The key on your keyboard that opens and closes the sky menu (on the game window on your monitor)");
        Choice     = inputConfig.Bind("Sky",  "Sky",            "Game sky", "The sky you picked (a preset's name, \"Your colour\", or a picture's file name)");
        Clouds     = inputConfig.Bind("Sky",  "Clouds",         true,       "A colour sky keeps the game's clouds, moon and stars (the game's own sky, recoloured)");
        TintFog    = inputConfig.Bind("Sky",  "TintFog",        true,       "Tint the haze in the distance to match the sky");
        Hue        = inputConfig.Bind("Sky",  "YourHue",        0.9f,       CreateConfigDescription("Your colour: its hue (0 to 1, round the rainbow)", new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
        Brightness = inputConfig.Bind("Sky",  "YourBrightness", 0.6f,       CreateConfigDescription("Your colour: how light it is (0 dark to 1 light)", new AcceptableValueRange<float>(0f, 1f), Array.Empty<object>()));
    }

    public Color YourColour => Color.HSVToRGB(Mathf.Repeat(Hue.Value, 1f), Mathf.Lerp(0.85f, 0.45f, Brightness.Value), Mathf.Lerp(0.25f, 1f, Brightness.Value));

    private static ConfigDescription CreateConfigDescription(string inputText, AcceptableValueBase inputAcceptableValueBase, object[] inputObjectArray) => new(inputText, inputAcceptableValueBase, inputObjectArray);
}