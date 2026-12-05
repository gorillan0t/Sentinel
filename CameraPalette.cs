using Sentinel;
using UnityEngine;

internal static class CameraPalette
{
    private static Color themeColor = Color.clear;

    static CameraPalette() { }

    public static int SelectedIndex { get; private set; }

    public static Color GetMain => Theme.Main;

    public static Color GetSoft => Theme.Soft;

    public static string GetName
    {
        get
        {
            if (Manifest.Has("custom_theme") && !(GetFloat("zx_theme_h", -1f) < 0f))
            {
                return "CUSTOM";
            }

            return Theme.Name(Cfg.Theme != null ? Cfg.Theme.Value : 0);
        }
    }

    public static Texture2D GetMenuIcon
    {
        get
        {
            Theme.Load();

            return Theme.MenuIcon;
        }
    }

    public static void SetMain()
    {
        if (!(Theme.Main == themeColor))
        {
            themeColor = Theme.Main;
            SelectedIndex++;
        }
    }

    public static void SetClickSound() => Theme.ClickSound();

    public static void SetHoverSound() => Theme.HoverSound();

    public static void OpenSound() => Theme.OpenSound();

    public static void CloseSound() => Theme.CloseSound();

    private static float GetFloat(string inputText, float inputValue) => PlayerPrefs.GetFloat(inputText, inputValue);
}