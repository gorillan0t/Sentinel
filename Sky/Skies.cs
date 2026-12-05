using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Sky;

public sealed class Skies
{
    public const string GameSky = "Game sky";

    public const string YourColour = "Your colour";

    private const int selectedIndex = 1024;

    private const int selectedIndex2 = 1024;

    private const int selectedIndex3 = 512;

    private static readonly (string Name, Color Top, Color Horizon, bool Stars)[] stringNameColorTopColorHorizonBoolStarsArray;

    private readonly Dictionary<Texture, Texture2D> entriesByKey = new();

    private readonly List<Choice> items = new();

    private Choice choice;

    private Color themeColor;

    static Skies()
    {
        (string, Color, Color, bool)[] array = new (string, Color, Color, bool)[8];
        array[0]                                     = ("Pink", new Color(1f,             0.45f, 0.75f), new Color(1f,    0.8f,  0.9f), false);
        array[1]                                     = ("Blue", new Color(0.12f,          0.38f, 0.95f), new Color(0.6f,  0.82f, 1f), false);
        array[2]                                     = ("Midnight blue", new Color(0.01f, 0.02f, 0.09f), new Color(0.07f, 0.11f, 0.3f), true);
        array[3]                                     = ("Sunset", new Color(0.3f,         0.16f, 0.5f), new Color(1f,     0.55f, 0.25f), false);
        array[4]                                     = ("Purple", new Color(0.28f,        0.08f, 0.5f), new Color(0.78f,  0.5f,  0.98f), false);
        array[5]                                     = ("Mint", new Color(0.2f,           0.75f, 0.62f), new Color(0.78f, 1f,    0.9f), false);
        array[6]                                     = ("Red", new Color(0.45f,           0.02f, 0.04f), new Color(1f,    0.35f, 0.25f), false);
        array[7]                                     = ("Space", new Color(0f,            0f,    0f), new Color(0.03f,    0.03f, 0.06f), true);
        stringNameColorTopColorHorizonBoolStarsArray = array;
    }

    public Skies()
    {
        items.Add(new Choice
        {
                Name = "Game sky",
                Game = true,
        });

        (string, Color, Color, bool)[] field = stringNameColorTopColorHorizonBoolStarsArray;
        for (int i = 0; i < field.Length; i++)
        {
            (string, Color, Color, bool) tuple = field[i];
            items.Add(new Choice
            {
                    Name    = tuple.Item1,
                    Top     = tuple.Item2,
                    Horizon = tuple.Item3,
                    Stars   = tuple.Item4,
                    Haze    = tuple.Item3,
            });
        }

        items.Add(new Choice
        {
                Name  = "Your colour",
                Yours = true,
        });
    }

    public IReadOnlyList<Choice> All => items;

    public Choice Find(string name)
    {
        foreach (Choice item in items)
        {
            if (GetEquals(item.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }

        return null;
    }

    public void Rescan(string folder)
    {
        List<string> list = new();
        try
        {
            if (GetExists(folder))
            {
                string[] array = GetFiles(folder);
                foreach (string text in array)
                {
                    string capturedDisplayText = GetToLowerInvariant(GetExtension(text));
                    if (AreEqual(capturedDisplayText, ".png") || AreEqual(capturedDisplayText, ".jpg") || AreEqual(capturedDisplayText, ".jpeg"))
                    {
                        list.Add(text);
                    }
                }
            }
        }
        catch (Exception exception2)
        {
            LogWarning(BuildSkiesText("Sky: couldn't look in the pictures folder: ", GetMessage(exception2)));
        }

        list.Sort(GetOrdinalIgnoreCase());
        for (int num = items.Count - 1; num >= 0; num--)
        {
            if (items[num].Picture && !GetIsNullOrEmpty(items[num].File) && !list.Contains(items[num].File))
            {
                SetDome(items[num]);
                items.RemoveAt(num);
            }
        }

        foreach (string pictureFile in list)
        {
            if (!items.Exists(inputChoice => inputChoice.Picture && SkiesCallbackState2.AreEqual(inputChoice.File, pictureFile)))
            {
                items.Add(new Choice
                {
                        Name    = GetFileNameWithoutExtension(pictureFile),
                        Picture = true,
                        File    = pictureFile,
                });
            }
        }
    }

    private static void SetDome(Choice inputChoice)
    {
        Texture2D[] array = new Texture2D[3] { inputChoice.Dome, inputChoice.Wide, inputChoice.texture, };
        foreach (Texture2D capturedTexture in array)
        {
            if (AreDifferent(capturedTexture, null))
            {
                Destroy(capturedTexture);
            }
        }

        inputChoice.Dome = inputChoice.Wide = inputChoice.texture = null;
    }

    public Choice AddPicture(string name, Texture2D texture)
    {
        Choice choice = new()
        {
                Name    = name,
                Picture = true,
                File    = "",
                texture = texture,
        };

        items.Add(choice);

        return choice;
    }

    public Choice AddRaw(string name, Texture2D dome, Texture2D wide)
    {
        Choice choice = new()
        {
                Name    = name,
                Picture = true,
                File    = "",
                Dome    = dome,
                Wide    = wide,
                Haze    = Color.gray,
        };

        items.Add(choice);

        return choice;
    }

    public bool IsOurs(Texture t)
    {
        if (AreEqual2(t, null))
        {
            return false;
        }

        foreach (Choice item in items)
        {
            if (AreEqual2(t, item.Dome) || AreEqual2(t, item.Wide))
            {
                return true;
            }
        }

        return entriesByKey.ContainsValue((Texture2D)(t is Texture2D ? t : null));
    }

    public bool Make(Choice c, Settings s)
    {
        if (c != null && !c.Game)
        {
            if (c.Yours)
            {
                Color yourColour = s.YourColour;
                if (AreDifferent(c.Dome, null) && c.themeColor == yourColour)
                {
                    return true;
                }

                SetDome(c);
                float num  = default;
                float num2 = default;
                float num3 = default;
                Color.RGBToHSV(yourColour, out num, out num2, out num3);
                c.Top        = Color.HSVToRGB(num, Mathf.Min(1f, num2 * 1.15f), num3 * 0.75f);
                c.Horizon    = Color.Lerp(yourColour, Color.white, 0.45f);
                c.Stars      = num3 < 0.35f;
                c.Haze       = c.Horizon;
                c.themeColor = yourColour;
            }

            if (!AreDifferent(c.Dome, null) || !AreDifferent(c.Wide, null))
            {
                if (c.Picture)
                {
                    if (AreEqual2(c.texture, null))
                    {
                        try
                        {
                            Texture2D val = CreateTexture2D(2, 2, (TextureFormat)4, false);
                            SetName(val, BuildSkiesText("Sky picture ", c.Name));
                            Texture2D val2 = val;
                            if (!LoadImage(val2, ReadAllBytes(c.File)))
                            {
                                Destroy(val2);

                                return false;
                            }

                            c.texture = val2;
                        }
                        catch (Exception exception)
                        {
                            LogWarning(BuildSkiesText2("Sky: couldn't read ", c.File, ": ", GetMessage(exception)));

                            return false;
                        }
                    }

                    c.Wide = GetValue5f(c.texture);
                    c.Dome = GetValue5f2(c.texture);
                    c.Haze = GetBlack(c.Wide);

                    return true;
                }

                int seed = GetHashCode(c.Name);
                c.Wide = Wide(c.Top, c.Horizon, c.Stars, seed);
                c.Dome = Dome(c.Top, c.Horizon, c.Stars, seed);

                return true;
            }

            return true;
        }

        return false;
    }

    public static Texture2D For(Choice c, Texture game)
    {
        if (AreDifferent(game, null) && GetWidth(game) == GetHeight(game))
        {
            return c.Dome;
        }

        return c.Wide;
    }

    public void ForgetYourColour()
    {
        Choice choice = Find("Your colour");
        if (choice != null)
        {
            SetDome(choice);
        }

        ClearState();
    }

    private static Color Lerp(Color inputColor, Color inputColor2, float inputValue)
    {
        Color result = inputValue >= 0f ? Color.Lerp(inputColor2, inputColor, Mathf.Pow(Mathf.Clamp01(inputValue), 0.7f)) : Color.Lerp(inputColor2, inputColor2 * 0.82f, Mathf.Clamp01((0f - inputValue) * 2f));
        result.a = 1f;

        return result;
    }

    public static Texture2D Wide(Color top, Color horizon, bool stars, int seed)
    {
        Texture2D val = CreateTexture2D(1024, 512, (TextureFormat)4, true);
        SetName(val, "Sky colour");
        Texture2D val2  = val;
        Color32[] array = new Color32[524288];
        for (int i = 0; i < 512; i++)
        {
            Color32 val3 = Lerp(top, horizon, ((i + 0.5f) / 512f - 0.5f) * 2f);
            for (int j = 0; j < 1024; j++)
            {
                array[i * 1024 + j] = val3;
            }
        }

        if (stars)
        {
            Lerp2(array, 1024, 512, seed, (inputValue, inputValue2) => (X: (int)(inputValue * 1024f), Y: (int)((0.5f + 0.5f * inputValue2) * 512f)));
        }

        SetPixels32(val2, array);
        Apply(val2, true);
        UpdateSkiesState(val2, true);

        return val2;
    }

    public static Texture2D Dome(Color top, Color horizon, bool stars, int seed)
    {
        Texture2D val = CreateTexture2D(1024, 1024, (TextureFormat)4, true);
        SetName(val, "Sky colour");
        Texture2D val2  = val;
        Color32[] array = new Color32[1048576];
        for (int i = 0; i < 1024; i++)
        {
            for (int j = 0; j < 1024; j++)
            {
                float num                 = (j + 0.5f) / 1024f * 2f - 1f;
                float num2                = (i + 0.5f) / 1024f * 2f - 1f;
                float num3                = Mathf.Sqrt(num * num + num2 * num2);
                float capturedElapsedTime = num3 >= 1f ? 0f : Mathf.Acos(num3) / (MathF.PI / 2f);
                array[i * 1024 + j] = Lerp(top, horizon, capturedElapsedTime);
            }
        }

        if (stars)
        {
            Lerp2(array, 1024, 1024, seed, (inputValue, inputValue2) =>
                                           {
                                               float num4 = Mathf.Cos(inputValue2 * MathF.PI * 0.5f);
                                               float num5 = inputValue * MathF.PI * 2f;

                                               return (X: (int)((0.5f + 0.5f * num4 * Mathf.Cos(num5)) * 1024f), Y: (int)((0.5f + 0.5f * num4 * Mathf.Sin(num5)) * 1024f));
                                           });
        }

        SetPixels32(val2, array);
        Apply(val2, true);
        UpdateSkiesState(val2, false);

        return val2;
    }

    private static void Lerp2(Color32[] inputColor32Array, int inputIndex, int inputIndex2, int inputIndex3, Func<float, float, (int X, int Y)> inputFuncFloatFloatIntXIntY)
    {
        Random capturedRandom = CreateRandom(inputIndex3);
        for (int i = 0; i < 1600; i++)
        {
            float num = (float)GetAsin(GetNextDouble(capturedRandom)) / (MathF.PI / 2f);
            if (!(num < 0.06f))
            {
                (int, int) tuple = inputFuncFloatFloatIntXIntY((float)GetNextDouble(capturedRandom), num);
                int        item  = tuple.Item1;
                int        item2 = tuple.Item2;
                float      num2  = 0.35f + 0.65f * (float)GetPow(GetNextDouble(capturedRandom), 3.0);
                Color      val   = Color.Lerp(new Color(0.8f, 0.87f, 1f), new Color(1f, 0.95f, 0.85f), (float)GetNextDouble(capturedRandom)) * num2;
                SetOp_Implicit(inputColor32Array, inputIndex, inputIndex2, item, item2, val);
                if (num2 > 0.8f)
                {
                    SetOp_Implicit(inputColor32Array, inputIndex, inputIndex2, item + 1, item2,     val * 0.5f);
                    SetOp_Implicit(inputColor32Array, inputIndex, inputIndex2, item,     item2 + 1, val * 0.5f);
                }
            }
        }
    }

    private static void SetOp_Implicit(Color32[] inputColor32Array, int inputIndex, int inputIndex2, int inputIndex3, int inputIndex4, Color inputColor)
    {
        inputIndex3 = (inputIndex3 % inputIndex + inputIndex) % inputIndex;
        if (inputIndex4 >= 0 && inputIndex4 < inputIndex2)
        {
            Color val = inputColor32Array[inputIndex4 * inputIndex + inputIndex3];
            inputColor32Array[inputIndex4 * inputIndex + inputIndex3] = new Color(Mathf.Max(val.r, inputColor.r), Mathf.Max(val.g, inputColor.g), Mathf.Max(val.b, inputColor.b), 1f);
        }
    }

    private static void UpdateSkiesState(Texture2D inputTexture2D, bool inputEnabled)
    {
        SetWrapModeU(inputTexture2D, inputEnabled ? TextureWrapMode.Repeat : TextureWrapMode.Clamp);
        SetWrapModeV(inputTexture2D, TextureWrapMode.Clamp);
        SetFilterMode(inputTexture2D, FilterMode.Bilinear);
        SetAnisoLevel(inputTexture2D, 2);
    }

    private static bool GetAbs(Texture2D inputTexture2D)
    {
        if (GetHeight(inputTexture2D) > 0)
        {
            return Mathf.Abs(GetWidth(inputTexture2D) / (float)GetHeight(inputTexture2D) - 2f) < 0.25f;
        }

        return false;
    }

    private static Texture2D GetValue5f(Texture2D inputTexture2D)
    {
        Color32[] capturedColor32Array   = GetPixels32(inputTexture2D);
        int       capturedSelectedIndex  = GetWidth(inputTexture2D);
        int       capturedSelectedIndex2 = GetHeight(inputTexture2D);
        bool      capturedIsEnabled      = GetAbs(inputTexture2D);
        Texture2D val                    = CreateTexture2D(1024, 512, (TextureFormat)4, true);
        SetName(val, "Sky picture");
        Texture2D val2  = val;
        Color32[] array = new Color32[524288];
        for (int i = 0; i < 512; i++)
        {
            float capturedElapsedTime = ((i + 0.5f) / 512f - 0.5f) * 2f;
            for (int j = 0; j < 1024; j++)
            {
                array[i * 1024 + j] = Clamp(capturedColor32Array, capturedSelectedIndex, capturedSelectedIndex2, capturedIsEnabled, (j + 0.5f) / 1024f, capturedElapsedTime);
            }
        }

        SetPixels32(val2, array);
        Apply(val2, true);
        UpdateSkiesState(val2, true);

        return val2;
    }

    private static Texture2D GetValue5f2(Texture2D inputTexture2D)
    {
        Color32[] capturedColor32Array   = GetPixels32(inputTexture2D);
        int       capturedSelectedIndex  = GetWidth(inputTexture2D);
        int       capturedSelectedIndex2 = GetHeight(inputTexture2D);
        bool      capturedIsEnabled      = GetAbs(inputTexture2D);
        Texture2D val                    = CreateTexture2D(1024, 1024, (TextureFormat)4, true);
        SetName(val, "Sky picture");
        Texture2D val2  = val;
        Color32[] array = new Color32[1048576];
        for (int i = 0; i < 1024; i++)
        {
            for (int j = 0; j < 1024; j++)
            {
                float num                  = (j + 0.5f)                                                                 / 1024f * 2f - 1f;
                float num2                 = (i + 0.5f)                                                                 / 1024f * 2f - 1f;
                float capturedElapsedTime  = Mathf.Acos(Mathf.Min(1f, Mathf.Sqrt(num * num + num2 * num2))) / (MathF.PI / 2f);
                float capturedElapsedTime2 = Mathf.Repeat(Mathf.Atan2(num2, num) / (MathF.PI * 2f), 1f);
                array[i * 1024 + j] = Clamp(capturedColor32Array, capturedSelectedIndex, capturedSelectedIndex2, capturedIsEnabled, capturedElapsedTime2, capturedElapsedTime);
            }
        }

        SetPixels32(val2, array);
        Apply(val2, true);
        UpdateSkiesState(val2, false);

        return val2;
    }

    private static Color32 Clamp(Color32[] inputColor32Array, int inputIndex, int inputIndex2, bool inputEnabled, float inputValue, float inputValue2)
    {
        float num;
        if (inputEnabled)
        {
            num = 0.5f + 0.5f * inputValue2;
        }
        else
        {
            if (inputValue2 < 0f)
            {
                inputValue2 = 0f;
            }

            num = inputValue2;
        }

        return Clamp2(inputColor32Array, inputIndex, inputIndex2, inputValue * inputIndex - 0.5f, Mathf.Clamp(num * inputIndex2 - 0.5f, 0f, inputIndex2 - 1f));
    }

    private static Color32 Clamp2(Color32[] inputColor32Array, int inputIndex, int inputIndex2, float inputValue, float inputValue2)
    {
        int     num  = Mathf.FloorToInt(inputValue);
        int     num2 = Mathf.FloorToInt(inputValue2);
        float   num3 = inputValue  - num;
        float   num4 = inputValue2 - num2;
        int     num5 = (num       % inputIndex + inputIndex) % inputIndex;
        int     num6 = ((num + 1) % inputIndex + inputIndex) % inputIndex;
        int     num7 = Mathf.Clamp(num2, 0, inputIndex2    - 1);
        int     num8 = Mathf.Clamp(num2                    + 1, 0, inputIndex2 - 1);
        Color32 val  = inputColor32Array[num7 * inputIndex + num5];
        Color32 val2 = inputColor32Array[num7 * inputIndex + num6];
        Color32 val3 = inputColor32Array[num8 * inputIndex + num5];
        Color32 val4 = inputColor32Array[num8 * inputIndex + num6];

        return Color32.Lerp(Color32.Lerp(val, val2, num3), Color32.Lerp(val3, val4, num3), num4);
    }

    private static Color GetBlack(Texture2D inputTexture2D)
    {
        Color32[] array = GetPixels32(inputTexture2D);
        int       num   = GetWidth(inputTexture2D);
        int       num2  = GetHeight(inputTexture2D);
        Color     val   = Color.black;
        int       num3  = 0;
        for (int i = num2 / 2; i < num2 * 6 / 10; i++)
        {
            for (int j = 0; j < num; j += 8)
            {
                val += array[i * num + j];
                num3++;
            }
        }

        if (num3 == 0)
        {
            return Color.gray;
        }

        val   /= num3;
        val.a =  1f;

        return val;
    }

    public Texture2D Recoloured(Texture game, Choice c, Settings s)
    {
        if (AreEqual2(game, null))
        {
            return null;
        }

        Color val = c.Yours ? s.YourColour : c.Top;
        if (choice != c || themeColor != val)
        {
            ClearState();
            choice     = c;
            themeColor = val;
        }

        if (!entriesByKey.TryGetValue(game, out Texture2D value) || !AreDifferent(value, null))
        {
            Texture2D capturedTexture = ComputeSkiesValue(game);
            if (AreEqual2(capturedTexture, null))
            {
                return null;
            }

            int       num   = GetWidth(capturedTexture);
            int       num2  = GetHeight(capturedTexture);
            Color32[] array = GetPixels32(capturedTexture);
            Destroy(capturedTexture);
            bool flag = num == num2;
            for (int i = 0; i < num2; i++)
            {
                for (int j = 0; j < num; j++)
                {
                    float capturedElapsedTime;
                    if (flag)
                    {
                        float num3 = (j + 0.5f) / num  * 2f - 1f;
                        float num4 = (i + 0.5f) / num2 * 2f - 1f;
                        float num5 = Mathf.Sqrt(num3 * num3 + num4 * num4);
                        capturedElapsedTime = num5 >= 1f ? 0f : Mathf.Acos(num5) / (MathF.PI / 2f);
                    }
                    else
                    {
                        capturedElapsedTime = ((i + 0.5f) / num2 - 0.5f) * 2f;
                    }

                    Color val2  = array[i * num + j];
                    float num6  = Mathf.Max(val2.r, Mathf.Max(val2.g, val2.b));
                    float num7  = Mathf.Min(val2.r, Mathf.Min(val2.g, val2.b));
                    float num8  = 0.3f                          * val2.r + 0.59f * val2.g + 0.11f * val2.b;
                    float num9  = num6 > 0.001f ? (num6 - num7) / num6 : 0f;
                    float num10 = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.85f, num8)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.55f, num9)));
                    Color val3  = Color.Lerp(Lerp(c.Top, c.Horizon, capturedElapsedTime) * (0.85f + 0.3f * num8), new Color(num8, num8, num8) * 1.08f, num10);
                    val3.a             = 1f;
                    array[i * num + j] = val3;
                }
            }

            Texture2D val4 = CreateTexture2D(num, num2, (TextureFormat)4, true);
            SetName(val4, "Sky recoloured");
            Texture2D val5 = val4;
            SetPixels32(val5, array);
            Apply(val5, true);
            UpdateSkiesState(val5, !flag);
            SetWrapMode(val5, GetWrapMode(game));
            entriesByKey[game] = val5;

            return val5;
        }

        return value;
    }

    private void ClearState()
    {
        foreach (Texture2D value in entriesByKey.Values)
        {
            if (AreDifferent(value, null))
            {
                Destroy(value);
            }
        }

        entriesByKey.Clear();
        choice = null;
    }

    internal static Texture2D ComputeSkiesValue(Texture inputTexture)
    {
        try
        {
            RenderTexture val = GetTemporary(GetWidth(inputTexture), GetHeight(inputTexture), 0, 0, (RenderTextureReadWrite)2);
            SetBlit(inputTexture, val);
            RenderTexture capturedRenderTexture = GetActive();
            SetActive(val);
            Texture2D val2 = CreateTexture2D(GetWidth(inputTexture), GetHeight(inputTexture), (TextureFormat)4, false);
            ReadPixels(val2, new Rect(0f, 0f, GetWidth(inputTexture), GetHeight(inputTexture)), 0, 0, false);
            Apply(val2, false);
            SetActive(capturedRenderTexture);
            SetReleaseTemporary(val);

            return val2;
        }
        catch (Exception exception2)
        {
            LogWarning(BuildSkiesText("Sky: couldn't read the game's sky picture: ", GetMessage(exception2)));

            return null;
        }
    }

    private static bool GetEquals(string inputText, string inputText2, StringComparison inputStringComparison) => string.Equals(inputText, inputText2, inputStringComparison);

    private static bool GetExists(string inputText) => Directory.Exists(inputText);

    private static string[] GetFiles(string inputText) => Directory.GetFiles(inputText);

    private static string GetExtension(string inputText) => Path.GetExtension(inputText);

    private static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();

    private static bool AreEqual(string inputText, string inputText2) => inputText == inputText2;

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildSkiesText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static StringComparer GetOrdinalIgnoreCase() => StringComparer.OrdinalIgnoreCase;

    private static bool GetIsNullOrEmpty(string inputText) => string.IsNullOrEmpty(inputText);

    private static string GetFileNameWithoutExtension(string inputText) => Path.GetFileNameWithoutExtension(inputText);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static bool AreEqual2(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static byte[] ReadAllBytes(string inputText) => File.ReadAllBytes(inputText);

    private static bool LoadImage(Texture2D inputTexture2D, byte[] inputByteArray) => inputTexture2D.LoadImage(inputByteArray);

    private static string BuildSkiesText2(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static int GetHashCode(object inputInput) => inputInput.GetHashCode();

    private static int GetWidth(Texture inputTexture) => inputTexture.width;

    private static int GetHeight(Texture inputTexture) => inputTexture.height;

    private static void SetPixels32(Texture2D inputTexture2D, Color32[] inputColor32Array) => inputTexture2D.SetPixels32(inputColor32Array);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled) => inputTexture2D.Apply(inputEnabled);

    private static Random CreateRandom(int inputIndex) => new(inputIndex);

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static double GetAsin(double inputValue) => Math.Asin(inputValue);

    private static double GetPow(double inputValue, double inputValue2) => Math.Pow(inputValue, inputValue2);

    private static void SetWrapModeU(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapModeU = inputTextureWrapMode;

    private static void SetWrapModeV(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapModeV = inputTextureWrapMode;

    private static void SetFilterMode(Texture inputTexture, FilterMode inputFilterMode) => inputTexture.filterMode = inputFilterMode;

    private static void SetAnisoLevel(Texture inputTexture, int inputIndex) => inputTexture.anisoLevel = inputIndex;

    private static Color32[] GetPixels32(Texture2D inputTexture2D) => inputTexture2D.GetPixels32();

    private static TextureWrapMode GetWrapMode(Texture inputTexture) => inputTexture.wrapMode;

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static RenderTexture GetTemporary(int inputIndex, int inputIndex2, int inputIndex3, RenderTextureFormat inputRenderTextureFormat, RenderTextureReadWrite inputRenderTextureReadWrite) => RenderTexture.GetTemporary(inputIndex, inputIndex2, inputIndex3, inputRenderTextureFormat, inputRenderTextureReadWrite);

    private static void SetBlit(Texture inputTexture, RenderTexture inputRenderTexture) => Graphics.Blit(inputTexture, inputRenderTexture);

    private static RenderTexture GetActive() => RenderTexture.active;

    private static void SetActive(RenderTexture inputRenderTexture) => RenderTexture.active = inputRenderTexture;

    private static void ReadPixels(Texture2D inputTexture2D, Rect inputRect, int inputIndex, int inputIndex2, bool inputEnabled) => inputTexture2D.ReadPixels(inputRect, inputIndex, inputIndex2, inputEnabled);

    private static void SetReleaseTemporary(RenderTexture inputRenderTexture) => RenderTexture.ReleaseTemporary(inputRenderTexture);

    public sealed class Choice
    {

        public Texture2D Dome;

        public string File;

        public bool Game;

        public Color Haze;

        public Color  Horizon;
        public string Name;

        public bool Picture;

        public bool Stars;

        internal Texture2D texture;

        internal Color themeColor;

        public Color Top;

        public Texture2D Wide;

        public bool Yours;
    }

    [Serializable]
    private sealed class SkiesCallbackState
    {
        public static readonly SkiesCallbackState instance = new();

        public static Func<float, float, (int X, int Y)> valueProvider;

        public static Func<float, float, (int X, int Y)> valueProvider2;

        internal (int X, int Y) ComputeSkiesValue(float inputValue, float inputValue2) => (X: (int)(inputValue * 1024f), Y: (int)((0.5f + 0.5f * inputValue2) * 512f));

        internal (int X, int Y) ComputeSkiesValue2(float inputValue, float inputValue2)
        {
            float num  = Mathf.Cos(inputValue2 * MathF.PI * 0.5f);
            float num2 = inputValue * MathF.PI * 2f;

            return (X: (int)((0.5f + 0.5f * num * Mathf.Cos(num2)) * 1024f), Y: (int)((0.5f + 0.5f * num * Mathf.Sin(num2)) * 1024f));
        }
    }

    private sealed class SkiesCallbackState2
    {
        public string displayText;

        internal bool CheckSkiesState(Choice inputChoice)
        {
            if (inputChoice.Picture)
            {
                return AreEqual(inputChoice.File, displayText);
            }

            return false;
        }

        internal static bool AreEqual(string inputText, string inputText2) => inputText == inputText2;
    }
}