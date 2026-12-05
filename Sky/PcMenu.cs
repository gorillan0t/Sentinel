using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Sky;

public sealed class PcMenu : MonoBehaviour
{
    private const float elapsedTime = 620f;

    private const float elapsedTime2 = 936f;

    private const float elapsedTime3 = 34f;

    private const float elapsedTime4 = 34f;

    private const int selectedIndex = 3;

    private const float elapsedTime5 = 176f;

    private const float elapsedTime6 = 112f;

    private const float elapsedTime7 = 12f;

    private const float elapsedTime8 = 484f;

    private const float elapsedTime9 = 0.42f;

    private const string displayText2 = "\ue8b7";

    private const string displayText3 = "\ue72c";

    private const string displayText4 = "\ue8bb";

    private const string displayText5 = "\ue73e";

    private static readonly Color themeColor = new(0.016f, 0.05f, 0.09f, 0.94f);

    private static readonly Color themeColor2 = new(0.03f, 0.085f, 0.15f, 0.96f);

    private static readonly Color themeColor3 = new(0.33f, 0.56f, 1f);

    private static readonly Color themeColor4 = new(0.93f, 0.96f, 1f);

    private static readonly Color themeColor5 = new(0.55f, 0.66f, 0.8f);

    private readonly Dictionary<string, float> entriesByKey = new();

    private readonly List<Texture2D> items = new();

    private Changer changer;

    private CursorLockMode cursorLockMode;

    private string displayText;

    private float elapsedTime11;

    private float elapsedTime12;

    private float elapsedTime13;

    private Font font;

    private Font font2;

    private GUIStyle gUIStyle;

    private GUIStyle gUIStyle10;

    private GUIStyle gUIStyle11;

    private GUIStyle gUIStyle12;

    private GUIStyle gUIStyle13;

    private GUIStyle gUIStyle14;

    private GUIStyle gUIStyle2;

    private GUIStyle gUIStyle3;

    private GUIStyle gUIStyle4;

    private GUIStyle gUIStyle5;

    private GUIStyle gUIStyle6;

    private GUIStyle gUIStyle7;

    private GUIStyle gUIStyle8;

    private GUIStyle gUIStyle9;

    private bool isEnabled2;

    private bool isEnabled3;

    private int selectedIndex2 = -1;

    private int selectedIndex3 = -1;

    private Settings settings;

    private Texture2D texture;

    private Texture2D texture10;

    private Texture2D texture11;

    private Texture2D texture12;

    private Texture2D texture13;

    private Texture2D texture14;

    private Texture2D texture2;

    private Texture2D texture3;

    private Texture2D texture4;

    private Texture2D texture5;

    private Texture2D texture6;

    private Texture2D texture7;

    private Texture2D texture8;

    private Texture2D texture9;

    static PcMenu() { }

    public bool IsOpen { get; private set; }

    public float Shown { get; private set; }

    private float GetMax
    {
        get
        {
            int num = (changer.Skies.All.Count + 3 - 1) / 3;

            return Mathf.Max(0f, num * 124f - 12f - 484f);
        }
    }

    private static Process Start(ProcessStartInfo inputProcessStartInfo) => Process.Start(inputProcessStartInfo);

    private void OnDestroy()
    {
        foreach (Texture2D item in items)
        {
            if (AreDifferent(item, null))
            {
                Destroy(item);
            }
        }

        if (AreDifferent(texture13, null))
        {
            Destroy(texture13);
        }
    }

    private void OnGUI()
    {
        if (settings == null)
        {
            return;
        }

        Event val = GetCurrent();
        if ((int)GetType(val) != 4 || GetKeyCode(val) != settings.Key.Value)
        {
            if ((int)GetType(val) == 5 && GetKeyCode(val) == settings.Key.Value)
            {
                isEnabled2 = false;
            }
        }
        else
        {
            if (!isEnabled2)
            {
                Toggle();
            }

            isEnabled2 = true;
            SetUse(val);
        }

        if ((int)GetType(val) == 7)
        {
            Shown         = Mathf.MoveTowards(Shown, IsOpen ? 1f : 0f, GetUnscaledDeltaTime() / 0.42f);
            elapsedTime11 = Mathf.Lerp(elapsedTime11, elapsedTime12, 1f - Mathf.Exp(-16f * GetUnscaledDeltaTime()));
        }

        if (Shown > 0.001f)
        {
            UpdatePcMenuState7();
            float     num                = GetHeight() / 1080f;
            Matrix4x4 capturedMatrix4x4  = GetMatrix();
            Color     capturedThemeColor = GetColor();
            SetMatrix(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num, num, 1f)));
            float num2                = GetWidth() / num;
            float num3                = 1f - Mathf.Pow(1f - Mathf.Clamp01(Shown / 0.7f), 3f);
            float capturedElapsedTime = Mathf.Clamp01(Shown           * 2.2f);
            float num4                = Mathf.Clamp01((Shown - 0.35f) / 0.65f);
            float num5                = num2 - 34f - 620f + (1f - num3) * 90f;
            float num6                = 72f;
            Rect  capturedRect        = new(num5, num6, 620f, 936f);
            UpdatePcMenuState(capturedRect, capturedElapsedTime);
            if (IsOpen && Shown < 1f)
            {
                float num7 = capturedRect.y + 16f + (capturedRect.height - 32f) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Shown / 0.85f));
                SetR2(new Rect(capturedRect.x                            + 16f, num7 - 2f,  capturedRect.width - 32f, 4f),  texture10, themeColor3, (1f - Shown) * 1.6f);
                SetR2(new Rect(capturedRect.x                            + 16f, num7 - 40f, capturedRect.width - 32f, 40f), texture8,  themeColor3, (1f - Shown) * 0.35f);
            }

            if (num4 > 0.001f)
            {
                CloseState(capturedRect, val, num4);
            }

            if ((int)GetType(val) == 1)
            {
                selectedIndex2 = -1;
            }

            SetColor(capturedThemeColor);
            SetMatrix(capturedMatrix4x4);
        }
    }

    public void Init(Changer changer, Settings settings)
    {
        changer  = changer;
        settings = settings;
    }

    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void Open()
    {
        if (!IsOpen)
        {
            IsOpen = true;
            changer.Rescan();
            isEnabled3     = GetVisible();
            cursorLockMode = GetLockState();
            SetVisible(true);
            SetLockState(0);
            int   num                     = ComputePcMenuValue(changer.Current);
            float num2                    = num >= 0 ? num / 3 : 0;
            elapsedTime12 = elapsedTime11 = Mathf.Clamp(num2 * 124f - 242f, 0f, GetMax);
        }
    }

    public void Close()
    {
        if (IsOpen)
        {
            IsOpen         = false;
            selectedIndex2 = -1;
            SetVisible(isEnabled3);
            SetLockState(cursorLockMode);
        }
    }

    private int ComputePcMenuValue(Skies.Choice inputChoice)
    {
        IReadOnlyList<Skies.Choice> all = changer.Skies.All;
        int                         num = 0;
        while (true)
        {
            if (num < all.Count)
            {
                if (all[num] == inputChoice)
                {
                    break;
                }

                num++;

                continue;
            }

            return -1;
        }

        return num;
    }

    private void UpdatePcMenuState(Rect inputRect, float inputValue)
    {
        SetR(new Rect(inputRect.x - 22f, inputRect.y - 22f, inputRect.width + 44f, inputRect.height + 44f), gUIStyle4, themeColor3, inputValue * 0.45f);
        SetR(inputRect,                                                                                     gUIStyle,  themeColor,  inputValue);
        Rect capturedRect = new(inputRect.x + 14f, inputRect.y + 14f, inputRect.width - 28f, inputRect.height - 28f);
        if ((int)GetType(GetCurrent()) == 7)
        {
            SetColor(new Color(themeColor3.r, themeColor3.g, themeColor3.b, 0.07f                     * inputValue));
            DrawTextureWithTexCoords(capturedRect, texture7, new Rect(0f, 0f, 1f, capturedRect.height / 4f));
            float num = Mathf.Repeat(GetUnscaledTime() * 0.22f, 1.4f) - 0.2f;
            if (num >= 0f && num <= 1f)
            {
                SetR2(new Rect(capturedRect.x, capturedRect.y + capturedRect.height * num - 70f, capturedRect.width, 70f), texture8, themeColor3, inputValue * 0.045f);
            }
        }

        SetR(inputRect,                                                                                   gUIStyle2, themeColor3, inputValue * 0.95f);
        SetR(new Rect(inputRect.x + 9f, inputRect.y + 9f, inputRect.width - 18f, inputRect.height - 18f), gUIStyle3, themeColor3, inputValue * 0.35f);
    }

    private void CloseState(Rect inputRect, Event inputEvent, float inputValue)
    {
        float num  = inputRect.x     + 34f;
        float num2 = inputRect.width - 68f;
        float num3 = inputRect.y     + 26f;
        if (AreDifferent(texture14, null))
        {
            SetR2(new Rect(num, num3 + 3f, 34f, 34f), texture14, themeColor3, inputValue);
        }

        SetHasValue(new Rect(num + 46f, num3, 360f, 40f), Concat(new string[5]
        {
                "<color=#",
                BuildPcMenuText(themeColor3),
                ">SENTINEL</color><color=#",
                BuildPcMenuText(themeColor5),
                "> // </color>SKY",
        }), gUIStyle7, inputValue);

        if (LerpResult(new Rect(inputRect.xMax - 34f - 46f, num3 + 1f, 46f, 38f), "\ue8bb", null, inputEvent, inputValue, false, true))
        {
            Close();
        }

        UpdatePcMenuState3(new Rect(inputRect.xMax - 34f - 46f - 12f - 116f, num3 + 6f, 116f, 28f), BuildPcMenuText2(settings.Key.Value.ToString(), " TO CLOSE"), inputValue);
        num3 += 54f;
        SetR2(new Rect(num, num3, num2, 2f), texture10, themeColor3, inputValue * 0.45f);
        for (float num4 = num; num4 <= num + num2 + 0.5f; num4 += num2 / 12f)
        {
            SetR2(new Rect(num4 - 1f, num3 - 3f, 2f, 8f), texture10, themeColor3, inputValue * 0.55f);
        }

        num3 += 20f;
        UpdatePcMenuState4(new Rect(num, num3,      num2, 24f), "SKIES", inputValue);
        SetHasValue(new Rect(num,        num3 + 4f, num2, 22f), BuildPcMenuText3("<color=#", BuildPcMenuText(themeColor5), ">NOW </color>", changer.Current != null ? GetToUpperInvariant(changer.Current.Name) : ""), gUIStyle10, inputValue, (TextAnchor)5, themeColor4);
        num3 += 36f;
        Rect capturedRect = new(num, num3, num2, 484f);
        if ((int)GetType(inputEvent) == 6 && capturedRect.Contains(GetMousePosition(inputEvent)) && IsOpen)
        {
            elapsedTime12 = Mathf.Clamp(elapsedTime12 + GetDelta(inputEvent).y * 30f, 0f, GetMax);
            SetUse(inputEvent);
        }

        SetBeginGroup(capturedRect);
        IReadOnlyList<Skies.Choice> all = changer.Skies.All;
        for (int i = 0; i < all.Count; i++)
        {
            Rect capturedRect2 = new(i % 3 * 188f, i / 3 * 124f - elapsedTime11, 176f, 112f);
            if (!(capturedRect2.yMax < -4f) && !(capturedRect2.y > 488f))
            {
                UpdatePcMenuState2(capturedRect2, all[i], inputEvent, inputValue, capturedRect.position);
            }
        }

        SetEndGroup();
        if (elapsedTime11 > 2f)
        {
            SetR2(new Rect(num + 60f, num3 - 6f, num2 - 120f, 2f), texture10, themeColor3, inputValue * 0.8f);
        }

        if (elapsedTime11 < GetMax - 2f)
        {
            SetR2(new Rect(num + 60f, num3 + 484f + 4f, num2 - 120f, 2f), texture10, themeColor3, inputValue * 0.8f);
        }

        num3 += 506f;
        UpdatePcMenuState4(new Rect(num, num3, num2, 24f), "YOUR COLOUR", inputValue);
        num3 += 34f;
        Clamp01State(new Rect(num, num3, num2, 26f), texture11, settings.Hue.Value, 0, inputEvent, inputValue);
        num3 += 38f;
        LerpState2();
        Clamp01State(new Rect(num, num3, num2, 18f), texture12, settings.Brightness.Value, 1, inputEvent, inputValue);
        num3 += 36f;
        float num5 = (num2 - 12f) * 0.5f;
        LerpState(new Rect(num, num3, num5, 66f), "CLOUDS & STARS", "The game's, on colour skies", settings.Clouds.Value, value =>
                                                                                                                          {
                                                                                                                              settings.Clouds.Value = value;
                                                                                                                          }, inputEvent, inputValue);

        LerpState(new Rect(num + num5 + 12f, num3, num5, 66f), "HAZE", "Tinted to match the sky", settings.TintFog.Value, value =>
                                                                                                                          {
                                                                                                                              settings.TintFog.Value = value;
                                                                                                                          }, inputEvent, inputValue);

        num3 += 80f;
        if (LerpResult(new Rect(num, num3, num5, 50f), "\ue8b7", "OPEN PICTURES FOLDER", inputEvent, inputValue))
        {
            UpdatePcMenuState6();
        }

        if (LerpResult(new Rect(num + num5 + 12f, num3, num5, 50f), "\ue72c", "LOOK FOR NEW PICTURES", inputEvent, inputValue))
        {
            int count = changer.Skies.All.Count;
            changer.Rescan();
            int num6 = changer.Skies.All.Count - count;
            UpdatePcMenuState5(num6 > 0 ? BuildPcMenuText2(num6.ToString(), num6 == 1 ? " new picture" : " new pictures") : "No new pictures in the folder");
        }

        float num7 = inputRect.yMax - 44f;
        SetR2(new Rect(num, num7 + 8f, 10f, 10f), texture10, themeColor3, inputValue);
        string capturedDisplayText = GetUnscaledTime() < elapsedTime13 ? displayText : "Your pictures go in BepInEx/config/SkyMod. Only you see your sky";
        SetHasValue(new Rect(num + 20f, num7, num2 - 150f, 26f), capturedDisplayText, gUIStyle10, inputValue);
        for (int num8 = 0; num8 < 9; num8++)
        {
            float num9  = 0.25f + 0.6f * Mathf.Clamp01(Mathf.Sin(GetUnscaledTime() * 1.6f - num8 * 0.45f) * 0.5f + 0.5f);
            float num10 = 6f    + num8 * 2f;
            SetR2(new Rect(inputRect.xMax - 34f - 108f + num8 * 12f, num7 + 20f - num10, 7f, num10), texture10, themeColor3, inputValue * num9);
        }
    }

    private void UpdatePcMenuState2(Rect inputRect, Skies.Choice inputChoice, Event inputEvent, float inputValue, Vector2 inputPosition)
    {
        int num;
        if (IsOpen && inputRect.Contains(GetMousePosition(inputEvent)))
        {
            Rect val = new(0f, 0f, 9999f, 484f);
            num = val.Contains(GetMousePosition(inputEvent)) ? 1 : 0;
        }
        else
        {
            num = 0;
        }

        bool  flag  = (byte)num != 0;
        float num2  = MoveTowardsResult(BuildPcMenuText2("tile ", inputChoice.Name), flag, inputEvent);
        bool  flag2 = inputChoice == changer.Current;
        SetR(inputRect, gUIStyle5, themeColor2, inputValue);
        Texture2D val2;
        if (inputChoice.Game)
        {
            val2 = ComputePcMenuValue4();
        }
        else
        {
            val2 = changer.Skies.Make(inputChoice, settings) ? inputChoice.Wide : null;
        }

        Rect capturedRect = new(inputRect.x + 4f, inputRect.y + 4f, inputRect.width - 8f, inputRect.height - 8f);
        if (AreDifferent(val2, null) && (int)GetType(inputEvent) == 7)
        {
            float num3 = 0.82f + 0.18f * num2;
            SetColor(new Color(num3, num3, num3, inputValue));
            DrawTextureWithTexCoords(capturedRect, val2, inputChoice.Picture ? new Rect(0f, 0.32f, 1f, 0.42f) : new Rect(0f, 0.46f, 1f, 0.5f));
        }

        SetR2(new Rect(capturedRect.x, capturedRect.yMax - 40f, capturedRect.width,      40f), texture8, new Color(0f, 0.02f, 0.05f), inputValue * 0.9f);
        SetHasValue(new Rect(capturedRect.x              + 10f, capturedRect.yMax - 30f, capturedRect.width - 20f, 26f), GetToUpperInvariant(inputChoice.Name), gUIStyle11, inputValue);
        if (flag2)
        {
            SetR(inputRect,                                                                                                      gUIStyle6, themeColor3, inputValue);
            SetR(new Rect(inputRect.x                  - 1f, inputRect.y     - 1f, inputRect.width + 2f, inputRect.height + 2f), gUIStyle6, themeColor3, inputValue * 0.6f);
            Rect capturedRect2 = new(capturedRect.xMax - 30f, capturedRect.y + 6f, 24f, 24f);
            SetR2(capturedRect2, texture9, themeColor3, inputValue);
            SetHasValue(capturedRect2, "\ue73e", gUIStyle13, inputValue, (TextAnchor)4, Color.white, 13);
        }
        else
        {
            SetR(inputRect, gUIStyle6, themeColor3, inputValue * (0.28f + 0.6f * num2));
        }

        if (flag && (int)GetType(inputEvent) == 0 && GetButton(inputEvent) == 0)
        {
            changer.Pick(inputChoice);
            SetUse(inputEvent);
        }
    }

    private void Clamp01State(Rect inputRect, Texture2D inputTexture2D, float inputValue, int inputIndex, Event inputEvent, float inputValue2)
    {
        Rect capturedRect = new(inputRect.x - 4f, inputRect.y - 4f, inputRect.width + 8f, inputRect.height + 8f);
        SetR(capturedRect, gUIStyle5, themeColor2, inputValue2);
        if ((int)GetType(inputEvent) == 7)
        {
            SetColor(new Color(1f, 1f, 1f, inputValue2));
            DrawTexture(inputRect, inputTexture2D);
        }

        bool flag = IsOpen && capturedRect.Contains(GetMousePosition(inputEvent));
        SetR(capturedRect, gUIStyle6, themeColor3, inputValue2 * (flag || selectedIndex2 == inputIndex ? 0.9f : 0.4f));
        float num = inputRect.x + Mathf.Clamp01(inputValue) * inputRect.width;
        SetR2(new Rect(num - 1f, inputRect.y - 2f,  2f,  inputRect.height + 4f), texture10, Color.white, inputValue2);
        SetR2(new Rect(num - 9f, inputRect.y - 13f, 18f, 18f),                   texture9,  Color.white, inputValue2);
        SetR2(new Rect(num - 6f, inputRect.y - 10f, 12f, 12f),                   texture9,  themeColor,  inputValue2);
        if (IsOpen && (int)GetType(inputEvent) == 0 && GetButton(inputEvent) == 0 && capturedRect.Contains(GetMousePosition(inputEvent)))
        {
            selectedIndex2 = inputIndex;
        }

        if (IsOpen && selectedIndex2 == inputIndex && ((int)GetType(inputEvent) == 0 || (int)GetType(inputEvent) == 3))
        {
            float value = Mathf.Clamp01((GetMousePosition(inputEvent).x - inputRect.x) / inputRect.width);
            if (inputIndex == 0)
            {
                settings.Hue.Value = value;
            }
            else
            {
                settings.Brightness.Value = value;
            }

            changer.Skies.ForgetYourColour();
            changer.Pick("Your colour");
            SetUse(inputEvent);
        }
    }

    private void LerpState(Rect inputRect, string inputText, string inputText2, bool inputEnabled, Action<bool> inputActionBool, Event inputEvent, float inputValue)
    {
        bool  flag = IsOpen && inputRect.Contains(GetMousePosition(inputEvent));
        float num  = MoveTowardsResult(BuildPcMenuText2("switch ", inputText), flag,         inputEvent);
        float num2 = MoveTowardsResult(BuildPcMenuText2("on ",     inputText), inputEnabled, inputEvent, 5f);
        SetR(inputRect, gUIStyle5, Color.Lerp(themeColor2, new Color(themeColor3.r * 0.35f, themeColor3.g * 0.35f, themeColor3.b * 0.5f, 1f), num2 * 0.6f), inputValue);
        SetR(inputRect, gUIStyle6, themeColor3,                                                                                                             inputValue * (0.3f + 0.4f * num2 + 0.3f * num));
        SetR2(new Rect(inputRect.x             + 16f, inputRect.y + 10f, 26f,                   3f), texture10, themeColor3, inputValue                                * (0.4f + 0.6f * num2));
        SetHasValue(new Rect(inputRect.x       + 16f, inputRect.y + 14f, inputRect.width - 96f, 24f), inputText,  gUIStyle9,  inputValue, (TextAnchor)3, themeColor4);
        SetHasValue(new Rect(inputRect.x       + 16f, inputRect.y + 36f, inputRect.width - 96f, 20f), inputText2, gUIStyle10, inputValue);
        Rect capturedRect = new(inputRect.xMax - 66f, inputRect.y + 27f, 12f, 12f);
        SetR2(capturedRect, texture9, Color.Lerp(themeColor5 * 0.5f, themeColor3, num2), inputValue);
        if (num2 > 0.05f)
        {
            SetR2(new Rect(capturedRect.x - 8f, capturedRect.y - 8f, 28f, 28f), texture9, themeColor3, inputValue * 0.25f * num2);
        }

        SetHasValue(new Rect(inputRect.xMax - 48f, inputRect.y + 21f, 40f, 24f), inputEnabled ? "ON" : "OFF", gUIStyle9, inputValue, (TextAnchor)3, inputEnabled ? themeColor3 : themeColor5);
        if (flag && (int)GetType(inputEvent) == 0 && GetButton(inputEvent) == 0)
        {
            inputActionBool(!inputEnabled);
            SetUse(inputEvent);
        }
    }

    private bool LerpResult(Rect inputRect, string inputText, string inputText2, Event inputEvent, float inputValue, bool inputEnabled = false, bool inputEnabled2 = false)
    {
        bool  flag = IsOpen && inputRect.Contains(GetMousePosition(inputEvent));
        float num  = MoveTowardsResult(BuildPcMenuText4("button ", inputText, inputText2), flag, inputEvent);
        SetR(inputRect, gUIStyle5, Color.Lerp(themeColor2, new Color(themeColor3.r * 0.45f, themeColor3.g * 0.45f, themeColor3.b * 0.6f, 1f), num * 0.7f), inputValue);
        SetR(inputRect, gUIStyle6, themeColor3,                                                                                                            inputValue * (0.45f + 0.5f * num));
        if (inputText2 != null)
        {
            SetHasValue(new Rect(inputRect.x + 14f, inputRect.y, 30f,                   inputRect.height), inputText,  gUIStyle13, inputValue, (TextAnchor)4, themeColor3, 18);
            SetHasValue(new Rect(inputRect.x + 48f, inputRect.y, inputRect.width - 58f, inputRect.height), inputText2, gUIStyle14, inputValue, (TextAnchor)3, themeColor4);
        }
        else
        {
            SetHasValue(inputRect, inputText, gUIStyle13, inputValue, (TextAnchor)4, themeColor4, inputEnabled2 ? 16 : 20);
        }

        if (flag && (int)GetType(inputEvent) == 0 && GetButton(inputEvent) == 0)
        {
            SetUse(inputEvent);

            return true;
        }

        return false;
    }

    private void UpdatePcMenuState3(Rect inputRect, string inputText, float inputValue)
    {
        SetR(inputRect, gUIStyle5, themeColor2, inputValue);
        SetR(inputRect, gUIStyle6, themeColor3, inputValue * 0.35f);
        SetHasValue(inputRect, inputText, gUIStyle10, inputValue, (TextAnchor)4, themeColor5);
    }

    private void UpdatePcMenuState4(Rect inputRect, string inputText, float inputValue)
    {
        SetR2(new Rect(inputRect.x,       inputRect.y,      34f,             3f), texture10, themeColor3, inputValue);
        SetHasValue(new Rect(inputRect.x, inputRect.y + 4f, inputRect.width, inputRect.height), inputText, gUIStyle8, inputValue);
    }

    private float MoveTowardsResult(string inputText, bool inputEnabled, Event inputEvent, float inputValue = 8f)
    {
        entriesByKey.TryGetValue(inputText, out float value);
        if ((int)GetType(inputEvent) == 7)
        {
            value                   = Mathf.MoveTowards(value, inputEnabled ? 1f : 0f, GetUnscaledDeltaTime() * inputValue);
            entriesByKey[inputText] = value;
        }

        return value;
    }

    private void UpdatePcMenuState5(string inputText)
    {
        displayText   = inputText;
        elapsedTime13 = GetUnscaledTime() + 3f;
    }

    private void UpdatePcMenuState6()
    {
        try
        {
            string picturesFolder = changer.PicturesFolder;
            CreateDirectory(picturesFolder);
            ProcessStartInfo capturedProcessStartInfo = CreateProcessStartInfo("explorer.exe", BuildPcMenuText4("\"", picturesFolder, "\""));
            SetUseShellExecute(capturedProcessStartInfo, true);
            Start(capturedProcessStartInfo);
            UpdatePcMenuState5("Opened the pictures folder");
        }
        catch (Exception exception2)
        {
            UpdatePcMenuState5(BuildPcMenuText2("Couldn't open the folder: ", GetMessage(exception2)));
        }
    }

    private static string BuildPcMenuText(Color inputColor) => GetToHtmlStringRGB(inputColor);

    private static void SetR(Rect inputRect, GUIStyle inputGUIStyle, Color inputColor, float inputValue)
    {
        if ((int)GetType(GetCurrent()) == 7)
        {
            SetColor(new Color(inputColor.r, inputColor.g, inputColor.b, inputColor.a * inputValue));
            Draw(inputGUIStyle, inputRect, false, false, false, false);
        }
    }

    private static void SetR2(Rect inputRect, Texture2D inputTexture2D, Color inputColor, float inputValue, bool inputEnabled = false)
    {
        if ((int)GetType(GetCurrent()) == 7 && !AreEqual(inputTexture2D, null))
        {
            SetColor(new Color(inputColor.r, inputColor.g, inputColor.b, inputColor.a * inputValue));
            if (!inputEnabled)
            {
                DrawTexture(inputRect, inputTexture2D);
            }
            else
            {
                DrawTextureWithTexCoords(inputRect, inputTexture2D, new Rect(0f, 1f, 1f, -1f));
            }
        }
    }

    private static void SetHasValue(Rect inputRect, string inputText, GUIStyle inputGUIStyle, float inputValue, TextAnchor? inputTextAnchor = null, Color? inputColor = null, int inputIndex = 0)
    {
        Color      capturedThemeColor    = GetTextColor(GetNormal(inputGUIStyle));
        TextAnchor capturedTextAnchor    = GetAlignment(inputGUIStyle);
        int        capturedSelectedIndex = GetFontSize(inputGUIStyle);
        if (inputColor.HasValue)
        {
            SetTextColor(GetNormal(inputGUIStyle), inputColor.Value);
        }

        if (inputTextAnchor.HasValue)
        {
            SetAlignment(inputGUIStyle, inputTextAnchor.Value);
        }

        if (inputIndex > 0)
        {
            SetFontSize(inputGUIStyle, inputIndex);
        }

        SetColor(new Color(1f, 1f, 1f, inputValue));
        SetLabel(inputRect, inputText, inputGUIStyle);
        SetTextColor(GetNormal(inputGUIStyle), capturedThemeColor);
        SetAlignment(inputGUIStyle, capturedTextAnchor);
        SetFontSize(inputGUIStyle, capturedSelectedIndex);
    }

    private void UpdatePcMenuState7()
    {
        if (!AreDifferent(texture, null))
        {
            texture   = Clamp01Result(64, 18f, true,  true, 0f,   0f);
            texture2  = Clamp01Result(64, 18f, true,  true, 2.2f, 0f);
            texture3  = Clamp01Result(64, 14f, true,  true, 1.1f, 0f);
            texture4  = Clamp01Result(96, 26f, true,  true, 0f,   18f);
            texture5  = Clamp01Result(48, 11f, false, true, 0f,   0f);
            texture6  = Clamp01Result(48, 11f, false, true, 1.6f, 0f);
            gUIStyle  = ComputePcMenuValue3(texture,  22);
            gUIStyle2 = ComputePcMenuValue3(texture2, 22);
            gUIStyle3 = ComputePcMenuValue3(texture3, 18);
            gUIStyle4 = ComputePcMenuValue3(texture4, 44);
            gUIStyle5 = ComputePcMenuValue3(texture5, 14);
            gUIStyle6 = ComputePcMenuValue3(texture6, 14);
            Texture2D val = CreateTexture2D(1, 4, (TextureFormat)4, false);
            SetWrapMode(val, 0);
            SetFilterMode(val, 0);
            SetName(val, "Sky scanlines");
            texture7 = AddResult(val);
            SetPixels32(texture7, new Color32[4]
            {
                    new(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0),
                    new(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue),
                    new(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0),
                    new(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0),
            });

            Apply(texture7, false);
            Texture2D val2 = CreateTexture2D(1, 64, (TextureFormat)4, false);
            SetWrapMode(val2, (TextureWrapMode)1);
            SetName(val2, "Sky fade");
            texture8 = AddResult(val2);
            Color32[] array = new Color32[64];
            for (int i = 0; i < 64; i++)
            {
                array[i] = new Color(1f, 1f, 1f, Mathf.SmoothStep(1f, 0f, i / 63f));
            }

            SetPixels32(texture8, array);
            Apply(texture8, false);
            Texture2D val3 = CreateTexture2D(1, 1, (TextureFormat)4, false);
            SetName(val3, "Sky dot");
            texture10 = AddResult(val3);
            SetPixel(texture10, 0, 0, Color.white);
            Apply(texture10, false);
            texture9 = AddResult(Clamp01(32));
            Texture2D val4 = CreateTexture2D(256, 1, (TextureFormat)4, false);
            SetWrapMode(val4, (TextureWrapMode)1);
            SetName(val4, "Sky rainbow");
            texture11 = AddResult(val4);
            Color32[] array2 = new Color32[256];
            for (int j = 0; j < 256; j++)
            {
                array2[j] = Color.HSVToRGB(j / 255f, 0.85f, 1f);
            }

            SetPixels32(texture11, array2);
            Apply(texture11, false);
            Texture2D val5 = CreateTexture2D(256, 1, (TextureFormat)4, false);
            SetWrapMode(val5, (TextureWrapMode)1);
            SetName(val5, "Sky light strip");
            texture12 = AddResult(val5);
            texture14 = GetPng();
            if (AreDifferent(texture14, null))
            {
                AddResult(texture14);
            }

            font       = CreateDynamicFontFromOSFont(new string[3] { "Bahnschrift", "Segoe UI", "Arial", },        16);
            font2      = CreateDynamicFontFromOSFont(new string[2] { "Segoe Fluent Icons", "Segoe MDL2 Assets", }, 16);
            gUIStyle7  = ComputePcMenuValue2(30, (FontStyle)1, themeColor4);
            gUIStyle8  = ComputePcMenuValue2(17, (FontStyle)1, themeColor4);
            gUIStyle9  = ComputePcMenuValue2(16, (FontStyle)1, themeColor4);
            gUIStyle10 = ComputePcMenuValue2(13, 0,            themeColor5);
            gUIStyle11 = ComputePcMenuValue2(14, (FontStyle)1, themeColor4);
            gUIStyle12 = ComputePcMenuValue2(11, (FontStyle)1, themeColor3);
            gUIStyle14 = ComputePcMenuValue2(14, (FontStyle)1, themeColor4);
            gUIStyle13 = ComputePcMenuValue2(18, 0,            themeColor4);
            SetFont(gUIStyle13, font2);
            SetAlignment(gUIStyle13, (TextAnchor)4);
        }
    }

    private GUIStyle ComputePcMenuValue2(int inputIndex, FontStyle inputFontStyle, Color inputColor)
    {
        GUIStyle val = CreateGUIStyle();
        SetFont(val, font);
        SetFontSize(val, inputIndex);
        SetFontStyle(val, inputFontStyle);
        SetRichText(val, true);
        SetAlignment(val, (TextAnchor)3);
        SetClipping(val, (TextClipping)1);
        SetWordWrap(val, false);
        SetTextColor(GetNormal(val), inputColor);

        return val;
    }

    private static GUIStyle ComputePcMenuValue3(Texture2D inputTexture2D, int inputIndex)
    {
        GUIStyle val = CreateGUIStyle();
        SetBorder(val, CreateRectOffset(inputIndex, inputIndex, inputIndex, inputIndex));
        SetBackground(GetNormal(val), inputTexture2D);

        return val;
    }

    private Texture2D AddResult(Texture2D inputTexture2D)
    {
        items.Add(inputTexture2D);

        return inputTexture2D;
    }

    private void LerpState2()
    {
        int num = Mathf.RoundToInt(settings.Hue.Value * 1000f);
        if (num != selectedIndex3)
        {
            selectedIndex3 = num;
            Color32[] array = new Color32[256];
            float     num2  = Mathf.Repeat(settings.Hue.Value, 1f);
            for (int i = 0; i < 256; i++)
            {
                float num3 = i / 255f;
                array[i] = Color.HSVToRGB(num2, Mathf.Lerp(0.85f, 0.45f, num3), Mathf.Lerp(0.25f, 1f, num3));
            }

            SetPixels32(texture12, array);
            Apply(texture12, false);
        }
    }

    private Texture2D ComputePcMenuValue4()
    {
        if (AreEqual(texture13, null))
        {
            texture13 = Skies.Wide(new Color(0.25f, 0.45f, 0.8f), new Color(0.82f, 0.88f, 0.92f), false, 1);
        }

        return texture13;
    }

    private Texture2D Clamp01Result(int inputIndex, float inputValue, bool inputEnabled, bool inputEnabled2, float inputValue2, float inputValue3)
    {
        Texture2D val = CreateTexture2D(inputIndex, inputIndex, (TextureFormat)4, false);
        SetWrapMode(val, (TextureWrapMode)1);
        SetFilterMode(val, (FilterMode)1);
        SetName(val, "Sky shape");
        Texture2D val2  = AddResult(val);
        Color32[] array = new Color32[inputIndex * inputIndex];
        float     num   = inputIndex - 2f        * inputValue3;
        for (int i = 0; i < inputIndex; i++)
        {
            for (int j = 0; j < inputIndex; j++)
            {
                float num2  = j + 0.5f - inputValue3;
                float num3  = i + 0.5f - inputValue3;
                float num4  = Mathf.Min(Mathf.Min(num2, num - num2), Mathf.Min(num3, num - num3));
                bool  flag  = inputEnabled;
                bool  flag2 = inputEnabled;
                num4 = Mathf.Min(num4, (num2       + (num - num3) - inputValue) * 0.7071f);
                num4 = Mathf.Min(num4, (num - num2 + num3         - inputValue) * 0.7071f);
                if (flag)
                {
                    num4 = Mathf.Min(num4, (num - num2 + (num - num3) - inputValue) * 0.7071f);
                }

                if (flag2)
                {
                    num4 = Mathf.Min(num4, (num2 + num3 - inputValue) * 0.7071f);
                }

                float num5;
                if (inputValue3 > 0f)
                {
                    num5 = num4 >= 0f ? 1f : Mathf.Pow(Mathf.Clamp01(1f + num4 / inputValue3), 2f);
                }
                else
                {
                    num5 = Mathf.Clamp01(num4 + 0.5f);
                    if (inputValue2 > 0f)
                    {
                        num5 *= Mathf.Clamp01(inputValue2 - num4 + 0.5f);
                    }
                }

                array[i * inputIndex + j] = new Color(1f, 1f, 1f, num5);
            }
        }

        SetPixels32(val2, array);
        Apply(val2, false);

        return val2;
    }

    private static Texture2D Clamp01(int inputIndex)
    {
        Texture2D val = CreateTexture2D(inputIndex, inputIndex, (TextureFormat)4, false);
        SetWrapMode(val, (TextureWrapMode)1);
        SetName(val, "Sky diamond");
        Texture2D val2  = val;
        Color32[] array = new Color32[inputIndex * inputIndex];
        float     num   = inputIndex * 0.5f;
        for (int i = 0; i < inputIndex; i++)
        {
            for (int j = 0; j < inputIndex; j++)
            {
                float num2 = num - 1f - (Mathf.Abs(j + 0.5f - num) + Mathf.Abs(i + 0.5f - num));
                array[i * inputIndex + j] = new Color(1f, 1f, 1f, Mathf.Clamp01(num2 * 0.7f + 0.5f));
            }
        }

        SetPixels32(val2, array);
        Apply(val2, false);

        return val2;
    }

    private static Texture2D GetPng()
    {
        try
        {
            Stream stream = GetManifestResourceStream(GetExecutingAssembly(), "Sky.logo.png") ?? GetManifestResourceStream(GetExecutingAssembly(), "Sentinel.icons.menu.png");
            try
            {
                if (stream == null)
                {
                    return null;
                }

                byte[] array = new byte[GetLength(stream)];
                int    num;
                for (int i = 0; i < array.Length; i += num)
                {
                    num = Read(stream, array, i, array.Length - i);
                    if (num <= 0)
                    {
                        break;
                    }
                }

                Texture2D val = CreateTexture2D(2, 2, (TextureFormat)4, true);
                SetName(val, "Sky logo");
                Texture2D val2 = val;

                return LoadImage(val2, array) ? val2 : null;
            }
            finally
            {
                if (stream != null)
                {
                    Dispose(stream);
                }
            }
        }
        catch (IOException)
        {
            return null;
        }
    }

    private void UpdatePcMenuState8(bool inputEnabled) => settings.Clouds.Value = inputEnabled;

    private void UpdatePcMenuState9(bool inputEnabled) => settings.TintFog.Value = inputEnabled;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static bool GetVisible() => Cursor.visible;

    private static CursorLockMode GetLockState() => Cursor.lockState;

    private static void SetVisible(bool inputEnabled) => Cursor.visible = inputEnabled;

    private static void SetLockState(CursorLockMode inputCursorLockMode) => Cursor.lockState = inputCursorLockMode;

    private static Event GetCurrent() => Event.current;

    private static EventType GetType(Event inputEvent) => inputEvent.type;

    private static KeyCode GetKeyCode(Event inputEvent) => inputEvent.keyCode;

    private static void SetUse(Event inputEvent) => inputEvent.Use();

    private static float GetUnscaledDeltaTime() => Time.unscaledDeltaTime;

    private static int GetHeight() => Screen.height;

    private static Matrix4x4 GetMatrix() => GUI.matrix;

    private static Color GetColor() => GUI.color;

    private static void SetMatrix(Matrix4x4 inputMatrix4x4) => GUI.matrix = inputMatrix4x4;

    private static int GetWidth() => Screen.width;

    private static void SetColor(Color inputColor) => GUI.color = inputColor;

    private static void DrawTextureWithTexCoords(Rect inputRect, Texture inputTexture, Rect inputRect2) => GUI.DrawTextureWithTexCoords(inputRect, inputTexture, inputRect2);

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static string BuildPcMenuText2(string inputText, string inputText2) => inputText + inputText2;

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static string BuildPcMenuText3(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static Vector2 GetMousePosition(Event inputEvent) => inputEvent.mousePosition;

    private static Vector2 GetDelta(Event inputEvent) => inputEvent.delta;

    private static void SetBeginGroup(Rect inputRect) => GUI.BeginGroup(inputRect);

    private static void SetEndGroup() => GUI.EndGroup();

    private static int GetButton(Event inputEvent) => inputEvent.button;

    private static void DrawTexture(Rect inputRect, Texture inputTexture) => GUI.DrawTexture(inputRect, inputTexture);

    private static string BuildPcMenuText4(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static DirectoryInfo CreateDirectory(string inputText) => Directory.CreateDirectory(inputText);

    private static ProcessStartInfo CreateProcessStartInfo(string inputText, string inputText2) => new(inputText, inputText2);

    private static void SetUseShellExecute(ProcessStartInfo inputProcessStartInfo, bool inputEnabled) => inputProcessStartInfo.UseShellExecute = inputEnabled;

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string GetToHtmlStringRGB(Color inputColor) => ColorUtility.ToHtmlStringRGB(inputColor);

    private static void Draw(GUIStyle inputGUIStyle, Rect inputRect, bool inputEnabled, bool inputEnabled2, bool inputEnabled3, bool inputEnabled4) => inputGUIStyle.Draw(inputRect, inputEnabled, inputEnabled2, inputEnabled3, inputEnabled4);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static GUIStyleState GetNormal(GUIStyle inputGUIStyle) => inputGUIStyle.normal;

    private static Color GetTextColor(GUIStyleState inputGUIStyleState) => inputGUIStyleState.textColor;

    private static TextAnchor GetAlignment(GUIStyle inputGUIStyle) => inputGUIStyle.alignment;

    private static int GetFontSize(GUIStyle inputGUIStyle) => inputGUIStyle.fontSize;

    private static void SetTextColor(GUIStyleState inputGUIStyleState, Color inputColor) => inputGUIStyleState.textColor = inputColor;

    private static void SetAlignment(GUIStyle inputGUIStyle, TextAnchor inputTextAnchor) => inputGUIStyle.alignment = inputTextAnchor;

    private static void SetFontSize(GUIStyle inputGUIStyle, int inputIndex) => inputGUIStyle.fontSize = inputIndex;

    private static void SetLabel(Rect inputRect, string inputText, GUIStyle inputGUIStyle) => GUI.Label(inputRect, inputText, inputGUIStyle);

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static void SetFilterMode(Texture inputTexture, FilterMode inputFilterMode) => inputTexture.filterMode = inputFilterMode;

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetPixels32(Texture2D inputTexture2D, Color32[] inputColor32Array) => inputTexture2D.SetPixels32(inputColor32Array);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled) => inputTexture2D.Apply(inputEnabled);

    private static void SetPixel(Texture2D inputTexture2D, int inputIndex, int inputIndex2, Color inputColor) => inputTexture2D.SetPixel(inputIndex, inputIndex2, inputColor);

    private static Font CreateDynamicFontFromOSFont(string[] inputStringArray, int inputIndex) => Font.CreateDynamicFontFromOSFont(inputStringArray, inputIndex);

    private static void SetFont(GUIStyle inputGUIStyle, Font inputFont) => inputGUIStyle.font = inputFont;

    private static GUIStyle CreateGUIStyle() => new();

    private static void SetFontStyle(GUIStyle inputGUIStyle, FontStyle inputFontStyle) => inputGUIStyle.fontStyle = inputFontStyle;

    private static void SetRichText(GUIStyle inputGUIStyle, bool inputEnabled) => inputGUIStyle.richText = inputEnabled;

    private static void SetClipping(GUIStyle inputGUIStyle, TextClipping inputTextClipping) => inputGUIStyle.clipping = inputTextClipping;

    private static void SetWordWrap(GUIStyle inputGUIStyle, bool inputEnabled) => inputGUIStyle.wordWrap = inputEnabled;

    private static RectOffset CreateRectOffset(int inputIndex, int inputIndex2, int inputIndex3, int inputIndex4) => new(inputIndex, inputIndex2, inputIndex3, inputIndex4);

    private static void SetBorder(GUIStyle inputGUIStyle, RectOffset inputRectOffset) => inputGUIStyle.border = inputRectOffset;

    private static void SetBackground(GUIStyleState inputGUIStyleState, Texture2D inputTexture2D) => inputGUIStyleState.background = inputTexture2D;

    private static Assembly GetExecutingAssembly() => Assembly.GetExecutingAssembly();

    private static Stream GetManifestResourceStream(Assembly inputAssembly, string inputText) => inputAssembly.GetManifestResourceStream(inputText);

    private static long GetLength(Stream inputStream) => inputStream.Length;

    private static int Read(Stream inputStream, byte[] inputByteArray, int inputIndex, int inputIndex2) => inputStream.Read(inputByteArray, inputIndex, inputIndex2);

    private static bool LoadImage(Texture2D inputTexture2D, byte[] inputByteArray) => inputTexture2D.LoadImage(inputByteArray);

    private static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();
}