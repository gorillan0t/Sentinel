using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using TMPro;
using Training;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal sealed class PracticeMenu
{
    public enum PracticeMenuElementKind
    {
        Tab,
        Segment,
        Toggle,
        Primary,
        Plain,
        Switch,
        Bare,
    }

    public const float elapsedTime = 400f;

    public const float elapsedTime2 = 1920f;

    public const float elapsedTime3 = 1080f;

    public const float elapsedTime4 = 0f;

    public const float elapsedTime5 = 0f;

    private const float elapsedTime6 = 16f;

    private const float elapsedTime7 = 18f;

    public const int selectedIndex4 = 0;

    public const int selectedIndex5 = 1;

    public const int selectedIndex6 = 2;

    public const int selectedIndex7 = 3;

    public const int selectedIndex8 = 4;

    public const int selectedIndex9 = 5;

    public const int selectedIndex10 = 6;

    public const int selectedIndex11 = 7;

    public const int selectedIndex12 = 8;

    public const int selectedIndex13 = 9;

    public const int selectedIndex14 = 10;

    private const float elapsedTime12 = 60f;

    private const float elapsedTime13 = 1800f;

    private const float elapsedTime14 = 1850f;

    private const float elapsedTime15 = 206f;

    private const float elapsedTime16 = 990f;

    private const float elapsedTime17 = 110f;

    private const float elapsedTime18 = 2f;

    private const float elapsedTime19 = 150f;

    private const float elapsedTime20 = 100f;

    private const float elapsedTime21 = 96f;

    private static readonly Color themeColor = new(0.012f, 0.04f, 0.07f, 0.88f);

    private static readonly Color themeColor2 = new(0.02f, 0.075f, 0.13f, 0.62f);

    private static readonly Color themeColor3 = new(0.03f, 0.085f, 0.14f, 0.9f);

    private static readonly Color themeColor4 = new(0.92f, 0.97f, 1f);

    private static readonly Color themeColor5 = new(0.55f, 0.72f, 0.82f);

    private static readonly string[] stringArray = new string[11]
    {
            "HOME", "PACKS", "TIMER", "GHOST", "TARGETS", "TAG BOT", "DRILLS", "SETTINGS", "ROUTES", "STATS",
            "MOVES",
    };

    private static readonly int[] intArray;

    private static readonly string[] stringArray2;

    private static readonly Color themeColor6;

    private static readonly Color themeColor7;

    private static readonly Color themeColor8;

    private static readonly Color themeColor9;

    private static readonly Color[] colorArray;

    private static readonly string[] stringArray3;

    private static readonly string[] stringArray4;

    private readonly Action callback;

    private readonly Action callback2;

    public readonly float[] floatArray = new float[2];

    private readonly List<RectTransform> items = new();

    public readonly List<PracticeMenuHelper> items2 = new();

    private readonly List<(Graphic G, Func<Color> C)> items3 = new();

    private readonly List<(TMP_Text T, Func<string> V)> items4 = new();

    private readonly List<RectTransform> items5 = new();

    private readonly List<Func<string>> items6 = new();

    private readonly List<(GameObject Go, Func<bool> Show)> items7 = new();

    private readonly List<(GameObject Owner, Action Redraw)> items8 = new();

    private readonly List<RawImage> items9 = new();

    private readonly int selectedIndex;

    private readonly Settings settings;

    private readonly Trainer trainer;

    private float elapsedTime10 = -1f;

    private float elapsedTime11;

    private float elapsedTime8;

    private float elapsedTime9;

    private TMP_Text labelText;

    private TMP_Text labelText2;

    private RectTransform panelTransform;

    private RectTransform panelTransform2;

    private RectTransform panelTransform3;

    private RectTransform panelTransform4;

    private int selectedIndex2 = -1;

    private Texture2D texture;

    static PracticeMenu()
    {
        int[] array = new int[11];
        array        = new[] { 0, 1, 8, 9, 2, 3, 4, 5, 6, 10, 7, };
        intArray     = array;
        stringArray2 = new string[6] { "EASY", "MEDIUM", "HARD", "HARD", "EXPERT", "EXPERT", };
        themeColor6  = new Color(0.36f, 0.86f, 0.48f);
        themeColor7  = new Color(0.98f, 0.82f, 0.3f);
        themeColor8  = new Color(1f,    0.56f, 0.24f);
        themeColor9  = new Color(0.96f, 0.32f, 0.34f);
        colorArray   = new Color[6] { themeColor6, themeColor7, themeColor8, themeColor8, themeColor9, themeColor9, };
        stringArray3 = new string[6] { "Short hops from the middle, round the east side and along the north walkways. A good first route", "The far side of the forest: from the lower tree house, up past the planks to the red-roofed tree house", "Big flat jumps from the red-roofed tree house across the north. Get a run up and swing hard", "Longer jumps between the trees east of the middle. Build up speed first", "The longest route, high up in the treetops. Don't look down", "Climb the tall tree on the west side, branch by branch, right to the top", };
        stringArray4 = new string[6] { "A gentle tour of the low platforms and branches near you. A good first route", "Out to the far side of the area round you, over branches and platforms", "Long flat jumps between platforms. Get a run up and swing hard", "Longer jumps between trees and platforms. Build up speed first", "The longest route, as high up as it goes round here", "Climb the highest thing round here, step by step, right to the top", };
    }

    public PracticeMenu(Trainer inputTrainer, RectTransform inputRectTransform, RectTransform inputRectTransform2, RectTransform inputRectTransform3, int inputIndex, Action inputAction, Action inputAction2)
    {
        trainer       = inputTrainer;
        settings      = inputTrainer.S;
        selectedIndex = inputIndex;
        callback      = inputAction;
        callback2     = inputAction2;
        PracticeUiResources.Add();
        AddComponentState2(inputRectTransform);
        AddComponentState(inputRectTransform2);
        LerpState(inputRectTransform3);
    }

    private static Color CurrentColor => PracticeTheme.themeColor;

    private static Color CurrentColor2 => PracticeTheme.themeColor2;

    private static Color CurrentColor3 => GetA(CurrentColor, 0.38f);

    public int SelectedIndex { get; private set; }

    private void AddComponentState(RectTransform inputRectTransform)
    {
        ComputePracticeMenuValue4(inputRectTransform, "Glass", 0f, 0f, 1920f, 1080f, PracticeUiResources.sprite6, 70f, () =>
                                                                                                                       {
                                                                                                                           return GetA(themeColor, 0.7f);
                                                                                                                       });

        ComputePracticeMenuValue4(inputRectTransform, "Edge", 0f, 0f, 1920f, 1080f, PracticeUiResources.sprite7, 70f, () =>
                                                                                                                      {
                                                                                                                          return GetA(CurrentColor, 0.8f);
                                                                                                                      });

        ComputePracticeMenuValue4(inputRectTransform, "Inner edge", 16f, 16f, 1888f, 1048f, PracticeUiResources.sprite8, 58f, () =>
                                                                                                                              {
                                                                                                                                  return GetA(CurrentColor, 0.28f);
                                                                                                                              });

        RawImage val = GetGameObject(ComputePracticeMenuValue8(inputRectTransform, "Logo", 840f, 330f, 240f, 240f)).AddComponent<RawImage>();
        SetRaycastTarget(val, false);
        items9.Add(val);
        ComputePracticeMenuValue6(inputRectTransform, "SENTINEL // TRAINING", 360f, 620f, 1200f, 80f, 52f, () =>
                                                                                                           {
                                                                                                               return GetA(themeColor4, 0.85f);
                                                                                                           }, (TextAlignmentOptions)514, true, 14f);
    }

    private void LerpState(RectTransform inputRectTransform)
    {
        float num = 200f;
        AddComponentResult(inputRectTransform, "Halo", 0f, 0f, 400f, 400f, PracticeUiResources.sprite13, 1f, () =>
                                                                                                             {
                                                                                                                 return GetA(CurrentColor, 0.35f + 0.35f * floatArray[0]);
                                                                                                             });

        AddComponentResult(inputRectTransform, "Shell", 130f, 130f, 140f, 140f, PracticeUiResources.sprite4, 1f, () =>
                                                                                                                 {
                                                                                                                     return new Color(0.02f, 0.06f, 0.1f, 0.95f);
                                                                                                                 });

        AddComponentResult(inputRectTransform, "Rim", num - 74f, num - 74f, 148f, 148f, PracticeUiResources.sprite5, 1f, () =>
                                                                                                                         {
                                                                                                                             return Color.Lerp(CurrentColor, Color.white, 0.3f * floatArray[0]);
                                                                                                                         });

        AddComponentResult(inputRectTransform, "Core", num - 40f, num - 40f, 80f, 80f, PracticeUiResources.sprite4, 1f, () =>
                                                                                                                        {
                                                                                                                            return Color.Lerp(CurrentColor, Color.white, 0.35f + 0.4f * floatArray[0]);
                                                                                                                        });

        AddComponentResult(inputRectTransform, "Spark", num - 14f, num - 26f, 28f, 28f, PracticeUiResources.sprite4, 1f, () =>
                                                                                                                         {
                                                                                                                             return GetA(Color.white, 0.9f);
                                                                                                                         });

        float[] array = new float[2] { 24f, -38f, };
        foreach (float num3 in array)
        {
            RectTransform val = ComputePracticeMenuValue8(inputRectTransform, "Orbit", 0f, 0f, 300f, 300f);
            SetPivot(val, new Vector2(0.5f,           0.5f));
            SetAnchoredPosition(val, new Vector2(num, 0f - num));
            SetLocalScale(val, new Vector3(1f, 0.32f, 1f));
            SetLocalRotation(val, Quaternion.Euler(0f, 0f, num3));
            Image val2 = GetGameObject(val).AddComponent<Image>();
            SetSprite(val2, PracticeUiResources.sprite5);
            SetRaycastTarget(val2, false);
            items3.Add((val2, () =>
                              {
                                  return GetA(CurrentColor2, 0.75f);
                              }));

            items.Add(val);
        }
    }

    public void UpdatePracticeMenuState(float inputValue)
    {
        for (int i = 0; i < items.Count; i++)
        {
            float num  = i == 0 ? 24f : -38f;
            float num2 = Mathf.Sin(inputValue * (i == 0 ? 1.3f : 0.9f)) * 10f;
            SetLocalRotation(items[i], Quaternion.Euler(0f, 0f, num + num2));
            SetLocalScale(items[i], new Vector3(1f, 0.32f           + 0.08f * Mathf.Sin(inputValue * 2f + i), 1f));
        }
    }

    public int ComputePracticeMenuValue(Vector3 inputPosition)
    {
        for (int num = items2.Count - 1; num >= 0; num--)
        {
            PracticeMenuHelper @class = items2[num];
            if (@class.callback != null && GetActiveInHierarchy(GetGameObject(@class.panelTransform)))
            {
                Vector3 val  = GetInverseTransformPoint(@class.panelTransform, inputPosition);
                Rect    val2 = GetRect(@class.panelTransform);
                if (val.x >= val2.xMin - 16f && val.x <= val2.xMax + 16f && val.y >= val2.yMin - 16f && !(val.y > val2.yMax + 16f))
                {
                    return num;
                }
            }
        }

        return -1;
    }

    public void UpdatePracticeMenuState2(int inputIndex)
    {
        if (inputIndex >= 0 && inputIndex < items2.Count && items2[inputIndex].callback != null)
        {
            try
            {
                items2[inputIndex].callback();
            }
            catch (Exception ex)
            {
                LogWarning(BuildPracticeMenuText19("Training: ", ex != null ? GetToString(ex) : null));
                UpdatePracticeMenuState4("That didn't work. Try again.");
            }

            elapsedTime9 = 0f;
        }
    }

    public void UpdatePracticeMenuState3(Vector3? inputVector3)
    {
        if (!AreEqual(panelTransform2, null))
        {
            bool hasValue = inputVector3.HasValue;
            if (GetActiveSelf(GetGameObject(panelTransform2)) != hasValue)
            {
                SetActive(GetGameObject(panelTransform2), hasValue);
            }

            if (hasValue)
            {
                Vector3 val = GetInverseTransformPoint(panelTransform, inputVector3.Value);
                SetAnchoredPosition(panelTransform2, new Vector2(val.x - GetSizeDelta(panelTransform2).x * 0.5f, val.y + GetSizeDelta(panelTransform2).y * 0.5f));
            }
        }
    }

    public Vector3 ComputePracticeMenuValue2(int inputIndex)
    {
        RectTransform field = items2[inputIndex].panelTransform;
        Rect          val   = GetRect(items2[inputIndex].panelTransform);

        return GetTransformPoint(field, val.center);
    }

    public int FindIndexResult(string inputText) => items2.FindIndex(@class => @class.callback != null && PracticeMenuCallbackState20.AreDifferent(@class.labelText2, null) && PracticeMenuCallbackState20.GetActiveInHierarchy(PracticeMenuCallbackState20.GetGameObject(@class.panelTransform)) && PracticeMenuCallbackState20.GetEquals(PracticeMenuCallbackState20.GetText(@class.labelText2), inputText, StringComparison.OrdinalIgnoreCase));

    public void UpdatePracticeMenuState4(string inputText)
    {
        if (!AreEqual(labelText, null) && !GetIsNullOrEmpty(inputText))
        {
            SetText(labelText, GetToUpperInvariant(inputText));
            elapsedTime8 = GetUnscaledTime() + 2.8f;
        }
    }

    public void ShowState(float inputValue, int inputIndex)
    {
        selectedIndex2 = inputIndex;
        foreach ((GameObject Go, Func<bool> Show) item in items7)
        {
            bool flag = item.Show();
            if (GetActiveSelf(item.Go) != flag)
            {
                SetActive(item.Go, flag);
                elapsedTime9 = 0f;
            }
        }

        foreach ((Graphic G, Func<Color> C) item2 in items3)
        {
            SetColor(item2.G, item2.C());
        }

        UpdatePracticeMenuState8();
        MoveTowardsState(inputValue);
        UpdatePracticeMenuState7();
        float num = GetUnscaledTime();
        if (AreDifferent(panelTransform4, null))
        {
            SetAnchoredPosition(panelTransform4, new Vector2(0f, 0f - (Mathf.Repeat(num * 0.22f, 1.35f) * 1080f - 160f)));
        }

        bool flag2 = num < elapsedTime8;
        if (GetActiveSelf(GetGameObject(panelTransform3)) != flag2)
        {
            SetActive(GetGameObject(panelTransform3), flag2);
        }

        if (num < elapsedTime9)
        {
            return;
        }

        elapsedTime9 = num + 0.05f;
        foreach ((TMP_Text T, Func<string> V) item3 in items4)
        {
            if (GetActiveInHierarchy(GetGameObject(item3.T)))
            {
                string capturedDisplayText = item3.V() ?? "";
                if (AreDifferent2(GetText(item3.T), capturedDisplayText))
                {
                    SetText(item3.T, capturedDisplayText);
                }
            }
        }

        foreach ((GameObject Owner, Action Redraw) item4 in items8)
        {
            if (GetActiveInHierarchy(item4.Owner))
            {
                item4.Redraw();
            }
        }
    }

    public void UpdatePracticeMenuState5(int inputIndex)
    {
        SelectedIndex = inputIndex;
        for (int i = 0; i < items5.Count; i++)
        {
            SetActive(GetGameObject(items5[i]), i == inputIndex);
        }

        elapsedTime9 = 0f;
    }

    public void UpdatePracticeMenuState6()
    {
        if (AreDifferent(texture, null))
        {
            Destroy(texture);
        }

        texture = null;
    }

    private void MoveTowardsState(float inputValue)
    {
        Color val  = CurrentColor;
        Color val2 = CurrentColor2;
        Color val3 = CurrentColor3;
        Color val4 = GetValue2126f(val);
        for (int i = 0; i < items2.Count; i++)
        {
            PracticeMenuHelper @class = items2[i];
            if (@class.enum0 == PracticeMenuElementKind.Bare)
            {
                continue;
            }

            bool flag = @class.valueProvider != null && @class.valueProvider();
            @class.elapsedTime = Mathf.MoveTowards(@class.elapsedTime, i == selectedIndex2 ? 1f : 0f, inputValue * 10f);
            float field = @class.elapsedTime;
            Color capturedThemeColor;
            Color capturedThemeColor2;
            Color val5;
            Color capturedThemeColor3;
            switch (@class.enum0)
            {
                case PracticeMenuElementKind.Tab:
                case PracticeMenuElementKind.Segment:
                    capturedThemeColor  = flag ? GetA(Color.Lerp(val, Color.white, 0.12f * field), 0.86f) : GetA(themeColor3, 0.5f + 0.35f * field);
                    capturedThemeColor2 = flag ? val2 : Color.Lerp(val3,        val2,        field);
                    val5                = flag ? val4 : Color.Lerp(themeColor5, themeColor4, field);
                    capturedThemeColor3 = val5;

                    break;

                case PracticeMenuElementKind.Toggle:
                    capturedThemeColor  = Color.Lerp(flag ? Color.Lerp(themeColor2, GetA(val, 0.9f), 0.32f) : themeColor2, GetA(val, 0.32f), field);
                    capturedThemeColor2 = flag ? val : Color.Lerp(val3, val2, field);
                    val5                = themeColor4;
                    capturedThemeColor3 = flag ? val2 : themeColor4;

                    break;

                case PracticeMenuElementKind.Primary:
                    capturedThemeColor  = GetA(Color.Lerp(val, Color.white, 0.18f * field), 0.88f);
                    capturedThemeColor2 = GetA(Color.white,                                 0.55f + 0.35f * field);
                    val5                = capturedThemeColor3 = val4;

                    break;

                default:
                    capturedThemeColor  = Color.Lerp(themeColor2, GetA(val, 0.3f), field);
                    capturedThemeColor2 = Color.Lerp(val3,        val2,            field);
                    val5                = capturedThemeColor3 = themeColor4;

                    break;

                case PracticeMenuElementKind.Switch:
                    @class.elapsedTime2 = Mathf.MoveTowards(@class.elapsedTime2, flag ? 1f : 0f, inputValue * 8f);
                    capturedThemeColor  = Color.Lerp(GetA(themeColor3, 0.9f),       GetA(val, 0.85f), @class.elapsedTime2);
                    capturedThemeColor2 = Color.Lerp(Color.Lerp(val3, val2, field), val2,             @class.elapsedTime2);
                    val5                = themeColor4;
                    capturedThemeColor3 = Color.Lerp(themeColor5, Color.white, Mathf.Max(@class.elapsedTime2, 0.4f * field));
                    if (AreDifferent(@class.panelImage3, null))
                    {
                        RectTransform capturedPanelTransform = GetRectTransform(@class.panelImage3);
                        float         num                    = GetSizeDelta(@class.panelTransform).x - GetSizeDelta(capturedPanelTransform).x - 16f;
                        SetAnchoredPosition(capturedPanelTransform, new Vector2(GetAnchoredPosition(@class.panelTransform).x + 8f + num * @class.elapsedTime2, GetAnchoredPosition(capturedPanelTransform).y));
                        SetColor(@class.panelImage3, capturedThemeColor3);
                    }

                    break;
            }

            SetColor(@class.panelImage, capturedThemeColor);
            if (AreDifferent(@class.panelImage2, null))
            {
                SetColor(@class.panelImage2, capturedThemeColor2);
            }

            if (AreDifferent(@class.labelText, null))
            {
                SetColor(@class.labelText, capturedThemeColor3);
            }

            if (AreDifferent(@class.labelText2, null))
            {
                SetColor(@class.labelText2, val5);
            }
        }
    }

    private void UpdatePracticeMenuState7()
    {
        if (!AreEqual(labelText2, null))
        {
            string text = selectedIndex2 < 0 || selectedIndex2 >= items2.Count || items2[selectedIndex2].valueProvider2 == null ? null : items2[selectedIndex2].valueProvider2();
            if (text == null && SelectedIndex < items6.Count)
            {
                text = items6[SelectedIndex]?.Invoke();
            }

            if (text == null)
            {
                text = "";
            }

            if (AreDifferent2(GetText(labelText2), text))
            {
                SetText(labelText2, text);
            }
        }
    }

    private void UpdatePracticeMenuState8()
    {
        if (items9.Count == 0 || AreDifferent(texture, null) && !(GetUnscaledTime() >= elapsedTime11))
        {
            return;
        }

        float num  = default;
        float num2 = default;
        float num3 = default;
        Color.RGBToHSV(CurrentColor, out num, out num2, out num3);
        if (AreDifferent(texture, null) && Mathf.Abs(Mathf.DeltaAngle(num * 360f, elapsedTime10 * 360f)) < 0.5f)
        {
            return;
        }

        elapsedTime10 = num;
        elapsedTime11 = GetUnscaledTime() + 0.25f;
        Texture2D val = PracticeUiResources.CurrentTexture2D;
        if (AreEqual(val, null))
        {
            foreach (RawImage item in items9)
            {
                SetEnabled(item, false);
            }

            return;
        }

        if (AreEqual(texture, null))
        {
            Texture2D val2 = CreateTexture2D(192, 192, (TextureFormat)4, true);
            SetName(val2, "Training logo tinted");
            SetWrapMode(val2, (TextureWrapMode)1);
            texture = val2;
        }

        Color[] array = new Color[36864];
        try
        {
            float num4 = default;
            float num5 = default;
            for (int i = 0; i < 192; i++)
            {
                for (int j = 0; j < 192; j++)
                {
                    Color val3 = GetPixelBilinear(val, (j + 0.5f) / 192f, (i + 0.5f) / 192f);
                    Color.RGBToHSV(val3, out num3, out num4, out num5);
                    Color val4 = Color.HSVToRGB(num, num4, num5);
                    val4.a             = val3.a;
                    array[i * 192 + j] = val4;
                }
            }
        }
        catch (UnityException)
        {
            foreach (RawImage item2 in items9)
            {
                SetTexture(item2, val);
            }

            return;
        }

        SetPixels(texture, array);
        Apply(texture, true);
        foreach (RawImage item3 in items9)
        {
            SetTexture(item3, texture);
        }
    }

    private PracticeMenuHelper AddResult(Transform inputTransform, PracticeMenuElementKind inputPracticeMenuElementKind, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, string inputText2, Action inputAction, Func<bool> inputFuncBool = null, Func<string> inputFuncString = null, bool inputEnabled = false, float inputValue5 = 28f)
    {
        PracticeMenuHelper @class = new()
        {
                enum0          = inputPracticeMenuElementKind,
                callback       = inputAction,
                valueProvider  = inputFuncBool,
                valueProvider2 = inputFuncString,
        };

        @class.panelImage     = ComputePracticeMenuValue4(inputTransform, "Button",      inputValue, inputValue2, inputValue3, inputValue4, PracticeUiResources.sprite9,  18f, null);
        @class.panelImage2    = ComputePracticeMenuValue4(inputTransform, "Button edge", inputValue, inputValue2, inputValue3, inputValue4, PracticeUiResources.sprite10, 18f, null);
        @class.panelTransform = GetRectTransform(@class.panelImage);
        if ((inputText != null && inputText2 != null) & inputEnabled)
        {
            @class.labelText  = ComputePracticeMenuValue7(inputTransform, inputText, inputValue  + 16f, inputValue2, 52f, inputValue4, Mathf.Min(34f, inputValue4 * 0.42f), null);
            @class.labelText2 = ComputePracticeMenuValue6(inputTransform, inputText2, inputValue + 66f, inputValue2, inputValue3 - 82f, inputValue4, inputValue5, null, (TextAlignmentOptions)513, true);
        }
        else if (inputText != null && inputText2 != null)
        {
            @class.labelText  = ComputePracticeMenuValue7(inputTransform, inputText, inputValue, inputValue2 + inputValue4                   * 0.14f, inputValue3, inputValue4       * 0.42f, Mathf.Min(48f, inputValue4 * 0.28f), null);
            @class.labelText2 = ComputePracticeMenuValue6(inputTransform, inputText2, inputValue             + 8f, inputValue2 + inputValue4 * 0.58f, inputValue3 - 16f, inputValue4 * 0.3f, inputValue5, null, (TextAlignmentOptions)514, true);
        }
        else if (inputText != null)
        {
            @class.labelText = ComputePracticeMenuValue7(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, Mathf.Min(inputValue3, inputValue4) * 0.42f, null);
        }
        else if (inputText2 != null)
        {
            @class.labelText2 = ComputePracticeMenuValue6(inputTransform, inputText2, inputValue + 10f, inputValue2, inputValue3 - 20f, inputValue4, inputValue5, null, (TextAlignmentOptions)514, true);
        }

        if (AreDifferent(@class.labelText2, null))
        {
            SetEnableAutoSizing(@class.labelText2, true);
            SetFontSizeMax(@class.labelText2, GetFontSize(@class.labelText2));
            SetFontSizeMin(@class.labelText2, GetFontSize(@class.labelText2) * 0.62f);
        }

        items2.Add(@class);

        return @class;
    }

    private void UpdatePracticeMenuState9(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, string[] inputStringArray, Func<int, bool> inputFuncIntBool, Action<int> inputActionInt, Func<string> inputFuncString = null)
    {
        float num  = inputValue3 * inputStringArray.Length + 8f * (inputStringArray.Length - 1);
        float num2 = inputValue                            - num;
        for (int i = 0; i < inputStringArray.Length; i++)
        {
            int selectedIndex = i;
            AddResult(inputTransform, PracticeMenuElementKind.Segment, num2 + i * (inputValue3 + 8f), inputValue2, inputValue3, inputValue4, null, inputStringArray[i], () =>
                                                                                                                                                                        {
                                                                                                                                                                            inputActionInt(selectedIndex);
                                                                                                                                                                        }, () => inputFuncIntBool(selectedIndex), inputFuncString, false, 26f);
        }
    }

    private void RunEncoder(Transform inputTransform, float inputValue, float inputValue2, Func<bool> inputFuncBool, Action<bool> inputActionBool, Func<string> inputFuncString = null)
    {
        PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Switch, inputValue - 168f, inputValue2, 168f, 72f, null, null, () =>
                                                                                                                                                     {
                                                                                                                                                         inputActionBool(!inputFuncBool());
                                                                                                                                                     }, inputFuncBool, inputFuncString);

        @class.panelImage3 = ComputePracticeMenuValue4(inputTransform, "Knob", inputValue - 168f + 8f, inputValue2 + 8f, 70f, 56f, PracticeUiResources.sprite9, 12f, null);
        @class.labelText2  = null;
        TMP_Text item = ComputePracticeMenuValue6(inputTransform, "", inputValue - 168f - 120f, inputValue2, 104f, 72f, 24f, () =>
                                                                                                                             {
                                                                                                                                 return !inputFuncBool() ? themeColor5 : CurrentColor2;
                                                                                                                             }, (TextAlignmentOptions)516, true);

        items4.Add((item, () => !inputFuncBool() ? "OFF" : "ON"));
    }

    private void AddState2(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, float inputValue6, Func<float> inputFuncFloat, Action<float> inputActionFloat, Func<float, string> inputFuncFloatString, Func<string> inputFuncString = null)
    {
        float num  = inputValue  - 408f;
        float num2 = inputValue2 + inputValue3 * 0.5f;
        AddResult(inputTransform, PracticeMenuElementKind.Plain, num, inputValue2, 96f, inputValue3, null, null, () =>
                                                                                                                 {
                                                                                                                     ClampState(inputFuncFloat, inputActionFloat, inputValue4, inputValue5, inputValue6, -1f);
                                                                                                                 }, null, inputFuncString);

        ComputePracticeMenuValue5(inputTransform, "Minus", num + 48f - 17f, num2 - 3f, 34f, 6f, () =>
                                                                                                {
                                                                                                    return !(inputFuncFloat() <= inputValue4 + 0.0001f) ? themeColor4 : GetA(themeColor5, 0.4f);
                                                                                                });

        ComputePracticeMenuValue4(inputTransform, "Value", num + 96f + 8f, inputValue2, 200f, inputValue3, PracticeUiResources.sprite9, 18f, () =>
                                                                                                                                             {
                                                                                                                                                 return GetA(themeColor3, 0.75f);
                                                                                                                                             });

        ComputePracticeMenuValue4(inputTransform, "Value edge", num + 96f + 8f, inputValue2, 200f, inputValue3, PracticeUiResources.sprite10, 18f, () =>
                                                                                                                                                   {
                                                                                                                                                       return CurrentColor3;
                                                                                                                                                   });

        items4.Add((ComputePracticeMenuValue6(inputTransform, "", num + 96f + 8f, inputValue2, 200f, inputValue3, 32f, () =>
                                                                                                                       {
                                                                                                                           return themeColor4;
                                                                                                                       }, (TextAlignmentOptions)514, true), () => PracticeMenuCallbackState24.GetToUpperInvariant(inputFuncFloatString(inputFuncFloat()))));

        float num3 = num + 96f + 8f + 200f + 8f;
        AddResult(inputTransform, PracticeMenuElementKind.Plain, num3, inputValue2, 96f, inputValue3, null, null, () =>
                                                                                                                  {
                                                                                                                      ClampState(inputFuncFloat, inputActionFloat, inputValue4, inputValue5, inputValue6, 1f);
                                                                                                                  }, null, inputFuncString);

        Func<Color> capturedValueProvider = () =>
                                            {
                                                return !(inputFuncFloat() >= inputValue5 - 0.0001f) ? themeColor4 : GetA(themeColor5, 0.4f);
                                            };

        ComputePracticeMenuValue5(inputTransform, "Plus", num3 + 48f - 17f, num2 - 3f,  34f, 6f,  capturedValueProvider);
        ComputePracticeMenuValue5(inputTransform, "Plus", num3 + 48f - 3f,  num2 - 17f, 6f,  34f, capturedValueProvider);
    }

    private void ClampState(Func<float> inputFuncFloat, Action<float> inputActionFloat, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        float num = Mathf.Clamp((float)GetRound(Mathf.Round((inputFuncFloat() + inputValue4 * inputValue3) / inputValue3) * inputValue3, 3), inputValue, inputValue2);
        if (Mathf.Abs(num - inputFuncFloat()) > 0.0001f)
        {
            inputActionFloat(num);
        }

        elapsedTime9 = 0f;
    }

    private PracticeMenuHelper AddResult2(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, string inputText2, Func<string> inputFuncString, string inputText3, bool inputEnabled = true)
    {
        float elapsedTime = -1f;
        PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Plain, inputValue, inputValue2, inputValue3, inputValue4, inputText, inputText2, () =>
                                                                                                                                                                       {
                                                                                                                                                                           if (PracticeMenuCallbackState25.GetUnscaledTime() < elapsedTime)
                                                                                                                                                                           {
                                                                                                                                                                               elapsedTime = -1f;
                                                                                                                                                                               UpdatePracticeMenuState4(inputFuncString());
                                                                                                                                                                           }
                                                                                                                                                                           else
                                                                                                                                                                           {
                                                                                                                                                                               elapsedTime = PracticeMenuCallbackState25.GetUnscaledTime() + 3f;
                                                                                                                                                                               UpdatePracticeMenuState4(PracticeMenuCallbackState25.BuildPracticeMenuText3("Press again to ", PracticeMenuCallbackState25.GetToLowerInvariant(inputText2)));
                                                                                                                                                                           }
                                                                                                                                                                       }, null, () => inputText3, inputEnabled);

        items4.Add((@class.labelText2, () => !(PracticeMenuCallbackState25.GetUnscaledTime() < elapsedTime) ? inputText2 : "PRESS AGAIN"));

        return @class;
    }

    private static Color GetA(Color inputColor, float inputValue)
    {
        inputColor.a = inputValue;

        return inputColor;
    }

    private static Color GetValue2126f(Color inputColor)
    {
        if (!(0.2126f * inputColor.r + 0.7152f * inputColor.g + 0.0722f * inputColor.b > 0.55f))
        {
            return Color.white;
        }

        return new Color(0.02f, 0.05f, 0.08f);
    }

    private Image ComputePracticeMenuValue3(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor = null, Func<Color> inputFuncColor2 = null)
    {
        Image result = ComputePracticeMenuValue4(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, PracticeUiResources.sprite6, inputValue5, inputFuncColor ?? (Func<Color>)(() =>
                                                                                                                                                                                                         {
                                                                                                                                                                                                             return themeColor2;
                                                                                                                                                                                                         }));

        ComputePracticeMenuValue4(inputTransform, BuildPracticeMenuText19(inputText, " edge"), inputValue, inputValue2, inputValue3, inputValue4, PracticeUiResources.sprite7, inputValue5, inputFuncColor2 ?? (Func<Color>)(() =>
                                                                                                                                                                                                                             {
                                                                                                                                                                                                                                 return CurrentColor3;
                                                                                                                                                                                                                             }));

        return result;
    }

    private Image ComputePracticeMenuValue4(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, Sprite inputSprite, float inputValue5, Func<Color> inputFuncColor) => AddComponentResult(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, inputSprite, PracticeUiResources.GetMax(inputSprite, inputValue5), inputFuncColor);

    private Image AddComponentResult(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, Sprite inputSprite, float inputValue5, Func<Color> inputFuncColor)
    {
        Image val = GetGameObject(ComputePracticeMenuValue8(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<Image>();
        SetSprite(val, inputSprite);
        SetRaycastTarget(val, false);
        if (AreDifferent(inputSprite, null))
        {
            Vector4 val2 = GetBorder(inputSprite);
            if (val2.sqrMagnitude > 0f)
            {
                SetType(val, (Image.Type)1);
                SetPixelsPerUnitMultiplier(val, inputValue5);
            }
        }

        if (inputFuncColor != null)
        {
            items3.Add((val, inputFuncColor));
            SetColor(val, inputFuncColor());
        }

        return val;
    }

    private Image ComputePracticeMenuValue5(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, Func<Color> inputFuncColor) => AddComponentResult(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, null, 1f, inputFuncColor);

    private TMP_Text ComputePracticeMenuValue6(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor, TextAlignmentOptions inputTextAlignmentOptions, bool inputEnabled = false, float inputValue6 = 0f) => AddComponentResult2(inputTransform, inputEnabled ? PracticeUiResources.tMP_FontAsset2 : PracticeUiResources.tMP_FontAsset, inputText, inputValue, inputValue2, inputValue3, inputValue4, inputValue5, inputFuncColor, inputTextAlignmentOptions, inputValue6);

    private TMP_Text ComputePracticeMenuValue7(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor) => AddComponentResult2(inputTransform, PracticeUiResources.tMP_FontAsset3, AreDifferent(PracticeUiResources.tMP_FontAsset3, null) ? inputText : "", inputValue, inputValue2, inputValue3, inputValue4, inputValue5, inputFuncColor, (TextAlignmentOptions)514, 0f);

    private TMP_Text AddResult3(Transform inputTransform, Func<string> inputFuncString, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor, TextAlignmentOptions inputTextAlignmentOptions, bool inputEnabled = false)
    {
        TMP_Text val = ComputePracticeMenuValue6(inputTransform, "", inputValue, inputValue2, inputValue3, inputValue4, inputValue5, inputFuncColor, inputTextAlignmentOptions, inputEnabled);
        items4.Add((val, inputFuncString));

        return val;
    }

    private TMP_Text AddComponentResult2(Transform inputTransform, TMP_FontAsset inputTMP_FontAsset, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor, TextAlignmentOptions inputTextAlignmentOptions, float inputValue6)
    {
        TextMeshProUGUI val = GetGameObject(ComputePracticeMenuValue8(inputTransform, "Text", inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<TextMeshProUGUI>();
        if (AreDifferent(inputTMP_FontAsset, null))
        {
            SetFont(val, inputTMP_FontAsset);
        }

        if (AreDifferent(inputTMP_FontAsset, null) && AreEqual(inputTMP_FontAsset, PracticeUiResources.tMP_FontAsset) && AreDifferent(PracticeUiResources.material, null))
        {
            SetFontSharedMaterial(val, PracticeUiResources.material);
        }

        SetRichText(val, false);
        SetText(val, inputText);
        SetFontSize(val, inputValue5);
        SetAlignment(val, inputTextAlignmentOptions);
        SetFontStyle(val, 0);
        SetCharacterSpacing(val, inputValue6);
        SetTextWrappingMode(val, 0);
        SetOverflowMode(val, 0);
        SetRaycastTarget(val, false);
        if (inputFuncColor != null)
        {
            items3.Add((val, inputFuncColor));
            SetColor(val, inputFuncColor());
        }

        return val;
    }

    private Transform AddResult4(Transform inputTransform, string inputText, Func<bool> inputFuncBool)
    {
        RectTransform val = ComputePracticeMenuValue8(inputTransform, inputText, 0f, 0f, 1920f, 1080f);
        items7.Add((GetGameObject(val), inputFuncBool));
        SetActive(GetGameObject(val), inputFuncBool());

        return val;
    }

    private RectTransform ComputePracticeMenuValue8(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        GameObject capturedHostObject = CreateGameObject(inputText, new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetLayer(capturedHostObject, selectedIndex);
        SetParent(GetTransform(capturedHostObject), inputTransform, false);
        RectTransform val  = (RectTransform)GetTransform(capturedHostObject);
        Vector2       val2 = new(0f, 1f);
        SetPivot(val, val2);
        Vector2 capturedVector2;
        SetAnchorMax(val, capturedVector2 = val2);
        SetAnchorMin(val, capturedVector2);
        SetAnchoredPosition(val, new Vector2(inputValue, 0f - inputValue2));
        SetSizeDelta(val, new Vector2(inputValue3,       inputValue4));

        return val;
    }

    private static float ComputePracticeMenuValue9(int inputIndex) => 206f + inputIndex * 112f;

    private static float ComputePracticeMenuValue10(int inputIndex) => 372f + inputIndex * 103f;

    private void AddComponentState2(RectTransform inputRectTransform)
    {
        panelTransform = ComputePracticeMenuValue8(inputRectTransform, "Hologram", 0f, 0f, 1920f, 1080f);
        Transform field = panelTransform;
        Image capturedPanelImage = ComputePracticeMenuValue4(field, "Glass", 0f, 0f, 1920f, 1080f, PracticeUiResources.sprite6, 70f, () =>
                                                                                                                                     {
                                                                                                                                         return themeColor;
                                                                                                                                     });

        SetShowMaskGraphic(GetGameObject(capturedPanelImage).AddComponent<Mask>(), true);
        SetType(AddComponentResult(GetTransform2(capturedPanelImage), "Scanlines", 0f, 0f, 1920f, 1080f, PracticeUiResources.sprite11, 1f, () =>
                                                                                                                                           {
                                                                                                                                               return GetA(CurrentColor, 0.05f);
                                                                                                                                           }), (Image.Type)2);

        panelTransform4 = GetRectTransform(AddComponentResult(GetTransform2(capturedPanelImage), "Sweep", 0f, 0f, 1920f, 260f, PracticeUiResources.sprite12, 1f, () =>
                                                                                                                                                                 {
                                                                                                                                                                     return GetA(CurrentColor, 0.08f);
                                                                                                                                                                 }));

        ComputePracticeMenuValue4(field, "Edge", 0f, 0f, 1920f, 1080f, PracticeUiResources.sprite7, 70f, () =>
                                                                                                         {
                                                                                                             return GetA(CurrentColor, 0.9f);
                                                                                                         });

        ComputePracticeMenuValue4(field, "Inner edge", 16f, 16f, 1888f, 1048f, PracticeUiResources.sprite8, 58f, () =>
                                                                                                                 {
                                                                                                                     return GetA(CurrentColor, 0.32f);
                                                                                                                 });

        AddComponentState3(field);
        UpdatePracticeMenuState10(field);
        ToggleStopwatchState(AddResult5(field, "Home", () => trainer.Mode switch
                                                             {
                                                                     1     => "Leave the start ring to start. Every time you come back round to it is a lap",
                                                                     2     => "Switch to Route or Laps on the Timer page to use rings and ghosts",
                                                                     var _ => "Leave the start ring to start the clock. Going back into it resets the run",
                                                             }));

        StopByUserState(AddResult5(field, "Packs", () => trainer.Packs.Progress));
        SetModeState(AddResult5(field, "Timer", () =>
                                                {
                                                    return "Rings are placed where your head is";
                                                }));

        AddState4(AddResult5(field, "Ghost", () =>
                                             {
                                                 return "A copy of a past run that starts with you";
                                             }));

        AddTargetHereState(AddResult5(field, "Targets", () =>
                                                        {
                                                            return "Break targets by touching them with either hand";
                                                        }));

        FindMovesClipState(AddResult5(field, "Tag bot", () =>
                                                        {
                                                            return "Bots only you can see. They never pass through anything";
                                                        }));

        SaveHereState(AddResult5(field, "Drills", () =>
                                                  {
                                                      return "Practice helpers that work alongside everything else";
                                                  }));

        UpdatePracticeMenuState14(AddResult5(field, "Settings", () =>
                                                                {
                                                                    return "Works offline, in private rooms and in modded lobbies";
                                                                }));

        LerpState3(AddResult5(field, "Routes", () =>
                                               {
                                                   return "Ready-made routes in the trees. Press SHOW ME to see one, then PLAY. Beat the gold time";
                                               }));

        LerpState2(AddResult5(field, "Stats", () =>
                                              {
                                                  return "Your training adds up here. Finish a run to get its report and a tip from the coach";
                                              }));

        RemoveState(AddResult5(field, "Moves", () =>
                                               {
                                                   return "Slow motion, and a practice wall for verticals, Lucio runs and slip slaps";
                                               }));

        UpdatePracticeMenuState5(0);
        Clamp01State(field);
        panelTransform2 = ComputePracticeMenuValue8(field, "Finger", 0f, 0f, 40f, 40f);
        Image val = GetGameObject(panelTransform2).AddComponent<Image>();
        SetSprite(val, PracticeUiResources.sprite5);
        SetRaycastTarget(val, false);
        items3.Add((val, () =>
                         {
                             return CurrentColor2;
                         }));

        AddComponentResult(panelTransform2, "Finger core", 14f, 14f, 12f, 12f, PracticeUiResources.sprite4, 1f, () =>
                                                                                                                {
                                                                                                                    return themeColor4;
                                                                                                                });

        SetActive(GetGameObject(panelTransform2), false);
    }

    private RectTransform AddResult5(Transform inputTransform, string inputText, Func<string> inputFuncString)
    {
        RectTransform val = ComputePracticeMenuValue8(inputTransform, BuildPracticeMenuText19(inputText, " page"), 0f, 0f, 1920f, 1080f);
        items5.Add(val);
        items6.Add(inputFuncString);

        return val;
    }

    private void AddComponentState3(Transform inputTransform)
    {
        RawImage val = GetGameObject(ComputePracticeMenuValue8(inputTransform, "Logo", 60f, 30f, 46f, 46f)).AddComponent<RawImage>();
        SetRaycastTarget(val, false);
        items9.Add(val);
        TMP_Text val2 = ComputePracticeMenuValue6(inputTransform, "", 120f, 24f, 640f, 58f, 32f, () =>
                                                                                                 {
                                                                                                     return themeColor4;
                                                                                                 }, (TextAlignmentOptions)513, true, 6f);

        SetRichText(val2, true);
        items4.Add((val2, () =>
                          {
                              string[] array = new string[5];
                              array[0] = "<color=#";
                              array[1] = PracticeMenuCallbackState.GetToHtmlStringRGB(CurrentColor);
                              array[2] = ">SENTINEL</color><color=#";
                              array[3] = PracticeMenuCallbackState.GetToHtmlStringRGB(themeColor5);
                              array[4] = "> // </color>TRAINING";

                              return PracticeMenuCallbackState.Concat(array);
                          }));

        AddResult3(inputTransform, () => PracticeMenuCallbackState.GetToUpperInvariant(PracticeLobbyPolicy.DisplayText), 1270f, 30f, 360f, 46f, 22f, () =>
                                                                                                                                                     {
                                                                                                                                                         return !PracticeLobbyPolicy.GetFalse ? PracticeTheme.themeColor4 : themeColor5;
                                                                                                                                                     }, (TextAlignmentOptions)516, true);

        AddResult(inputTransform, PracticeMenuElementKind.Plain, 1650f, 26f, 84f, 56f, "\ue73f", null, callback2, null, () =>
                                                                                                                        {
                                                                                                                            return "Puts the hologram back in front of you";
                                                                                                                        });

        AddResult(inputTransform, PracticeMenuElementKind.Plain, 1744f, 26f, 84f, 56f, "\ue8bb", null, callback, null, () =>
                                                                                                                       {
                                                                                                                           return "Puts the hologram away";
                                                                                                                       });

        panelTransform3 = ComputePracticeMenuValue8(inputTransform, "Toast", 640f, 26f, 620f, 56f);
        ComputePracticeMenuValue4(panelTransform3, "Toast", 0f, 0f, 620f, 56f, PracticeUiResources.sprite9, 16f, () =>
                                                                                                                 {
                                                                                                                     return GetA(themeColor3, 0.95f);
                                                                                                                 });

        ComputePracticeMenuValue4(panelTransform3, "Toast edge", 0f, 0f, 620f, 56f, PracticeUiResources.sprite10, 16f, () =>
                                                                                                                       {
                                                                                                                           return GetA(CurrentColor, 0.7f);
                                                                                                                       });

        labelText = ComputePracticeMenuValue6(panelTransform3, "", 16f, 0f, 588f, 56f, 22f, () =>
                                                                                            {
                                                                                                return themeColor4;
                                                                                            }, (TextAlignmentOptions)514, true);

        SetEnableAutoSizing(labelText, true);
        SetFontSizeMin(labelText, 13f);
        SetFontSizeMax(labelText, 22f);
        SetActive(GetGameObject(panelTransform3), false);
    }

    private void UpdatePracticeMenuState10(Transform inputTransform)
    {
        string[] array = new string[11]
        {
                "\ue80f", "\ue8b7", "\ue916", "\ue77b", "\ue7c8", "\ue716", "\ue8ee", "\ue713", "\ue7c1", "\ue734",
                "\ue945",
        };

        float num = (1796f - 8f * (intArray.Length - 1)) / intArray.Length;
        for (int i = 0; i < intArray.Length; i++)
        {
            int   selectedIndex = intArray[i];
            float num2          = 62f + i * (num + 8f);
            PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Tab, num2, 104f, num, 70f, array[selectedIndex], stringArray[selectedIndex], () =>
                                                                                                                                                                       {
                                                                                                                                                                           UpdatePracticeMenuState5(selectedIndex);
                                                                                                                                                                       }, () => SelectedIndex == selectedIndex, null, true, 21f);

            SetAnchoredPosition(GetRectTransform2(@class.labelText), new Vector2(num2 + 6f,   GetAnchoredPosition(GetRectTransform2(@class.labelText)).y));
            SetSizeDelta(GetRectTransform2(@class.labelText), new Vector2(40f,                GetSizeDelta(GetRectTransform2(@class.labelText)).y));
            SetAnchoredPosition(GetRectTransform2(@class.labelText2), new Vector2(num2 + 46f, GetAnchoredPosition(GetRectTransform2(@class.labelText2)).y));
            SetSizeDelta(GetRectTransform2(@class.labelText2), new Vector2(num         - 54f, GetSizeDelta(GetRectTransform2(@class.labelText2)).y));
        }

        ComputePracticeMenuValue5(inputTransform, "Rule", 60f, 188f, 1800f, 2f, () =>
                                                                                {
                                                                                    return GetA(CurrentColor, 0.4f);
                                                                                });

        for (float num3 = 60f; num3 <= 1860f; num3 += 90f)
        {
            ComputePracticeMenuValue5(inputTransform, "Tick", num3, 184f, 2f, 10f, () =>
                                                                                   {
                                                                                       return GetA(CurrentColor, 0.55f);
                                                                                   });
        }
    }

    private void Clamp01State(Transform inputTransform)
    {
        ComputePracticeMenuValue5(inputTransform, "Tip mark", 66f, 1018f, 14f, 14f, () =>
                                                                                    {
                                                                                        return CurrentColor;
                                                                                    });

        labelText2 = ComputePracticeMenuValue6(inputTransform, "", 94f, 1002f, 1460f, 46f, 24f, () =>
                                                                                                {
                                                                                                    return themeColor5;
                                                                                                }, (TextAlignmentOptions)513);

        SetEnableAutoSizing(labelText2, true);
        SetFontSizeMax(labelText2, 24f);
        SetFontSizeMin(labelText2, 16f);
        for (int num = 0; num < 10; num++)
        {
            int selectedIndex = num;
            ComputePracticeMenuValue5(inputTransform, "Signal", 1640f + num * 20f, 1032f - num * 2.2f, 12f, 8f + num * 2.2f, () =>
                                                                                                                             {
                                                                                                                                 return GetA(CurrentColor, 0.25f + 0.6f * Mathf.Clamp01(Mathf.Sin(PracticeMenuCallbackState3.GetUnscaledTime() * 1.6f - selectedIndex * 0.45f) * 0.5f + 0.5f));
                                                                                                                             });
        }
    }

    private void UpdatePracticeMenuState11(Transform inputTransform, float inputValue, float inputValue2, string inputText, Func<string> inputFuncString)
    {
        ComputePracticeMenuValue5(inputTransform, "Row mark", 60f, inputValue + 16f, 5f, inputValue2 - 32f, () =>
                                                                                                            {
                                                                                                                return GetA(CurrentColor, 0.8f);
                                                                                                            });

        ComputePracticeMenuValue6(inputTransform, inputText, 86f, inputValue + inputValue2 * 0.1f, 900f, inputValue2 * 0.42f, 30f, () =>
                                                                                                                                   {
                                                                                                                                       return themeColor4;
                                                                                                                                   }, (TextAlignmentOptions)513, true, 2f);

        TMP_Text capturedLabelText = AddResult3(inputTransform, inputFuncString, 86f, inputValue + inputValue2 * 0.52f, 960f, inputValue2 * 0.36f, 22f, () =>
                                                                                                                                                        {
                                                                                                                                                            return themeColor5;
                                                                                                                                                        }, (TextAlignmentOptions)513);

        SetEnableAutoSizing(capturedLabelText, true);
        SetFontSizeMax(capturedLabelText, 22f);
        SetFontSizeMin(capturedLabelText, 15f);
        ComputePracticeMenuValue5(inputTransform, "Row line", 60f, inputValue + inputValue2, 1800f, 1f, () =>
                                                                                                        {
                                                                                                            return GetA(CurrentColor, 0.14f);
                                                                                                        });
    }

    private static float GetValue5f(float inputValue, float inputValue2, float inputValue3) => inputValue + (inputValue2 - inputValue3) * 0.5f;

    private void UpdatePracticeMenuState12(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, string inputText, string inputText2, Action inputAction, Func<string> inputFuncString, string inputText3, string inputText4, Action inputAction2, Func<string> inputFuncString2, float inputValue4 = 300f)
    {
        AddResult(inputTransform, PracticeMenuElementKind.Plain, inputValue - 2f * inputValue4 - 10f, inputValue2, inputValue4, inputValue3, inputText,  inputText2, inputAction,  null, inputFuncString,  true, 24f);
        AddResult(inputTransform, PracticeMenuElementKind.Plain, inputValue - inputValue4,            inputValue2, inputValue4, inputValue3, inputText3, inputText4, inputAction2, null, inputFuncString2, true, 24f);
    }

    private void ToggleStopwatchState(Transform inputTransform)
    {
        UpdatePracticeMenuState13(inputTransform, ComputePracticeMenuValue13(0), 206f, 584f, 194f, "RUN TIME", () => Trainer.Clock(trainer.RunTime), () =>
                                                                                                                                                     {
                                                                                                                                                         return themeColor4;
                                                                                                                                                     }, () => trainer.PhaseText);

        UpdatePracticeMenuState13(inputTransform, ComputePracticeMenuValue13(1), 206f, 584f, 194f, "BEST", () => trainer.BestText, () =>
                                                                                                                                   {
                                                                                                                                       return themeColor4;
                                                                                                                                   }, () => trainer.BestSub);

        UpdatePracticeMenuState13(inputTransform, ComputePracticeMenuValue13(2), 206f, 584f, 194f, "GHOST GAP", () => trainer.GapText, () =>
                                                                                                                                       {
                                                                                                                                           return trainer.GapColour;
                                                                                                                                       }, () => trainer.GapSub);

        PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Primary, ComputePracticeMenuValue13(0), 424f, 584f, 180f, "\ue707", "GO TO START", () =>
                                                                                                                                                                         {
                                                                                                                                                                             UpdatePracticeMenuState4(CheckPracticeMenuState() ? trainer.ToggleStopwatch() : trainer.GoToStart());
                                                                                                                                                                         }, null, () => !CheckPracticeMenuState() ? "Moves you back to the start ring" : "Starts or stops the stopwatch");

        items4.Add((@class.labelText2, () =>
                                       {
                                           if (!CheckPracticeMenuState())
                                           {
                                               return "GO TO START";
                                           }

                                           return trainer.StopwatchRunning ? "STOP" : "START";
                                       }));

        items4.Add((@class.labelText, () =>
                                      {
                                          string result = !AreEqual(PracticeUiResources.tMP_FontAsset3, null) ? CheckPracticeMenuState() ? trainer.StopwatchRunning ? "\ue71a" : "\ue768" : "\ue707" : "";

                                          return result;
                                      }));

        AddResult(inputTransform, PracticeMenuElementKind.Plain, ComputePracticeMenuValue13(1), 424f, 584f, 180f, "\ue777", "RESET RUN", () =>
                                                                                                                                         {
                                                                                                                                             UpdatePracticeMenuState4(trainer.ResetRun());
                                                                                                                                         }, null, () =>
                                                                                                                                                  {
                                                                                                                                                      return "Drops the run you're on";
                                                                                                                                                  });

        AddResult(inputTransform, PracticeMenuElementKind.Toggle, ComputePracticeMenuValue13(2), 424f, 584f, 180f, "\ue77b", "RACE GHOST", () =>
                                                                                                                                           {
                                                                                                                                               settings.Race.Value = !settings.Race.Value;
                                                                                                                                               UpdatePracticeMenuState4(settings.Race.Value ? "Ghost on" : "Ghost off");
                                                                                                                                           }, () => settings.Race.Value, () =>
                                                                                                                                                                         {
                                                                                                                                                                             return "A copy of a past run starts with you";
                                                                                                                                                                         });

        PracticeMenuHelper practiceMenuHelper = AddResult(inputTransform, PracticeMenuElementKind.Plain, ComputePracticeMenuValue13(0), 620f, 584f, 180f, "\ue890", "WATCH LAST RUN", () =>
                                                                                                                                                                                      {
                                                                                                                                                                                          UpdatePracticeMenuState4(trainer.Watch());
                                                                                                                                                                                      }, null, () =>
                                                                                                                                                                                               {
                                                                                                                                                                                                   return "The ghost replays your last run, without the clock";
                                                                                                                                                                                               });

        items4.Add((practiceMenuHelper.labelText2, () => !trainer.Watching ? "WATCH LAST RUN" : "STOP WATCHING"));
        AddResult(inputTransform, PracticeMenuElementKind.Plain, ComputePracticeMenuValue13(1), 620f, 584f, 180f, "\ue707", "PLACE START HERE", () =>
                                                                                                                                                {
                                                                                                                                                    UpdatePracticeMenuState4(trainer.PlaceStart());
                                                                                                                                                }, null, () =>
                                                                                                                                                         {
                                                                                                                                                             return "Puts the start ring where your head is";
                                                                                                                                                         });

        PracticeMenuHelper practiceMenuHelper2 = AddResult(inputTransform, PracticeMenuElementKind.Plain, ComputePracticeMenuValue13(2), 620f, 584f, 180f, "\ue7c1", "PLACE FINISH HERE", () =>
                                                                                                                                                                                          {
                                                                                                                                                                                              UpdatePracticeMenuState4(trainer.Mode == 1 ? trainer.AddCheckpoint() : trainer.PlaceFinish());
                                                                                                                                                                                          }, null, () => trainer.Mode != 1 ? "Puts the finish ring where your head is" : "Adds the next checkpoint where your head is");

        items4.Add((practiceMenuHelper2.labelText2, () => trainer.Mode != 1 ? "PLACE FINISH HERE" : "ADD CHECKPOINT"));
        items4.Add((practiceMenuHelper2.labelText, () =>
                                                   {
                                                       string result = !AreEqual(PracticeUiResources.tMP_FontAsset3, null) ? trainer.Mode == 1 ? "\ue710" : "\ue7c1" : "";

                                                       return result;
                                                   }));

        ComputePracticeMenuValue3(inputTransform, "Route", 60f, 820f, 1800f, 160f, 22f);
        ComputePracticeMenuValue5(inputTransform, "Route mark", 90f, 832f, 60f, 4f, () =>
                                                                                    {
                                                                                        return CurrentColor;
                                                                                    });

        AddResult3(inputTransform, () => GetToUpperInvariant(trainer.Mode switch
                                                             {
                                                                     2     => "Stopwatch",
                                                                     1     => BuildPracticeMenuText19("Laps · route ", (trainer.Slot + 1).ToString()),
                                                                     var _ => BuildPracticeMenuText19("Route ",        (trainer.Slot + 1).ToString()),
                                                             }), 90f, 846f, 900f, 40f, 24f, () =>
                                                                                            {
                                                                                                return themeColor5;
                                                                                            }, (TextAlignmentOptions)513, true);

        TMP_Text capturedLabelText = AddResult3(inputTransform, () =>
                                                                {
                                                                    return GetToUpperInvariant(trainer.Mode == 2 ? "Start and stop it with the first tile" : trainer.RouteSummary);
                                                                }, 90f, 890f, 1740f, 60f, 32f, () =>
                                                                                               {
                                                                                                   return themeColor4;
                                                                                               }, (TextAlignmentOptions)513, true);

        SetEnableAutoSizing(capturedLabelText, true);
        SetFontSizeMax(capturedLabelText, 32f);
        SetFontSizeMin(capturedLabelText, 18f);
    }

    private void UpdatePracticeMenuState13(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, Func<string> inputFuncString, Func<Color> inputFuncColor, Func<string> inputFuncString2)
    {
        ComputePracticeMenuValue3(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, 22f);
        ComputePracticeMenuValue5(inputTransform, BuildPracticeMenuText19(inputText, " mark"), inputValue + 30f, inputValue2 + 12f, 60f, 4f, () =>
                                                                                                                                             {
                                                                                                                                                 return CurrentColor;
                                                                                                                                             });

        ComputePracticeMenuValue6(inputTransform, inputText, inputValue + 30f, inputValue2 + 24f, inputValue3 - 60f, 36f, 24f, () =>
                                                                                                                               {
                                                                                                                                   return themeColor5;
                                                                                                                               }, (TextAlignmentOptions)513, true, 3f);

        AddResult3(inputTransform, () => PracticeMenuCallbackState4.GetToUpperInvariant(inputFuncString() ?? ""), inputValue + 28f, inputValue2 + 60f, inputValue3 - 56f, 82f, 70f, inputFuncColor, (TextAlignmentOptions)513, true);
        TMP_Text capturedLabelText = AddResult3(inputTransform, () => PracticeMenuCallbackState4.GetToUpperInvariant(inputFuncString2() ?? ""), inputValue + 30f, inputValue2 + inputValue4 - 50f, inputValue3 - 60f, 34f, 21f, () =>
                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                    return themeColor5;
                                                                                                                                                                                                                                }, (TextAlignmentOptions)513, true);

        SetEnableAutoSizing(capturedLabelText, true);
        SetFontSizeMax(capturedLabelText, 21f);
        SetFontSizeMin(capturedLabelText, 13f);
    }

    private void StopByUserState(Transform inputTransform)
    {
        Packs packs = trainer.Packs;
        float num   = 72f;
        float num2  = 260f;
        float num3  = 330f;
        float num4  = 1236f;
        for (int i = 0; i <= Packs.All.Length; i++)
        {
            int        selectedIndex = i;
            bool       flag          = i == Packs.DailyIndex;
            Packs.Pack pack          = flag ? packs.Today : Packs.All[i];
            float      num5          = ComputePracticeMenuValue9(!flag ? i + 1 : 0);
            if (!flag)
            {
                UpdatePracticeMenuState11(inputTransform, num5, 110f, GetToUpperInvariant(pack.Name), () =>
                                                                                                      {
                                                                                                          return PracticeMenuCallbackState6.BuildPracticeMenuText6(pack.Steps.Length.ToString(), " steps: ", pack.Summary);
                                                                                                      });
            }
            else
            {
                ComputePracticeMenuValue4(inputTransform, "Daily band", 60f, num5 + 4f, 1800f, 102f, PracticeUiResources.sprite9, 22f, () =>
                                                                                                                                       {
                                                                                                                                           return GetA(CurrentColor, 0.2f);
                                                                                                                                       });

                UpdatePracticeMenuState11(inputTransform, num5, 110f, "TODAY'S CHALLENGE", () =>
                                                                                           {
                                                                                               int      streak = packs.Streak;
                                                                                               string[] array  = new string[5];
                                                                                               array[0] = packs.Today.Blurb;
                                                                                               array[1] = " · ";
                                                                                               array[2] = packs.Today.Summary;
                                                                                               array[3] = " · ";
                                                                                               array[4] = streak > 0 ? PracticeMenuCallbackState5.BuildPracticeMenuText2("streak ", streak.ToString(), streak == 1 ? " day" : " days") : "new every day";

                                                                                               return PracticeMenuCallbackState5.Concat(array);
                                                                                           });
            }

            AddResult3(inputTransform, () => PracticeMenuCallbackState6.GetToUpperInvariant(packs.BestText(selectedIndex)), num4, num5 + 14f, num3, 44f, 26f, () =>
                                                                                                                                                              {
                                                                                                                                                                  int num8 = packs.BestMedal(selectedIndex);

                                                                                                                                                                  return num8 <= 0 ? themeColor5 : Packs.MedalColour(num8);
                                                                                                                                                              }, (TextAlignmentOptions)516, true);

            int   selectedIndex2 = pack.Steps.Length;
            float num6           = num4 + num3 - selectedIndex2 * 52f - (selectedIndex2 - 1) * 8f;
            ComputePracticeMenuValue6(inputTransform, "LAST", num6 - 90f, num5 + 62f, 78f, 26f, 17f, () =>
                                                                                                     {
                                                                                                         return themeColor5;
                                                                                                     }, (TextAlignmentOptions)516, true, 2f);

            for (int num7 = 0; num7 < selectedIndex2; num7++)
            {
                int selectedIndex3 = num7;
                ComputePracticeMenuValue4(inputTransform, "Pip", num6 + num7 * 60f, num5 + 68f, 52f, 14f, PracticeUiResources.sprite9, 6f, () =>
                                                                                                                                           {
                                                                                                                                               int num8 = packs.LastMedal(selectedIndex, selectedIndex3);

                                                                                                                                               return num8 < 0 ? GetA(themeColor5, 0.22f) : num8 switch
                                                                                                                                                                                            {
                                                                                                                                                                                                    0     => GetA(PracticeTheme.themeColor4, 0.55f),
                                                                                                                                                                                                    4     => GetA(themeColor4,               0.7f),
                                                                                                                                                                                                    var _ => Packs.MedalColour(num8),
                                                                                                                                                                                            };
                                                                                                                                           });
            }

            PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Plain, 1850f - num2, GetValue5f(num5, 110f, num), num2, num, "\ue768", "START", () =>
                                                                                                                                                                          {
                                                                                                                                                                              if (packs.IsRunning(selectedIndex))
                                                                                                                                                                              {
                                                                                                                                                                                  UpdatePracticeMenuState4(packs.StopByUser());
                                                                                                                                                                              }
                                                                                                                                                                              else
                                                                                                                                                                              {
                                                                                                                                                                                  string capturedDisplayText = trainer.StartPack(selectedIndex);
                                                                                                                                                                                  if (packs.Running)
                                                                                                                                                                                  {
                                                                                                                                                                                      callback();
                                                                                                                                                                                  }
                                                                                                                                                                                  else
                                                                                                                                                                                  {
                                                                                                                                                                                      UpdatePracticeMenuState4(capturedDisplayText);
                                                                                                                                                                                  }
                                                                                                                                                                              }
                                                                                                                                                                          }, () => packs.IsRunning(selectedIndex), () =>
                                                                                                                                                                                                                   {
                                                                                                                                                                                                                       return PracticeMenuCallbackState6.BuildPracticeMenuText6("Plays its ", selectedIndex2.ToString(), " steps one after another. The hologram puts itself away");
                                                                                                                                                                                                                   }, true, 26f);

            items4.Add((@class.labelText2, () => !packs.IsRunning(selectedIndex) ? "START" : "STOP"));
            items4.Add((@class.labelText, () =>
                                          {
                                              string result = !PracticeMenuCallbackState6.AreEqual(PracticeUiResources.tMP_FontAsset3, null) ? packs.IsRunning(selectedIndex) ? "\ue71a" : "\ue768" : "";

                                              return result;
                                          }));
        }
    }

    private void LerpState2(Transform inputTransform)
    {
        PracticeMenuCallbackState8 dashboardState = new();
        dashboardState.practiceMenu              = this;
        dashboardState.stats                     = trainer.Stats;
        dashboardState.packs                     = trainer.Packs;
        dashboardState.elapsedTime               = 432f;
        dashboardState.intGoldIntSilverIntBronze = (Gold: 0, Silver: 0, Bronze: 0);
        dashboardState.elapsedTime2              = -1f;
        UpdatePracticeMenuState13(inputTransform, dashboardState.ComputePracticeMenuValue(0), 206f, dashboardState.elapsedTime, 170f, "TRAINED TODAY", () => Stats.Duration(dashboardState.stats.TodaySeconds), () =>
                                                                                                                                                                                                                {
                                                                                                                                                                                                                    return themeColor4;
                                                                                                                                                                                                                }, () =>
                                                                                                                                                                                                                   {
                                                                                                                                                                                                                       return PracticeMenuCallbackState8.BuildPracticeMenuText23("All time ", Stats.Duration(dashboardState.stats.TotalSeconds));
                                                                                                                                                                                                                   });

        UpdatePracticeMenuState13(inputTransform, dashboardState.ComputePracticeMenuValue(1), 206f, dashboardState.elapsedTime, 170f, "DAILY STREAK", () =>
                                                                                                                                                      {
                                                                                                                                                          return PracticeMenuCallbackState8.BuildPracticeMenuText23(dashboardState.packs.Streak.ToString(), dashboardState.packs.Streak == 1 ? " day" : " days");
                                                                                                                                                      }, () =>
                                                                                                                                                         {
                                                                                                                                                             return dashboardState.packs.Streak <= 0 ? themeColor4 : Packs.GoldColour;
                                                                                                                                                         }, () => dashboardState.packs.TodayMedal < 1 ? "Play today's challenge on Packs" : PracticeMenuCallbackState8.BuildPracticeMenuText23("Today's challenge: ", Packs.MedalName(dashboardState.packs.TodayMedal)));

        UpdatePracticeMenuState13(inputTransform, dashboardState.ComputePracticeMenuValue(2), 206f, dashboardState.elapsedTime, 170f, "PERSONAL BESTS", () => dashboardState.stats.Bests.ToString(), () =>
                                                                                                                                                                                                     {
                                                                                                                                                                                                         return themeColor4;
                                                                                                                                                                                                     }, () => dashboardState.stats.TodayBests <= 0 ? PracticeMenuCallbackState8.BuildPracticeMenuText23(dashboardState.stats.BestsSince(7).ToString(), " this week") : PracticeMenuCallbackState8.BuildPracticeMenuText23(dashboardState.stats.TodayBests.ToString(), " today"));

        UpdatePracticeMenuState13(inputTransform, dashboardState.ComputePracticeMenuValue(3), 206f, dashboardState.elapsedTime, 170f, "MEDALS", () =>
                                                                                                                                                {
                                                                                                                                                    (int, int, int) tuple  = dashboardState.ComputePracticeMenuValue2();
                                                                                                                                                    string[]        array2 = new string[5];
                                                                                                                                                    array2[0] = tuple.Item1.ToString();
                                                                                                                                                    array2[1] = " · ";
                                                                                                                                                    array2[2] = tuple.Item2.ToString();
                                                                                                                                                    array2[3] = " · ";
                                                                                                                                                    array2[4] = tuple.Item3.ToString();

                                                                                                                                                    return PracticeMenuCallbackState8.Concat(array2);
                                                                                                                                                }, () =>
                                                                                                                                                   {
                                                                                                                                                       return Packs.GoldColour;
                                                                                                                                                   }, () =>
                                                                                                                                                      {
                                                                                                                                                          return "Gold · silver · bronze, packs and routes";
                                                                                                                                                      });

        float num  = 400f;
        float num2 = 352f;
        float num3 = 1176f;
        float num4 = 60f;
        dashboardState.selectedIndex = 0;
        ComputePracticeMenuValue3(inputTransform, "Last run", num4, num, num3, num2, 22f);
        ComputePracticeMenuValue5(inputTransform, "Last run mark", 90f, 412f, 60f, 4f, () =>
                                                                                       {
                                                                                           return CurrentColor;
                                                                                       });

        AddResult3(inputTransform, () =>
                                   {
                                       string result = dashboardState.stats.ReportCount != 0 ? dashboardState.selectedIndex != 0 ? PracticeMenuCallbackState8.BuildPracticeMenuText24("RUN ", (dashboardState.selectedIndex + 1).ToString(), " OF ", dashboardState.stats.ReportCount.ToString()) : "LAST RUN" : "LAST RUN";

                                       return result;
                                   }, num4 + 30f, num + 22f, 300f, 36f, 24f, () =>
                                                                             {
                                                                                 return themeColor5;
                                                                             }, (TextAlignmentOptions)513, true);

        TMP_Text capturedLabelText = AddResult3(inputTransform, () =>
                                                                {
                                                                    Stats.Report report = dashboardState.ClampResult();

                                                                    return report == null ? "NO RUNS YET" : PracticeMenuCallbackState8.GetToUpperInvariant(PracticeMenuCallbackState8.BuildPracticeMenuText25(report.name, " · ", GetTryParseExact(report.day)));
                                                                }, num4 + 250f, num + 22f, 560f, 36f, 24f, () =>
                                                                                                           {
                                                                                                               return themeColor4;
                                                                                                           }, (TextAlignmentOptions)513, true);

        SetEnableAutoSizing(capturedLabelText, true);
        SetFontSizeMax(capturedLabelText, 24f);
        SetFontSizeMin(capturedLabelText, 15f);
        AddResult(inputTransform, PracticeMenuElementKind.Plain, num4 + num3 - 30f - 300f - 10f, num + 14f, 150f, 50f, null, "OLDER", () =>
                                                                                                                                      {
                                                                                                                                          if (dashboardState.selectedIndex < dashboardState.stats.ReportCount - 1)
                                                                                                                                          {
                                                                                                                                              dashboardState.selectedIndex++;
                                                                                                                                          }
                                                                                                                                          else
                                                                                                                                          {
                                                                                                                                              dashboardState.practiceMenu.UpdatePracticeMenuState4(dashboardState.stats.ReportCount == 0 ? "No runs yet" : "That's the oldest one kept");
                                                                                                                                          }
                                                                                                                                      }, null, () =>
                                                                                                                                               {
                                                                                                                                                   return "An older run's report (the last twelve are kept)";
                                                                                                                                               }, false, 22f);

        AddResult(inputTransform, PracticeMenuElementKind.Plain, num4 + num3 - 30f - 150f, num + 14f, 150f, 50f, null, "NEWER", () =>
                                                                                                                                {
                                                                                                                                    if (dashboardState.selectedIndex > 0)
                                                                                                                                    {
                                                                                                                                        dashboardState.selectedIndex--;
                                                                                                                                    }
                                                                                                                                    else
                                                                                                                                    {
                                                                                                                                        dashboardState.practiceMenu.UpdatePracticeMenuState4("That's your last run");
                                                                                                                                    }
                                                                                                                                }, null, () =>
                                                                                                                                         {
                                                                                                                                             return "A newer run's report";
                                                                                                                                         }, false, 22f);

        AddResult3(inputTransform, () =>
                                   {
                                       Stats.Report report = dashboardState.ClampResult();

                                       return report == null ? "—" : PracticeMenuCallbackState8.GetToUpperInvariant(GetTime(report) ? Trainer.Clock(report.time) : report.result);
                                   }, num4 + 28f, num + 66f, 560f, 76f, 64f, () =>
                                                                             {
                                                                                 return themeColor4;
                                                                             }, (TextAlignmentOptions)513, true);

        AddResult3(inputTransform, () =>
                                   {
                                       Stats.Report report = dashboardState.ClampResult();
                                       if (report != null)
                                       {
                                           if (report.newBest)
                                           {
                                               return "NEW BEST";
                                           }

                                           if (report.medal >= 1 && report.medal <= 3)
                                           {
                                               return PracticeMenuCallbackState8.GetToUpperInvariant(Packs.MedalName(report.medal));
                                           }

                                           if (!GetTime(report) || !(report.best > 0f))
                                           {
                                               return PracticeMenuCallbackState8.GetToUpperInvariant(report.result);
                                           }

                                           return PracticeMenuCallbackState8.BuildPracticeMenuText23(Trainer.Delta(report.time - report.best), " ON YOUR BEST");
                                       }

                                       return "";
                                   }, num4 + num3 - 30f - 560f, num + 80f, 560f, 56f, 36f, () =>
                                                                                           {
                                                                                               Stats.Report report = dashboardState.ClampResult();
                                                                                               if (report == null)
                                                                                               {
                                                                                                   return themeColor5;
                                                                                               }

                                                                                               if (report.newBest)
                                                                                               {
                                                                                                   return PracticeTheme.themeColor3;
                                                                                               }

                                                                                               if (report.medal >= 1 && report.medal <= 3)
                                                                                               {
                                                                                                   return Packs.MedalColour(report.medal);
                                                                                               }

                                                                                               return GetTime(report) && !(report.best <= 0f) ? PracticeTheme.GetAbs(report.time - report.best) : themeColor5;
                                                                                           }, (TextAlignmentOptions)516, true);

        float num5 = num4 + 30f;
        float num6 = num3 - 60f;
        dashboardState.elapsedTime4 = num + 150f;
        dashboardState.elapsedTime3 = 112f;
        float num7 = num6 / 48f;
        dashboardState.rectTransformArray = new RectTransform[48];
        for (int num8 = 0; num8 < dashboardState.rectTransformArray.Length; num8++)
        {
            PracticeMenuCallbackState8 practiceMenuCallbackState8 = dashboardState;
            int                        selectedIndex              = num8;
            practiceMenuCallbackState8.rectTransformArray[num8] = GetRectTransform(ComputePracticeMenuValue5(inputTransform, "Speed bar", num5 + num8 * num7 + 2f, practiceMenuCallbackState8.elapsedTime4 + practiceMenuCallbackState8.elapsedTime3 - 3f, num7 - 4f, 3f, () =>
                                                                                                                                                                                                                                                                          {
                                                                                                                                                                                                                                                                              Stats.Report report = practiceMenuCallbackState8.ClampResult();
                                                                                                                                                                                                                                                                              float        num21  = report == null || report.speeds == null || selectedIndex >= report.speeds.Length || report.top <= 0f ? 0f : report.speeds[selectedIndex] / report.top;

                                                                                                                                                                                                                                                                              return GetA(Color.Lerp(CurrentColor, Color.white, 0.45f * num21), report == null ? 0.12f : 0.35f + 0.6f * num21);
                                                                                                                                                                                                                                                                          }));
        }

        ComputePracticeMenuValue5(inputTransform, "Speed base", num5, dashboardState.elapsedTime4 + dashboardState.elapsedTime3, num6, 2f, () =>
                                                                                                                                           {
                                                                                                                                               return GetA(CurrentColor, 0.5f);
                                                                                                                                           });

        items8.Add((GetGameObject(inputTransform), () =>
                                                   {
                                                       Stats.Report report = dashboardState.ClampResult();
                                                       for (int i = 0; i < dashboardState.rectTransformArray.Length; i++)
                                                       {
                                                           float num21 = report == null || report.speeds == null || i >= report.speeds.Length || report.top <= 0f ? 0f : Mathf.Clamp01(report.speeds[i] / report.top);
                                                           float num22 = Mathf.Max(3f, (dashboardState.elapsedTime3 - 4f) * num21);
                                                           PracticeMenuCallbackState8.SetSizeDelta(dashboardState.rectTransformArray[i], new Vector2(PracticeMenuCallbackState8.GetSizeDelta(dashboardState.rectTransformArray[i]).x,               num22));
                                                           PracticeMenuCallbackState8.SetAnchoredPosition(dashboardState.rectTransformArray[i], new Vector2(PracticeMenuCallbackState8.GetAnchoredPosition(dashboardState.rectTransformArray[i]).x, 0f - (dashboardState.elapsedTime4 + dashboardState.elapsedTime3 - num22)));
                                                       }
                                                   }));

        SetCharacterSpacing(AddResult3(inputTransform, () =>
                                                       {
                                                           Stats.Report report = dashboardState.ClampResult();

                                                           return report == null ? "" : PracticeMenuCallbackState8.GetToUpperInvariant(PracticeMenuCallbackState8.Concat(new string[7]
                                                           {
                                                                   "Top ",
                                                                   dashboardState.practiceMenu.settings.Speed(report.top),
                                                                   "   ·   average ",
                                                                   dashboardState.practiceMenu.settings.Speed(report.average),
                                                                   "   ·   in the air ",
                                                                   Mathf.RoundToInt(report.air * 100f).ToString(),
                                                                   "%",
                                                           }));
                                                       }, num4 + 30f, num + 272f, num3 - 60f, 32f, 23f, () =>
                                                                                                        {
                                                                                                            return themeColor4;
                                                                                                        }, (TextAlignmentOptions)513, true), 2f);

        ComputePracticeMenuValue6(inputTransform, "COACH", num4 + 30f, num + 308f, 130f, 36f, 22f, () =>
                                                                                                   {
                                                                                                       return CurrentColor;
                                                                                                   }, (TextAlignmentOptions)513, true, 4f);

        TMP_Text capturedLabelText2 = AddResult3(inputTransform, () =>
                                                                 {
                                                                     Stats.Report report = dashboardState.ClampResult();

                                                                     return report != null ? report.tip : "Finish a route, a tree route, a hoop course, a target game or a tag round to see its report here";
                                                                 }, num4 + 160f, num + 304f, num3 - 190f, 40f, 24f, () =>
                                                                                                                    {
                                                                                                                        return themeColor4;
                                                                                                                    }, (TextAlignmentOptions)513);

        SetEnableAutoSizing(capturedLabelText2, true);
        SetFontSizeMax(capturedLabelText2, 24f);
        SetFontSizeMin(capturedLabelText2, 15f);
        float num9  = num4  + num3 + 24f;
        float num10 = 1800f - num3 - 24f;
        ComputePracticeMenuValue3(inputTransform, "This week", num9, num, num10, num2, 22f);
        ComputePracticeMenuValue5(inputTransform, "Week mark", num9 + 30f, num + 12f, 60f, 4f, () =>
                                                                                               {
                                                                                                   return CurrentColor;
                                                                                               });

        ComputePracticeMenuValue6(inputTransform, "THIS WEEK", num9 + 30f, num + 22f, 260f, 36f, 24f, () =>
                                                                                                      {
                                                                                                          return themeColor5;
                                                                                                      }, (TextAlignmentOptions)513, true, 3f);

        AddResult3(inputTransform, () =>
                                   {
                                       float num21 = 0f;
                                       for (int i = 0; i < 7; i++)
                                       {
                                           num21 += dashboardState.stats.DaySeconds(i);
                                       }

                                       return PracticeMenuCallbackState8.GetToUpperInvariant(Stats.Duration(num21));
                                   }, num9 + num10 - 30f - 260f, num + 22f, 260f, 36f, 24f, () =>
                                                                                            {
                                                                                                return themeColor4;
                                                                                            }, (TextAlignmentOptions)516, true);

        float num11 = num9  + 40f;
        float num12 = num10 - 80f;
        dashboardState.elapsedTime6 = num + 80f;
        dashboardState.elapsedTime5 = 180f;
        float num13 = num12 / 7f;
        dashboardState.rectTransformArray2 = new RectTransform[7];
        for (int num14 = 0; num14 < 7; num14++)
        {
            PracticeMenuCallbackState8 practiceMenuCallbackState82 = dashboardState;
            int                        selectedIndex2              = 6 - num14;
            practiceMenuCallbackState82.rectTransformArray2[num14] = GetRectTransform(ComputePracticeMenuValue5(inputTransform, "Day bar", num11 + num14 * num13 + num13 * 0.18f, practiceMenuCallbackState82.elapsedTime6 + practiceMenuCallbackState82.elapsedTime5 - 3f, num13 * 0.64f, 3f, () =>
                                                                                                                                                                                                                                                                                               {
                                                                                                                                                                                                                                                                                                   return selectedIndex2 != 0 ? GetA(CurrentColor, 0.55f) : GetA(CurrentColor, 0.95f);
                                                                                                                                                                                                                                                                                               }));

            AddResult3(inputTransform, () => Stats.DayName(selectedIndex2), num11 + num14 * num13, practiceMenuCallbackState82.elapsedTime6 + practiceMenuCallbackState82.elapsedTime5 + 10f, num13, 30f, 19f, () =>
                                                                                                                                                                                                               {
                                                                                                                                                                                                                   return selectedIndex2 != 0 ? themeColor5 : themeColor4;
                                                                                                                                                                                                               }, (TextAlignmentOptions)514, true);

            AddResult3(inputTransform, () =>
                                       {
                                           string result = !(practiceMenuCallbackState82.stats.DaySeconds(selectedIndex2) >= 60f) ? !(practiceMenuCallbackState82.stats.DaySeconds(selectedIndex2) > 0f) ? "" : "<1M" : PracticeMenuCallbackState10.BuildPracticeMenuText3(Mathf.FloorToInt(practiceMenuCallbackState82.stats.DaySeconds(selectedIndex2) / 60f).ToString(), "M");

                                           return result;
                                       }, num11 + num14 * num13, practiceMenuCallbackState82.elapsedTime6 + practiceMenuCallbackState82.elapsedTime5 + 40f, num13, 28f, 18f, () =>
                                                                                                                                                                             {
                                                                                                                                                                                 return themeColor5;
                                                                                                                                                                             }, (TextAlignmentOptions)514, true);
        }

        ComputePracticeMenuValue5(inputTransform, "Week base", num11, dashboardState.elapsedTime6 + dashboardState.elapsedTime5, num12, 2f, () =>
                                                                                                                                            {
                                                                                                                                                return GetA(CurrentColor, 0.5f);
                                                                                                                                            });

        items8.Add((GetGameObject(inputTransform), () =>
                                                   {
                                                       float num21 = 60f;
                                                       for (int i = 0; i < 7; i++)
                                                       {
                                                           num21 = Mathf.Max(num21, dashboardState.stats.DaySeconds(i));
                                                       }

                                                       for (int j = 0; j < 7; j++)
                                                       {
                                                           float num22 = Mathf.Max(3f, (dashboardState.elapsedTime5 - 4f) * Mathf.Clamp01(dashboardState.stats.DaySeconds(6 - j) / num21));
                                                           PracticeMenuCallbackState8.SetSizeDelta(dashboardState.rectTransformArray2[j], new Vector2(PracticeMenuCallbackState8.GetSizeDelta(dashboardState.rectTransformArray2[j]).x,               num22));
                                                           PracticeMenuCallbackState8.SetAnchoredPosition(dashboardState.rectTransformArray2[j], new Vector2(PracticeMenuCallbackState8.GetAnchoredPosition(dashboardState.rectTransformArray2[j]).x, 0f - (dashboardState.elapsedTime6 + dashboardState.elapsedTime5 - num22)));
                                                       }
                                                   }));

        float num15 = num  + num2 + 24f;
        float num16 = 990f - num15;
        ComputePracticeMenuValue3(inputTransform, "Your bests", 60f, num15, 1800f, num16, 22f);
        ComputePracticeMenuValue5(inputTransform, "Bests mark", 90f, num15 + 12f, 60f, 4f, () =>
                                                                                           {
                                                                                               return CurrentColor;
                                                                                           });

        (string, Func<string>)[] array = new (string, Func<string>)[8]
        {
                ("TOP SPEED", () => !(dashboardState.stats.TopSpeed                            > 0f) ? "—" : dashboardState.practiceMenu.settings.Speed(dashboardState.stats.TopSpeed)),
                ("LONGEST JUMP", () => !(dashboardState.practiceMenu.trainer.Drills.BestJump   > 0f) ? "—" : dashboardState.practiceMenu.BuildPracticeMenuText(dashboardState.practiceMenu.trainer.Drills.BestJump)),
                ("HIGHEST JUMP", () => !(dashboardState.practiceMenu.trainer.Drills.BestHeight > 0f) ? "—" : dashboardState.practiceMenu.BuildPracticeMenuText(dashboardState.practiceMenu.trainer.Drills.BestHeight)),
                ("DISTANCE MOVED", () => dashboardState.practiceMenu.BuildPracticeMenuText(dashboardState.stats.Distance)),
                ("TARGETS BROKEN", () => dashboardState.stats.TargetsBroken.ToString()),
                ("JUMPS", () => dashboardState.stats.Jumps.ToString()),
                ("TAG: GOT AWAY · CAUGHT BOTS", () =>
                                                {
                                                    return PracticeMenuCallbackState8.BuildPracticeMenuText25(dashboardState.stats.Survived.ToString(), " · ", dashboardState.stats.Caught.ToString());
                                                }),
                ("ROUTE GOLDS", () =>
                                {
                                    int num21 = 0;
                                    for (int i = 0; i < TreeRoutes.Kinds.Length; i++)
                                    {
                                        if (dashboardState.practiceMenu.trainer.Targets.TreeMedal(i) == 3)
                                        {
                                            num21++;
                                        }
                                    }

                                    return PracticeMenuCallbackState8.BuildPracticeMenuText25(num21.ToString(), " OF ", TreeRoutes.Kinds.Length.ToString());
                                }),
        };

        float num17 = 435f;
        float num18 = (num16 - 30f) / 2f;
        for (int num19 = 0; num19 < array.Length; num19++)
        {
            (string Caption, Func<string> Value) stringCaptionFuncStringValue = array[num19];
            float                                capturedElapsedTime          = 90f   + num19       % 4 * num17;
            float                                num20                        = num15 + 18f + num19 / 4 * num18;
            ComputePracticeMenuValue6(inputTransform, stringCaptionFuncStringValue.Caption, capturedElapsedTime, num20, num17 - 20f, 30f, 19f, () =>
                                                                                                                                               {
                                                                                                                                                   return themeColor5;
                                                                                                                                               }, (TextAlignmentOptions)513, true, 2f);

            TMP_Text capturedLabelText3 = AddResult3(inputTransform, () => PracticeMenuCallbackState11.GetToUpperInvariant(stringCaptionFuncStringValue.Value() ?? ""), capturedElapsedTime, num20 + 28f, num17 - 20f, 52f, 40f, () =>
                                                                                                                                                                                                                                 {
                                                                                                                                                                                                                                     return themeColor4;
                                                                                                                                                                                                                                 }, (TextAlignmentOptions)513, true);

            SetEnableAutoSizing(capturedLabelText3, true);
            SetFontSizeMax(capturedLabelText3, 40f);
            SetFontSizeMin(capturedLabelText3, 22f);
        }
    }

    private static string GetTryParseExact(string inputText)
    {
        if (!DateTime.TryParseExact(inputText, "yyyy-MM-dd", GetInvariantCulture(), DateTimeStyles.None, out DateTime result))
        {
            return "";
        }

        return (DateTime.Now.Date - result.Date).Days switch
               {
                       1     => "yesterday",
                       0     => "today",
                       var _ => result.ToString("ddd d MMM", GetInvariantCulture()),
               };
    }

    private string BuildPracticeMenuText(float inputValue)
    {
        if (settings.Units.Value == 2)
        {
            float num = inputValue * 3.281f;
            if (!(num < 5280f))
            {
                return BuildPracticeMenuText19((inputValue / 1609.34f).ToString("0.0"), " mi");
            }

            return BuildPracticeMenuText19(num.ToString("0"), " ft");
        }

        if (!(inputValue >= 1000f))
        {
            return BuildPracticeMenuText19(inputValue.ToString(inputValue < 10f ? "0.0" : "0"), " m");
        }

        return BuildPracticeMenuText19((inputValue / 1000f).ToString("0.0"), " km");
    }

    private void LerpState3(Transform inputTransform)
    {
        PracticeMenuCallbackState12 routePageState = new();
        routePageState.practiceMenu = this;
        routePageState.targetGame   = trainer.Targets;
        UpdatePracticeMenuState11(inputTransform, 206f, 110f, "PICK A ROUTE, THEN PRESS PLAY", () =>
                                                                                               {
                                                                                                   return "Follow the arrows to each target and touch it with your hand. Where the path splits, pick either target";
                                                                                               });

        ComputePracticeMenuValue6(inputTransform, "ARROWS", 1430f, 206f, 120f, 110f, 26f, () =>
                                                                                          {
                                                                                              return themeColor5;
                                                                                          }, (TextAlignmentOptions)516, true, 2f);

        RunEncoder(inputTransform, 1850f, GetValue5f(206f, 110f, 72f), () => routePageState.practiceMenu.settings.GuideLine.Value, value =>
                                                                                                                                   {
                                                                                                                                       routePageState.practiceMenu.settings.GuideLine.Value = value;
                                                                                                                                   }, () =>
                                                                                                                                      {
                                                                                                                                          return "Arrows of light from you to the next target, ring or hoop";
                                                                                                                                      });

        float num  = 584f;
        float num2 = 317f;
        for (int num3 = 0; num3 < stringArray2.Length; num3++)
        {
            PracticeMenuCallbackState13 routeCardState = new();
            routeCardState.practiceMenuCallbackState12 = routePageState;
            routeCardState.selectedIndex               = num3;
            float num4 = 60f  + num3 % 3 * (num  + 24f);
            float num5 = 332f + num3 / 3 * (num2 + 24f);
            routeCardState.themeColor = colorArray[num3];
            ComputePracticeMenuValue3(inputTransform, "Route card", num4, num5, num, num2, 26f, () =>
                                                                                                {
                                                                                                    return !routeCardState.CheckPracticeMenuState() ? themeColor2 : GetA(Color.Lerp(themeColor2, CurrentColor, 0.22f), themeColor2.a);
                                                                                                }, () =>
                                                                                                   {
                                                                                                       return !routeCardState.CheckPracticeMenuState() ? CurrentColor3 : CurrentColor;
                                                                                                   });

            ComputePracticeMenuValue4(inputTransform, "Level", num4 + 24f, num5 + 22f, 170f, 42f, PracticeUiResources.sprite9, 14f, () =>
                                                                                                                                    {
                                                                                                                                        return routeCardState.themeColor;
                                                                                                                                    });

            ComputePracticeMenuValue6(inputTransform, stringArray2[num3], num4 + 24f, num5 + 22f, 170f, 42f, 22f, () =>
                                                                                                                  {
                                                                                                                      return GetValue2126f(routeCardState.themeColor);
                                                                                                                  }, (TextAlignmentOptions)514, true, 3f);

            TMP_Text capturedLabelText = AddResult3(inputTransform, () =>
                                                                    {
                                                                        string text = routeCardState.practiceMenuCallbackState12.targetGame.TreeBest(routeCardState.selectedIndex);

                                                                        return text == null ? "NOT PLAYED YET" : PracticeMenuCallbackState13.BuildPracticeMenuText8("BEST ", text, routeCardState.practiceMenuCallbackState12.targetGame.TreeMedal(routeCardState.selectedIndex) >= 1 ? PracticeMenuCallbackState13.BuildPracticeMenuText7(" · ", PracticeMenuCallbackState13.GetToUpperInvariant(Packs.MedalName(routeCardState.practiceMenuCallbackState12.targetGame.TreeMedal(routeCardState.selectedIndex)))) : "");
                                                                    }, num4 + num - 24f - 320f, num5 + 22f, 320f, 42f, 22f, () =>
                                                                                                                            {
                                                                                                                                return routeCardState.practiceMenuCallbackState12.targetGame.TreeMedal(routeCardState.selectedIndex) < 1 ? routeCardState.practiceMenuCallbackState12.targetGame.TreeBest(routeCardState.selectedIndex) == null ? themeColor5 : themeColor4 : Packs.MedalColour(routeCardState.practiceMenuCallbackState12.targetGame.TreeMedal(routeCardState.selectedIndex));
                                                                                                                            }, (TextAlignmentOptions)516, true);

            SetEnableAutoSizing(capturedLabelText, true);
            SetFontSizeMax(capturedLabelText, 22f);
            SetFontSizeMin(capturedLabelText, 15f);
            TMP_Text capturedLabelText2 = AddResult3(inputTransform, () => PracticeMenuCallbackState13.GetToUpperInvariant(routeCardState.practiceMenuCallbackState12.targetGame.TreeAt(routeCardState.selectedIndex)?.Name ?? TreeRoutes.Kinds[routeCardState.selectedIndex].Name), num4 + 24f, num5 + 74f, num - 48f, 52f, 38f, () =>
                                                                                                                                                                                                                                                                                                                                  {
                                                                                                                                                                                                                                                                                                                                      return themeColor4;
                                                                                                                                                                                                                                                                                                                                  }, (TextAlignmentOptions)513, true);

            SetEnableAutoSizing(capturedLabelText2, true);
            SetFontSizeMax(capturedLabelText2, 38f);
            SetFontSizeMin(capturedLabelText2, 24f);
            TMP_Text capturedLabelText3 = AddResult3(inputTransform, () => !routeCardState.practiceMenuCallbackState12.targetGame.TreeIsMadeForHere(routeCardState.selectedIndex) ? stringArray3[routeCardState.selectedIndex] : stringArray4[routeCardState.selectedIndex], num4 + 24f, num5 + 128f, num - 48f, 60f, 21f, () =>
                                                                                                                                                                                                                                                                                                                           {
                                                                                                                                                                                                                                                                                                                               return themeColor5;
                                                                                                                                                                                                                                                                                                                           }, (TextAlignmentOptions)257);

            SetTextWrappingMode(capturedLabelText3, (TextWrappingModes)1);
            SetEnableAutoSizing(capturedLabelText3, true);
            SetFontSizeMax(capturedLabelText3, 21f);
            SetFontSizeMin(capturedLabelText3, 14f);
            TMP_Text capturedLabelText4 = AddResult3(inputTransform, () =>
                                                                     {
                                                                         return PracticeMenuCallbackState13.BuildPracticeMenuText7(GetMax(routeCardState.practiceMenuCallbackState12.targetGame.TreeAt(routeCardState.selectedIndex)), routeCardState.practiceMenuCallbackState12.targetGame.TreeGold(routeCardState.selectedIndex) > 0f ? PracticeMenuCallbackState13.BuildPracticeMenuText7(" · GOLD ", PracticeMenuCallbackState13.GetReplace(PracticeMenuCallbackState13.GetReplace(Trainer.Clock(routeCardState.practiceMenuCallbackState12.targetGame.TreeGold(routeCardState.selectedIndex)), ".00", ""), ".50", ".5")) : "");
                                                                     }, num4 + 24f, num5 + 192f, num - 48f, 32f, 21f, () =>
                                                                                                                      {
                                                                                                                          return routeCardState.themeColor;
                                                                                                                      }, (TextAlignmentOptions)513, true);

            SetEnableAutoSizing(capturedLabelText4, true);
            SetFontSizeMax(capturedLabelText4, 21f);
            SetFontSizeMin(capturedLabelText4, 14f);
            float capturedElapsedTime  = num5 + num2 - 86f;
            float capturedElapsedTime2 = 64f;
            float capturedElapsedTime3 = 230f;
            float num6                 = 250f;
            AddResult(inputTransform, PracticeMenuElementKind.Toggle, num4 + 24f, capturedElapsedTime, capturedElapsedTime3, capturedElapsedTime2, "\ue707", "SHOW ME", () =>
                                                                                                                                                                        {
                                                                                                                                                                            routeCardState.practiceMenuCallbackState12.practiceMenu.settings.TreeRoutePick.Value = routeCardState.selectedIndex;
                                                                                                                                                                            TreeRoute treeRoute = routeCardState.practiceMenuCallbackState12.targetGame.TreeAt(routeCardState.selectedIndex);
                                                                                                                                                                            routeCardState.practiceMenuCallbackState12.practiceMenu.UpdatePracticeMenuState4(treeRoute == null ? "No trees or platforms to make a route from here" : PracticeMenuCallbackState13.BuildPracticeMenuText8("Look around: the numbers show where ", PracticeMenuCallbackState13.GetToLowerInvariant(treeRoute.Name), " goes"));
                                                                                                                                                                        }, () => routeCardState.practiceMenuCallbackState12.practiceMenu.settings.TreeRoutePick.Value == routeCardState.selectedIndex, () =>
                                                                                                                                                                                                                                                                                                       {
                                                                                                                                                                                                                                                                                                           return "Shows this route's targets round you, numbered, while this page is open";
                                                                                                                                                                                                                                                                                                       }, true, 24f);

            PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Primary, num4 + num - 24f - num6, capturedElapsedTime, num6, capturedElapsedTime2, "\ue768", "PLAY", () =>
                                                                                                                                                                                               {
                                                                                                                                                                                                   if (routeCardState.CheckPracticeMenuState2())
                                                                                                                                                                                                   {
                                                                                                                                                                                                       routeCardState.practiceMenuCallbackState12.practiceMenu.UpdatePracticeMenuState4(routeCardState.practiceMenuCallbackState12.targetGame.StopByUser());
                                                                                                                                                                                                   }
                                                                                                                                                                                                   else
                                                                                                                                                                                                   {
                                                                                                                                                                                                       string capturedDisplayText = routeCardState.practiceMenuCallbackState12.practiceMenu.trainer.StartTreeRoute(routeCardState.selectedIndex);
                                                                                                                                                                                                       if (!routeCardState.practiceMenuCallbackState12.targetGame.Active)
                                                                                                                                                                                                       {
                                                                                                                                                                                                           routeCardState.practiceMenuCallbackState12.practiceMenu.UpdatePracticeMenuState4(capturedDisplayText);
                                                                                                                                                                                                       }
                                                                                                                                                                                                       else
                                                                                                                                                                                                       {
                                                                                                                                                                                                           routeCardState.practiceMenuCallbackState12.practiceMenu.callback();
                                                                                                                                                                                                       }
                                                                                                                                                                                                   }
                                                                                                                                                                                               }, null, () =>
                                                                                                                                                                                                        {
                                                                                                                                                                                                            return "Starts a 3-2-1, then puts the hologram away. Touch the targets in order";
                                                                                                                                                                                                        }, true, 26f);

            items4.Add((@class.labelText2, () => !routeCardState.CheckPracticeMenuState2() ? "PLAY" : "STOP"));
            items4.Add((@class.labelText, () =>
                                          {
                                              string result = !PracticeMenuCallbackState13.AreEqual(PracticeUiResources.tMP_FontAsset3, null) ? !routeCardState.CheckPracticeMenuState2() ? "\ue768" : "\ue71a" : "";

                                              return result;
                                          }));
        }
    }

    private static string GetMax(TreeRoute inputTreeRoute)
    {
        if (inputTreeRoute == null)
        {
            return "NO TREES OR PLATFORMS HERE TO MAKE IT FROM";
        }

        float num   = AreDifferent(GetInstance(), null) ? Mathf.Max(0.2f, GetScale(GetInstance())) : 1f;
        int   forks = inputTreeRoute.Forks;

        return GetToUpperInvariant(Concat(new string[6]
        {
                inputTreeRoute.Steps.Count.ToString(),
                " targets · ",
                forks == 0 ? "no splits" : BuildPracticeMenuText19(forks.ToString(), forks == 1 ? " split" : " splits"),
                " · about ",
                Mathf.RoundToInt(inputTreeRoute.Length / num).ToString(),
                " m",
        }));
    }

    private static float ComputePracticeMenuValue11(int inputIndex) => 206f + inputIndex * 98f;

    private void AddState3(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, Func<int> inputFuncInt, Action<int> inputActionInt, string inputText, Func<bool> inputFuncBool, Func<string> inputFuncString, Func<string> inputFuncString2, string inputText2)
    {
        UpdatePracticeMenuState9(inputTransform, 1578f, GetValue5f(inputValue, inputValue2, inputValue3), 165f, inputValue3, new string[3] { "SHORT", "MEDIUM", "WHOLE MAP", }, num => inputFuncInt() == num, inputActionInt);
        float elapsedTime = -1f;
        PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Plain, 1590f, GetValue5f(inputValue, inputValue2, inputValue3), 260f, inputValue3, "\ue8b1", inputText, () =>
                                                                                                                                                                                              {
                                                                                                                                                                                                  if (inputFuncBool() && PracticeMenuCallbackState14.GetUnscaledTime() >= elapsedTime)
                                                                                                                                                                                                  {
                                                                                                                                                                                                      elapsedTime = PracticeMenuCallbackState14.GetUnscaledTime() + 3f;
                                                                                                                                                                                                      UpdatePracticeMenuState4(inputFuncString());
                                                                                                                                                                                                  }
                                                                                                                                                                                                  else
                                                                                                                                                                                                  {
                                                                                                                                                                                                      elapsedTime = -1f;
                                                                                                                                                                                                      UpdatePracticeMenuState4(inputFuncString2());
                                                                                                                                                                                                  }
                                                                                                                                                                                              }, null, () => inputText2, true, 24f);

        items4.Add((@class.labelText2, () => !(PracticeMenuCallbackState14.GetUnscaledTime() < elapsedTime) ? inputText : "PRESS AGAIN"));
    }

    private static string Clamp(int inputIndex)
    {
        if (inputIndex < 2)
        {
            return BuildPracticeMenuText20("within ", Settings.RandomReach[Mathf.Clamp(inputIndex, 0, 2)].ToString(), " m");
        }

        return "anywhere on the map";
    }

    private void SetModeState(Transform inputTransform)
    {
        float num  = 66f;
        float num2 = 96f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(0), num2, "MODE", () => trainer.Mode switch
                                                                                                     {
                                                                                                             1     => "Loops: every time you come back round to the start ring is a lap",
                                                                                                             2     => "Start and stop the clock yourself from Home",
                                                                                                             var _ => "From the start ring to the finish ring, through the checkpoints",
                                                                                                     });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(0), num2, num), 230f, num, new string[3] { "ROUTE", "LAPS", "STOPWATCH", }, num3 => trainer.Mode == num3, mode =>
                                                                                                                                                                                                        {
                                                                                                                                                                                                            trainer.SetMode(mode);
                                                                                                                                                                                                        });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(1), num2, "ROUTE", () =>
                                                                                                {
                                                                                                    return "Each route keeps its own rings, best times and ghosts";
                                                                                                });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(1), num2, num), 130f, num, new string[3] { "1", "2", "3", }, num3 => trainer.Slot == num3, slot =>
                                                                                                                                                                                         {
                                                                                                                                                                                             trainer.SetSlot(slot);
                                                                                                                                                                                         });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(2), num2, "START RING", () => !trainer.Route.hasStart ? "Not placed yet" : trainer.StartInfo);
        UpdatePracticeMenuState12(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(2), num2, num), num, "\ue707", "GO TO START", () =>
                                                                                                                                             {
                                                                                                                                                 UpdatePracticeMenuState4(trainer.GoToStart());
                                                                                                                                             }, () =>
                                                                                                                                                {
                                                                                                                                                    return "Moves you back to the start ring";
                                                                                                                                                }, "\ue707", "PLACE HERE", () =>
                                                                                                                                                                           {
                                                                                                                                                                               UpdatePracticeMenuState4(trainer.PlaceStart());
                                                                                                                                                                           }, () =>
                                                                                                                                                                              {
                                                                                                                                                                                  return "Puts the start ring where your head is";
                                                                                                                                                                              });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(3), num2, "FINISH RING", () => trainer.FinishInfo);
        UpdatePracticeMenuState12(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(3), num2, num), num, "\ue8bb", "REMOVE", () =>
                                                                                                                                        {
                                                                                                                                            UpdatePracticeMenuState4(trainer.ClearFinish());
                                                                                                                                        }, () =>
                                                                                                                                           {
                                                                                                                                               return "Takes the finish ring away";
                                                                                                                                           }, "\ue7c1", "PLACE HERE", () =>
                                                                                                                                                                      {
                                                                                                                                                                          UpdatePracticeMenuState4(trainer.PlaceFinish());
                                                                                                                                                                      }, () =>
                                                                                                                                                                         {
                                                                                                                                                                             return "Puts the finish ring where your head is";
                                                                                                                                                                         });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(4), num2, "CHECKPOINTS", () => trainer.CheckpointInfo);
        AddResult2(inputTransform, 1240f, GetValue5f(ComputePracticeMenuValue11(4), num2, num), 300f, num, "\ue8bb", "REMOVE ALL", trainer.ClearCheckpoints, "Takes every checkpoint away");
        AddResult(inputTransform, PracticeMenuElementKind.Plain, 1550f, GetValue5f(ComputePracticeMenuValue11(4), num2, num), 300f, num, "\ue710", "ADD HERE", () =>
                                                                                                                                                               {
                                                                                                                                                                   UpdatePracticeMenuState4(trainer.AddCheckpoint());
                                                                                                                                                               }, null, () =>
                                                                                                                                                                        {
                                                                                                                                                                            return "Adds the next checkpoint where your head is";
                                                                                                                                                                        }, true, 24f);

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(5), num2, "CHECKPOINT TIMES", () =>
                                                                                                           {
                                                                                                               return "Compare each checkpoint with your best run or your last one";
                                                                                                           });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(5), num2, num), 200f, num, new string[3] { "OFF", "VS BEST", "VS LAST", }, num3 => settings.Splits.Value == num3, value =>
                                                                                                                                                                                                                {
                                                                                                                                                                                                                    settings.Splits.Value = value;
                                                                                                                                                                                                                });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(6), num2, "RANDOM ROUTE", () =>
                                                                                                       {
                                                                                                           int    num3 = Settings.RandomRings[Mathf.Clamp(settings.RouteSize.Value, 0, 2)];
                                                                                                           string text = Clamp(settings.RouteSize.Value);

                                                                                                           return trainer.Mode != 1 ? BuildPracticeMenuText21(num3.ToString(), " checkpoints and a finish ", text, ", starting where you stand") : Concat(new string[5]
                                                                                                           {
                                                                                                                   "A loop of ",
                                                                                                                   num3.ToString(),
                                                                                                                   " rings ",
                                                                                                                   text,
                                                                                                                   ", starting where you stand",
                                                                                                           });
                                                                                                       });

        AddState3(inputTransform, ComputePracticeMenuValue11(6), num2, num, () => settings.RouteSize.Value, value =>
                                                                                                            {
                                                                                                                settings.RouteSize.Value = value;
                                                                                                            }, "MAKE ROUTE", () => trainer.Route.hasStart, () =>
                                                                                                                                                           {
                                                                                                                                                               return BuildPracticeMenuText19("Press again to replace route ", (trainer.Slot + 1).ToString());
                                                                                                                                                           }, trainer.MakeRandomRoute, "Makes a new route from where you stand");

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(7), num2, "CLEAR ROUTE", () =>
                                                                                                      {
                                                                                                          return "Removes this route's rings, times, ghosts and placed targets";
                                                                                                      });

        AddResult2(inputTransform, 1550f, GetValue5f(ComputePracticeMenuValue11(7), num2, num), 300f, num, "\ue777", "CLEAR ROUTE", trainer.ClearRoute, "Removes everything on this route (press twice)");
    }

    private void AddState4(Transform inputTransform)
    {
        float num = 72f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(0), 110f, "RACE A GHOST", () =>
                                                                                                      {
                                                                                                          return "A see-through copy of a past run starts with you";
                                                                                                      });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue9(0), 110f, num), () => settings.Race.Value, value =>
                                                                                                                          {
                                                                                                                              settings.Race.Value = value;
                                                                                                                          });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(1), 110f, "RACE AGAINST", () => trainer.Mode != 1 ? "Your best run, or the one you just did" : "Your best lap, or the lap you just did");
        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue9(1), 110f, num), 230f, num, new string[2] { "YOUR BEST", "LAST RUN", }, num2 => settings.Against.Value == num2, value =>
                                                                                                                                                                                                            {
                                                                                                                                                                                                                settings.Against.Value = value;
                                                                                                                                                                                                            });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(2), 110f, "LOOK", () =>
                                                                                              {
                                                                                                  return "How the ghost is drawn";
                                                                                              });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue9(2), 110f, num), 230f, num, new string[3] { "SEE-THROUGH", "SOLID", "HANDS", }, num2 => settings.Look.Value == num2, value =>
                                                                                                                                                                                                                 {
                                                                                                                                                                                                                     settings.Look.Value = value;
                                                                                                                                                                                                                 });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(3), 110f, "GHOST SPEED", () =>
                                                                                                     {
                                                                                                         return "Slow it down to learn a route. The gap only shows at 1x";
                                                                                                     });

        AddState2(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue9(3), 110f, num), num, 0.5f, 1.5f, 0.25f, () => settings.GhostSpeed.Value, value =>
                                                                                                                                                       {
                                                                                                                                                           settings.GhostSpeed.Value = value;
                                                                                                                                                       }, num2 =>
                                                                                                                                                          {
                                                                                                                                                              return PracticeMenuCallbackState.BuildPracticeMenuText73(num2.ToString("0.00"), "x");
                                                                                                                                                          });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(4), 110f, "GHOST TRAIL", () =>
                                                                                                     {
                                                                                                         return "A line along the ghost's whole route";
                                                                                                     });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue9(4), 110f, num), () => settings.Trail.Value, value =>
                                                                                                                           {
                                                                                                                               settings.Trail.Value = value;
                                                                                                                           });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(5), 110f, "WATCH YOUR LAST RUN", () =>
                                                                                                             {
                                                                                                                 return "The ghost replays it, without the clock";
                                                                                                             });

        PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Plain, 1510f, GetValue5f(ComputePracticeMenuValue9(5), 110f, num), 340f, num, "\ue890", "WATCH", () =>
                                                                                                                                                                                       {
                                                                                                                                                                                           UpdatePracticeMenuState4(trainer.Watch());
                                                                                                                                                                                       }, null, () =>
                                                                                                                                                                                                {
                                                                                                                                                                                                    return "The ghost replays your last run";
                                                                                                                                                                                                }, true, 24f);

        items4.Add((@class.labelText2, () => !trainer.Watching ? "WATCH" : "STOP WATCHING"));
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue9(6), 110f, "SAVED GHOSTS", () => trainer.GhostInfo);
        AddResult2(inputTransform, 1550f, GetValue5f(ComputePracticeMenuValue9(6), 110f, num), 300f, num, "\ue8bb", "DELETE", trainer.DeleteGhosts, "Deletes this route's saved ghosts (the times stay)");
    }

    private void AddState5(Transform inputTransform, Func<bool> inputFuncBool, Func<string> inputFuncString, Func<string> inputFuncString2, Func<string> inputFuncString3, Func<string> inputFuncString4, Func<string> inputFuncString5, string inputText)
    {
        float num = 1356f;
        ComputePracticeMenuValue3(inputTransform, "Launch", 60f, 206f, num, 150f, 22f);
        ComputePracticeMenuValue5(inputTransform, "Launch mark", 90f, 218f, 60f, 4f, () =>
                                                                                     {
                                                                                         return CurrentColor;
                                                                                     });

        AddResult3(inputTransform, () => !inputFuncBool() ? "BEST" : "PLAYING NOW", 90f, 228f, 400f, 34f, 22f, () =>
                                                                                                               {
                                                                                                                   return themeColor5;
                                                                                                               }, (TextAlignmentOptions)513, true);

        AddResult3(inputTransform, () => PracticeMenuCallbackState15.GetToUpperInvariant(inputFuncBool() ? inputFuncString() : inputFuncString2()), 88f, 258f, num - 56f, 62f, 54f, () =>
                                                                                                                                                                                    {
                                                                                                                                                                                        return themeColor4;
                                                                                                                                                                                    }, (TextAlignmentOptions)513, true);

        TMP_Text capturedLabelText = AddResult3(inputTransform, () => PracticeMenuCallbackState15.GetToUpperInvariant(inputFuncString3()), 90f, 316f, num - 60f, 30f, 20f, () =>
                                                                                                                                                                           {
                                                                                                                                                                               return themeColor5;
                                                                                                                                                                           }, (TextAlignmentOptions)513, true);

        SetEnableAutoSizing(capturedLabelText, true);
        SetFontSizeMax(capturedLabelText, 20f);
        SetFontSizeMin(capturedLabelText, 13f);
        PracticeMenuHelper @class = AddResult(inputTransform, PracticeMenuElementKind.Primary, 60f + num + 24f, 206f, 420f, 150f, "\ue768", "START", () =>
                                                                                                                                                     {
                                                                                                                                                         if (inputFuncBool())
                                                                                                                                                         {
                                                                                                                                                             UpdatePracticeMenuState4(inputFuncString5());
                                                                                                                                                         }
                                                                                                                                                         else
                                                                                                                                                         {
                                                                                                                                                             string capturedDisplayText = inputFuncString4();
                                                                                                                                                             if (inputFuncBool())
                                                                                                                                                             {
                                                                                                                                                                 callback();
                                                                                                                                                             }
                                                                                                                                                             else
                                                                                                                                                             {
                                                                                                                                                                 UpdatePracticeMenuState4(capturedDisplayText);
                                                                                                                                                             }
                                                                                                                                                         }
                                                                                                                                                     }, null, () => inputText, false, 34f);

        items4.Add((@class.labelText2, () => !inputFuncBool() ? "START" : "STOP"));
        items4.Add((@class.labelText, () =>
                                      {
                                          string result = !PracticeMenuCallbackState15.AreEqual(PracticeUiResources.tMP_FontAsset3, null) ? inputFuncBool() ? "\ue71a" : "\ue768" : "";

                                          return result;
                                      }));
    }

    private void AddTargetHereState(Transform inputTransform)
    {
        PracticeMenuCallbackState16 targetPageState = new();
        targetPageState.practiceMenu = this;
        targetPageState.targetGame   = trainer.Targets;
        AddState5(inputTransform, () => targetPageState.targetGame.Active, () => targetPageState.targetGame.Clock(PracticeMenuCallbackState16.GetTime()), () => targetPageState.targetGame.BestText, targetPageState.targetGame.Describe, trainer.StartTargets, targetPageState.targetGame.StopByUser, "Starts a 3-2-1, then puts the hologram away so you can play");
        float num = 66f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(0), 100f, "MODE", () => targetPageState.CheckPracticeMenuState2() ? "Tree routes are clear all, one step at a time" : targetPageState.practiceMenu.settings.TargetMode.Value switch
                                                                                                                                                                                                   {
                                                                                                                                                                                                           1     => "Break as many as you can in 60 seconds",
                                                                                                                                                                                                           2     => "They vanish fast. Miss 3 and it's over",
                                                                                                                                                                                                           3     => "One lights up within reach. Hit it fast, 10 times",
                                                                                                                                                                                                           var _ => "Break every target as fast as you can",
                                                                                                                                                                                                   });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(0), 100f, num), 200f, num, new string[4] { "CLEAR ALL", "60 S RUSH", "ENDLESS", "REACTION", }, num2 => targetPageState.practiceMenu.settings.TargetMode.Value == num2, value =>
                                                                                                                                                                                                                                                                     {
                                                                                                                                                                                                                                                                         targetPageState.practiceMenu.settings.TargetMode.Value = value;
                                                                                                                                                                                                                                                                     });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(1), 100f, "LAYOUT", () =>
                                                                                                 {
                                                                                                     string result = !targetPageState.CheckPracticeMenuState() ? targetPageState.CheckPracticeMenuState2() ? "Up in the trees and on the platforms. A fork shows two targets: either one counts" : "New random spots near you every game" : PracticeMenuCallbackState16.BuildPracticeMenuText7(targetPageState.targetGame.OwnCount.ToString(), " placed on route ", (targetPageState.practiceMenu.trainer.Slot + 1).ToString(), ", shown while this page is open");

                                                                                                     return result;
                                                                                                 });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(1), 100f, num), 220f, num, new string[3] { "AROUND YOU", "YOUR OWN", "TREE ROUTES", }, num2 => targetPageState.practiceMenu.settings.TargetLayout.Value == num2, value =>
                                                                                                                                                                                                                                                               {
                                                                                                                                                                                                                                                                   targetPageState.practiceMenu.settings.TargetLayout.Value = value;
                                                                                                                                                                                                                                                               });

        Transform capturedTargetTransform = AddResult4(inputTransform, "Tree routes", () => targetPageState.practiceMenu.settings.TargetLayout.Value == 2);
        UpdatePracticeMenuState11(capturedTargetTransform, ComputePracticeMenuValue10(2), 100f, "ROUTE", () =>
                                                                                                         {
                                                                                                             return PracticeMenuCallbackState16.BuildPracticeMenuText8(targetPageState.targetGame.RouteInfo, ". Shown while this page is open");
                                                                                                         });

        UpdatePracticeMenuState9(capturedTargetTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(2), 100f, num), 96f, num, new string[6] { "1", "2", "3", "4", "5", "6", }, num2 => targetPageState.practiceMenu.settings.TreeRoutePick.Value == num2, value =>
                                                                                                                                                                                                                                                             {
                                                                                                                                                                                                                                                                 targetPageState.practiceMenu.settings.TreeRoutePick.Value = value;
                                                                                                                                                                                                                                                             }, () =>
                                                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                                                    return "The same six as on the Routes page";
                                                                                                                                                                                                                                                                });

        Transform capturedTargetTransform2 = AddResult4(inputTransform, "Around you", () => !targetPageState.CheckPracticeMenuState() && !targetPageState.CheckPracticeMenuState2());
        UpdatePracticeMenuState11(capturedTargetTransform2, ComputePracticeMenuValue10(2), 100f, "TARGETS", () => targetPageState.practiceMenu.settings.TargetMode.Value != 0 ? "Only used by Clear all" : "How many to break");
        AddState2(capturedTargetTransform2, 1850f, GetValue5f(ComputePracticeMenuValue10(2), 100f, num), num, 3f, 30f, 1f, () => targetPageState.practiceMenu.settings.TargetCount.Value, num2 =>
                                                                                                                                                                                          {
                                                                                                                                                                                              targetPageState.practiceMenu.settings.TargetCount.Value = Mathf.RoundToInt(num2);
                                                                                                                                                                                          }, num2 => Mathf.RoundToInt(num2).ToString());

        Transform capturedTargetTransform3 = AddResult4(inputTransform, "Your own", () => targetPageState.practiceMenu.settings.TargetLayout.Value == 1);
        UpdatePracticeMenuState11(capturedTargetTransform3, ComputePracticeMenuValue10(2), 100f, "YOUR TARGETS", () =>
                                                                                                                 {
                                                                                                                     return "Placed where your head is, broken in this order";
                                                                                                                 });

        AddResult2(capturedTargetTransform3, 1260f, GetValue5f(ComputePracticeMenuValue10(2), 100f, num), 290f, num, "\ue8bb", "REMOVE ALL", targetPageState.targetGame.ClearOwn, "Takes away the targets you placed");
        AddResult(capturedTargetTransform3, PracticeMenuElementKind.Plain, 1560f, GetValue5f(ComputePracticeMenuValue10(2), 100f, num), 290f, num, "\ue710", "ADD HERE", () =>
                                                                                                                                                                         {
                                                                                                                                                                             targetPageState.practiceMenu.UpdatePracticeMenuState4(targetPageState.practiceMenu.trainer.AddTargetHere());
                                                                                                                                                                         }, null, () =>
                                                                                                                                                                                  {
                                                                                                                                                                                      return "Places a target where your head is";
                                                                                                                                                                                  }, true, 24f);

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(3), 100f, "SIZE", () =>
                                                                                               {
                                                                                                   return "Smaller targets need more precise hands";
                                                                                               });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(3), 100f, num), 190f, num, new string[3] { "SMALL", "NORMAL", "BIG", }, num2 => targetPageState.practiceMenu.settings.TargetSize.Value == num2, value =>
                                                                                                                                                                                                                                              {
                                                                                                                                                                                                                                                  targetPageState.practiceMenu.settings.TargetSize.Value = value;
                                                                                                                                                                                                                                              });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(4), 100f, "AREA", () =>
                                                                                               {
                                                                                                   if (targetPageState.practiceMenu.settings.TargetMode.Value != 3)
                                                                                                   {
                                                                                                       if (targetPageState.practiceMenu.settings.TargetsWholeMap)
                                                                                                       {
                                                                                                           if (targetPageState.practiceMenu.settings.TargetMode.Value == 2)
                                                                                                           {
                                                                                                               return "Endless targets vanish too fast for the whole map: they use Far";
                                                                                                           }

                                                                                                           if (targetPageState.practiceMenu.settings.TargetMode.Value == 1)
                                                                                                           {
                                                                                                               return "New ones appear anywhere on the map within 30 m of you";
                                                                                                           }

                                                                                                           return "Spread over every part of the map you can get to";
                                                                                                       }

                                                                                                       return "How far from you they can appear: 6, 12 or 20 m, or the whole map";
                                                                                                   }

                                                                                                   return "Reaction targets are always within reach";
                                                                                               });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(4), 100f, num), 170f, num, new string[4] { "CLOSE", "MEDIUM", "FAR", "WHOLE MAP", }, num2 => targetPageState.practiceMenu.settings.TargetArea.Value == num2, value =>
                                                                                                                                                                                                                                                           {
                                                                                                                                                                                                                                                               targetPageState.practiceMenu.settings.TargetArea.Value = value;
                                                                                                                                                                                                                                                           });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(5), 100f, "EXTRAS", () =>
                                                                                                 {
                                                                                                     return "Moving: they drift. One at a time: the next appears after each hit";
                                                                                                 });

        AddResult(inputTransform, PracticeMenuElementKind.Toggle, 1240f, GetValue5f(ComputePracticeMenuValue10(5), 100f, num), 300f, num, null, "MOVING", () =>
                                                                                                                                                          {
                                                                                                                                                              targetPageState.practiceMenu.settings.TargetMoving.Value = !targetPageState.practiceMenu.settings.TargetMoving.Value;
                                                                                                                                                          }, () => targetPageState.practiceMenu.settings.TargetMoving.Value, () =>
                                                                                                                                                                                                                             {
                                                                                                                                                                                                                                 return "Targets drift back and forth";
                                                                                                                                                                                                                             }, false, 24f);

        AddResult(inputTransform, PracticeMenuElementKind.Toggle, 1550f, GetValue5f(ComputePracticeMenuValue10(5), 100f, num), 300f, num, null, "ONE AT A TIME", () =>
                                                                                                                                                                 {
                                                                                                                                                                     targetPageState.practiceMenu.settings.TargetChain.Value = !targetPageState.practiceMenu.settings.TargetChain.Value;
                                                                                                                                                                 }, () => targetPageState.practiceMenu.settings.TargetChain.Value, () =>
                                                                                                                                                                                                                                   {
                                                                                                                                                                                                                                       return "Clear all: the next target only appears after you break one";
                                                                                                                                                                                                                                   }, false, 24f);
    }

    private void FindMovesClipState(Transform inputTransform)
    {
        PracticeMenuCallbackState17 tagPageState = new();
        tagPageState.practiceMenu = this;
        tagPageState.tagGame      = trainer.Tag;
        AddState5(inputTransform, () => tagPageState.tagGame.Active, () => tagPageState.tagGame.Clock(PracticeMenuCallbackState17.GetTime()), () => tagPageState.tagGame.BestText, tagPageState.tagGame.Describe, trainer.StartTag, tagPageState.tagGame.StopByUser, "Starts a 3-2-1, then puts the hologram away so you can play");
        float num = 66f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(0), 100f, "BOTS", () => !tagPageState.CheckPracticeMenuState() ? "Tag every bot with your hand before time runs out" : "Stay untagged until the round runs out");
        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(0), 100f, num), 260f, num, new string[2] { "CHASE YOU", "RUN FROM YOU", }, num2 => tagPageState.practiceMenu.settings.TagRole.Value == num2, value =>
                                                                                                                                                                                                                                           {
                                                                                                                                                                                                                                               tagPageState.practiceMenu.settings.TagRole.Value = value;
                                                                                                                                                                                                                                           });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(1), 100f, "SKILL", () => tagPageState.tagGame.SkillHelp);
        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(1), 100f, num), 160f, num, new string[4] { "EASY", "NORMAL", "HARD", "PRO", }, num2 => tagPageState.practiceMenu.settings.TagSkill.Value == num2, value =>
                                                                                                                                                                                                                                                {
                                                                                                                                                                                                                                                    tagPageState.practiceMenu.settings.TagSkill.Value = value;
                                                                                                                                                                                                                                                });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(2), 100f, "HOW MANY", () =>
                                                                                                   {
                                                                                                       return "Bots at once";
                                                                                                   });

        AddState2(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(2), 100f, num), num, 1f, 4f, 1f, () => tagPageState.practiceMenu.settings.TagBots.Value, num2 =>
                                                                                                                                                                        {
                                                                                                                                                                            tagPageState.practiceMenu.settings.TagBots.Value = Mathf.RoundToInt(num2);
                                                                                                                                                                        }, num2 => Mathf.RoundToInt(num2).ToString());

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(3), 100f, "ROUND", () =>
                                                                                                {
                                                                                                    if (!tagPageState.practiceMenu.settings.TagEndless)
                                                                                                    {
                                                                                                        if (!tagPageState.CheckPracticeMenuState())
                                                                                                        {
                                                                                                            return "How long you have to tag them";
                                                                                                        }

                                                                                                        return "How long you have to stay away";
                                                                                                    }

                                                                                                    return tagPageState.CheckPracticeMenuState() ? "No end: chasers just keep coming. Tagged, they drop back and come again" : "No end: tag one and a new one runs off. Stop from here";
                                                                                                });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(3), 100f, num), 150f, num, new string[4] { "30 S", "60 S", "2 MIN", "NO END", }, num2 => tagPageState.practiceMenu.settings.TagRound.Value == num2, value =>
                                                                                                                                                                                                                                                  {
                                                                                                                                                                                                                                                      tagPageState.practiceMenu.settings.TagRound.Value = value;
                                                                                                                                                                                                                                                  });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(4), 100f, "YOUR MOVES", () =>
                                                                                                     {
                                                                                                         string result = tagPageState.practiceMenu.settings.TagMoves.Value ? tagPageState.practiceMenu.trainer.FindMovesClip() != null ? "Bots copy the arm swings from your saved runs" : "Finish a route run to give bots your moves. Until then they run in their own styles" : "Off: each bot has its own colour and runs in its own style, like real players";

                                                                                                         return result;
                                                                                                     });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(4), 100f, 72f), () => tagPageState.practiceMenu.settings.TagMoves.Value, value =>
                                                                                                                                                         {
                                                                                                                                                             tagPageState.practiceMenu.settings.TagMoves.Value = value;
                                                                                                                                                         });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue10(5), 100f, "CLOSE WARNING", () =>
                                                                                                        {
                                                                                                            return "Your controllers buzz when a chasing bot gets close";
                                                                                                        });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue10(5), 100f, 72f), () => tagPageState.practiceMenu.settings.TagWarn.Value, value =>
                                                                                                                                                        {
                                                                                                                                                            tagPageState.practiceMenu.settings.TagWarn.Value = value;
                                                                                                                                                        });
    }

    private void SaveHereState(Transform inputTransform)
    {
        Drills drills              = trainer.Drills;
        float  num                 = 66f;
        float  num2                = 96f;
        float  capturedElapsedTime = 72f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(0), num2, "SAVE SPOT", () => drills.SpotInfo);
        UpdatePracticeMenuState12(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(0), num2, num), num, "\ue73f", "GO BACK", () =>
                                                                                                                                         {
                                                                                                                                             UpdatePracticeMenuState4(drills.GoBack());
                                                                                                                                         }, () =>
                                                                                                                                            {
                                                                                                                                                return "Moves you back to your saved spot";
                                                                                                                                            }, "\ue707", "SAVE HERE", () =>
                                                                                                                                                                      {
                                                                                                                                                                          UpdatePracticeMenuState4(drills.SaveHere());
                                                                                                                                                                      }, () =>
                                                                                                                                                                         {
                                                                                                                                                                             return "Saves where your head is as your spot";
                                                                                                                                                                         });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(1), num2, "QUICK BUTTON", () => settings.QuickReturnMode != 0 ? "Tap it to go back to your spot, hold it 1 s to save a new one" : "Go back and save without opening this hologram");
        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(1), num2, num), 190f, num, new string[4] { "OFF", "STICK CLICK", "A TWICE", "B TWICE", }, num3 => settings.QuickReturnMode == num3, num3 =>
                                                                                                                                                                                                                                  {
                                                                                                                                                                                                                                      settings.QuickButton.Value        = num3;
                                                                                                                                                                                                                                      settings.QuickReturnEnabled.Value = num3 != 0;
                                                                                                                                                                                                                                  });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(2), num2, "FLOOR IS LAVA", () => drills.LavaInfo);
        AddResult(inputTransform, PracticeMenuElementKind.Plain, 1276f, GetValue5f(ComputePracticeMenuValue11(2), num2, num), 270f, num, "\ue7c1", "SET LINE", () =>
                                                                                                                                                               {
                                                                                                                                                                   UpdatePracticeMenuState4(drills.SetLavaHere());
                                                                                                                                                               }, null, () =>
                                                                                                                                                                        {
                                                                                                                                                                            return "Stand on the floor and press: the lava line goes just above it";
                                                                                                                                                                        }, true, 24f);

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(2), num2, capturedElapsedTime), () => settings.Lava.Value, value =>
                                                                                                                                           {
                                                                                                                                               settings.Lava.Value = value;
                                                                                                                                           }, () =>
                                                                                                                                              {
                                                                                                                                                  return "Touch anything below the line and you're sent back";
                                                                                                                                              });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(3), num2, "HOOP COURSE", () => drills.HoopInfo);
        AddResult2(inputTransform, 1036f, GetValue5f(ComputePracticeMenuValue11(3), num2, num), 250f, num, "\ue8bb", "REMOVE", drills.ClearHoops, "Takes away this route's hoops");
        AddResult(inputTransform, PracticeMenuElementKind.Plain, 1296f, GetValue5f(ComputePracticeMenuValue11(3), num2, num), 250f, num, "\ue710", "ADD HOOP", () =>
                                                                                                                                                               {
                                                                                                                                                                   string capturedDisplayText = drills.AddHoop();
                                                                                                                                                                   if (!settings.Hoops.Value)
                                                                                                                                                                   {
                                                                                                                                                                       settings.Hoops.Value = true;
                                                                                                                                                                   }

                                                                                                                                                                   UpdatePracticeMenuState4(capturedDisplayText);
                                                                                                                                                               }, null, () =>
                                                                                                                                                                        {
                                                                                                                                                                            return "Places a hoop where your head is, facing where you look";
                                                                                                                                                                        }, true, 24f);

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(3), num2, capturedElapsedTime), () => settings.Hoops.Value, value =>
                                                                                                                                            {
                                                                                                                                                settings.Hoops.Value = value;
                                                                                                                                            }, () =>
                                                                                                                                               {
                                                                                                                                                   return "Shows the hoops and times you through them";
                                                                                                                                               });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(4), num2, "RANDOM HOOPS", () =>
                                                                                                       {
                                                                                                           return PracticeMenuCallbackState18.BuildPracticeMenuText4(Settings.RandomHoops[Mathf.Clamp(settings.HoopSize.Value, 0, 2)].ToString(), " hoops ", Clamp(settings.HoopSize.Value), ", in order from where you are");
                                                                                                       });

        AddState3(inputTransform, ComputePracticeMenuValue11(4), num2, num, () => settings.HoopSize.Value, value =>
                                                                                                           {
                                                                                                               settings.HoopSize.Value = value;
                                                                                                           }, "MAKE HOOPS", () => trainer.Route.hoops.Count > 0, () =>
                                                                                                                                                                 {
                                                                                                                                                                     return PracticeMenuCallbackState18.BuildPracticeMenuText5("Press again to replace route ", (trainer.Slot + 1).ToString(), "'s hoops");
                                                                                                                                                                 }, () =>
                                                                                                                                                                    {
                                                                                                                                                                        string result = drills.MakeRandomHoops();
                                                                                                                                                                        if (trainer.Route.hoops.Count > 0 && !settings.Hoops.Value)
                                                                                                                                                                        {
                                                                                                                                                                            settings.Hoops.Value = true;
                                                                                                                                                                        }

                                                                                                                                                                        return result;
                                                                                                                                                                    }, "Makes a new hoop course from where you are");

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(5), num2, "JUMP METER", () => drills.JumpInfo);
        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(5), num2, capturedElapsedTime), () => settings.JumpMeter.Value, value =>
                                                                                                                                                {
                                                                                                                                                    settings.JumpMeter.Value = value;
                                                                                                                                                });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(6), num2, "HAND TAPS", () =>
                                                                                                    {
                                                                                                        return "A dot where each hand hits, fading after 4 seconds";
                                                                                                    });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(6), num2, capturedElapsedTime), () => settings.HandTaps.Value, value =>
                                                                                                                                               {
                                                                                                                                                   settings.HandTaps.Value = value;
                                                                                                                                               });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(7), num2, "SWING BEAT", () =>
                                                                                                     {
                                                                                                         return "A tick and a buzz on each beat to keep your swings even";
                                                                                                     });

        AddState2(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(7), num2, num), num, 50f, 200f, 10f, () => settings.SwingBpm.Value, num3 =>
                                                                                                                                                   {
                                                                                                                                                       settings.SwingBpm.Value = Mathf.RoundToInt(num3);
                                                                                                                                                   }, num3 => !(num3 <= 50.5f) ? PracticeMenuCallbackState.BuildPracticeMenuText73(Mathf.RoundToInt(num3).ToString(), " bpm") : "Off");
    }

    private void RemoveState(Transform inputTransform)
    {
        WallTrainer wallTrainer = trainer.Walls;
        float       num         = 66f;
        float       num2        = 96f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(0), num2, "SLOW MOTION", () => !SlowMo.Active ? "Everything runs slower. Your pushes stay as strong, so you hang in the air longer" : PracticeMenuCallbackState.BuildPracticeMenuText74("Running at ", SlowMo.Label, ". Bests, medals and stats are paused until it's off"));
        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(0), num2, num), 150f, num, SlowMo.Names, num3 => SlowMo.Pick == num3, num3 =>
                                                                                                                                                                    {
                                                                                                                                                                        SlowMo.Pick = num3;
                                                                                                                                                                        UpdatePracticeMenuState4(num3 == 0 ? "Back to full speed" : PracticeMenuCallbackState19.BuildPracticeMenuText3("Slow motion ", SlowMo.Names[num3], ". Bests and stats pause while it's on"));
                                                                                                                                                                    });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(1), num2, "WALL TRAINER", () => WallTrainer.HowTo(settings.WallKind.Value));
        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(1), num2, num), 220f, num, new string[3] { "VERTICAL", "LUCIO", "SLIP SLAP", }, num3 => settings.WallKind.Value == num3, value =>
                                                                                                                                                                                                                       {
                                                                                                                                                                                                                           settings.WallKind.Value = value;
                                                                                                                                                                                                                       });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(2), num2, "PRACTICE WALL", () => wallTrainer.Info);
        UpdatePracticeMenuState12(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(2), num2, num), num, "\ue8bb", "TAKE DOWN", () =>
                                                                                                                                           {
                                                                                                                                               UpdatePracticeMenuState4(wallTrainer.Remove());
                                                                                                                                           }, () =>
                                                                                                                                              {
                                                                                                                                                  return "Takes the practice wall away";
                                                                                                                                              }, "\ue710", "PUT UP HERE", () =>
                                                                                                                                                                          {
                                                                                                                                                                              UpdatePracticeMenuState4(wallTrainer.PlaceHere());
                                                                                                                                                                          }, () =>
                                                                                                                                                                             {
                                                                                                                                                                                 return "Puts the wall up just in front of you, facing the way you look";
                                                                                                                                                                             });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(3), num2, "LAST GO",    () => PracticeMenuCallbackState19.GetLength(wallTrainer.LastText) <= 0 ? "Hit the wall to start a go. It ends a second after your hands leave it" : wallTrainer.LastText);
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(4), num2, "YOUR BESTS", () => wallTrainer.BestsText);
        AddResult2(inputTransform, 1550f, GetValue5f(ComputePracticeMenuValue11(4), num2, num), 300f, num, "\ue777", "CLEAR BESTS", wallTrainer.ClearBests, "Clears your wall bests (press twice)");
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(5), num2, "MEDALS", () =>
                                                                                                 {
                                                                                                     return "Vertical and Lucio: bronze 3 m, silver 6 m, gold 10 m. Slip slap: 2, 4 and 7 m (your head above the floor)";
                                                                                                 });
    }

    private void UpdatePracticeMenuState14(Transform inputTransform)
    {
        float num  = 66f;
        float num2 = 96f;
        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(0), num2, "OPEN BUTTON", () =>
                                                                                                      {
                                                                                                          return "The controller button that opens this hologram";
                                                                                                      });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(0), num2, num), 120f, num, new string[4] { "X", "Y", "A", "B", }, num3 => settings.Button.Value == num3, value =>
                                                                                                                                                                                                       {
                                                                                                                                                                                                           settings.Button.Value = value;
                                                                                                                                                                                                       });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(1), num2, "PRESS TWICE", () =>
                                                                                                      {
                                                                                                          return "Press the button twice to open or close it";
                                                                                                      });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(1), num2, num), () => settings.DoublePress.Value, value =>
                                                                                                                                  {
                                                                                                                                      settings.DoublePress.Value = value;
                                                                                                                                  });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(2), num2, "WRIST WATCH", () =>
                                                                                                      {
                                                                                                          return "A watch on your left wrist. Tap it with your right finger to switch screens";
                                                                                                      });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(2), num2, num), () => settings.Wrist.Value, value =>
                                                                                                                            {
                                                                                                                                settings.Wrist.Value = value;
                                                                                                                            });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(3), num2, "WATCH FACE", () =>
                                                                                                     {
                                                                                                         return "Which way the watch screen faces on your wrist";
                                                                                                     });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(3), num2, num), 150f, num, new string[4] { "TOP", "TILTED", "SIDE", "INSIDE", }, num3 => settings.WatchFace.Value == num3, value =>
                                                                                                                                                                                                                         {
                                                                                                                                                                                                                             settings.WatchFace.Value = value;
                                                                                                                                                                                                                         });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(4), num2, "SPEED UNITS", () =>
                                                                                                      {
                                                                                                          return "How your speed is shown";
                                                                                                      });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(4), num2, num), 160f, num, new string[3] { "M/S", "KM/H", "MPH", }, num3 => settings.Units.Value == num3, value =>
                                                                                                                                                                                                        {
                                                                                                                                                                                                            settings.Units.Value = value;
                                                                                                                                                                                                        });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(5), num2, "RING SIZE", () =>
                                                                                                    {
                                                                                                        return "How close you need to get to a ring";
                                                                                                    });

        UpdatePracticeMenuState9(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(5), num2, num), 190f, num, new string[3] { "SMALL", "NORMAL", "BIG", }, num3 => settings.RingSize.Value == num3, value =>
                                                                                                                                                                                                               {
                                                                                                                                                                                                                   settings.RingSize.Value = value;
                                                                                                                                                                                                               });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(6), num2, "SOUNDS", () =>
                                                                                                 {
                                                                                                     return "Beeps for the start, checkpoints and finish";
                                                                                                 });

        RunEncoder(inputTransform, 1850f, GetValue5f(ComputePracticeMenuValue11(6), num2, num), () => settings.Sounds.Value, value =>
                                                                                                                             {
                                                                                                                                 settings.Sounds.Value = value;
                                                                                                                             });

        UpdatePracticeMenuState11(inputTransform, ComputePracticeMenuValue11(7), num2, "PUBLIC LOBBIES", () =>
                                                                                                         {
                                                                                                             return "Training turns itself off there. The watch stays, as just a watch";
                                                                                                         });

        AddResult3(inputTransform, () => PracticeMenuCallbackState.GetToUpperInvariant(PracticeLobbyPolicy.DisplayText), 1330f, ComputePracticeMenuValue11(7), 520f, num2, 30f, () =>
                                                                                                                                                                                {
                                                                                                                                                                                    return !PracticeLobbyPolicy.GetFalse ? PracticeTheme.themeColor4 : CurrentColor2;
                                                                                                                                                                                }, (TextAlignmentOptions)516, true);
    }

    private Color ComputePracticeMenuValue12() => GetA(CurrentColor, 0.35f + 0.35f * floatArray[0]);

    private Color LerpResult() => Color.Lerp(CurrentColor, Color.white, 0.3f * floatArray[0]);

    private Color LerpResult2() => Color.Lerp(CurrentColor, Color.white, 0.35f + 0.4f * floatArray[0]);

    private string BuildPracticeMenuText2() =>
            trainer.Mode switch
            {
                    1     => "Leave the start ring to start. Every time you come back round to it is a lap",
                    2     => "Switch to Route or Laps on the Timer page to use rings and ghosts",
                    var _ => "Leave the start ring to start the clock. Going back into it resets the run",
            };

    private string BuildPracticeMenuText3() => trainer.Packs.Progress;

    internal static float ComputePracticeMenuValue13(int inputIndex) => 60f + inputIndex * 608f;

    private string BuildPracticeMenuText4() => Trainer.Clock(trainer.RunTime);

    private string GetPhaseText() => trainer.PhaseText;

    private string GetBestText() => trainer.BestText;

    private string GetBestSub() => trainer.BestSub;

    private string GetGapText() => trainer.GapText;

    private Color GetGapColour() => trainer.GapColour;

    private string GetGapSub() => trainer.GapSub;

    private bool CheckPracticeMenuState() => trainer.Mode == 2;

    private void ToggleStopwatchState2() => UpdatePracticeMenuState4(CheckPracticeMenuState() ? trainer.ToggleStopwatch() : trainer.GoToStart());

    private string BuildPracticeMenuText5()
    {
        if (!CheckPracticeMenuState())
        {
            return "Moves you back to the start ring";
        }

        return "Starts or stops the stopwatch";
    }

    private string BuildPracticeMenuText6()
    {
        if (!CheckPracticeMenuState())
        {
            return "GO TO START";
        }

        if (trainer.StopwatchRunning)
        {
            return "STOP";
        }

        return "START";
    }

    private string BuildPracticeMenuText7()
    {
        if (!AreEqual(PracticeUiResources.tMP_FontAsset3, null))
        {
            if (CheckPracticeMenuState())
            {
                if (trainer.StopwatchRunning)
                {
                    return "\ue71a";
                }

                return "\ue768";
            }

            return "\ue707";
        }

        return "";
    }

    private void ResetRunState() => UpdatePracticeMenuState4(trainer.ResetRun());

    private void UpdatePracticeMenuState15()
    {
        settings.Race.Value = !settings.Race.Value;
        UpdatePracticeMenuState4(settings.Race.Value ? "Ghost on" : "Ghost off");
    }

    private bool CheckPracticeMenuState2() => settings.Race.Value;

    private void UpdatePracticeMenuState16() => UpdatePracticeMenuState4(trainer.Watch());

    private string BuildPracticeMenuText8()
    {
        if (!trainer.Watching)
        {
            return "WATCH LAST RUN";
        }

        return "STOP WATCHING";
    }

    private void PlaceStartState() => UpdatePracticeMenuState4(trainer.PlaceStart());

    private void AddCheckpointState() => UpdatePracticeMenuState4(trainer.Mode == 1 ? trainer.AddCheckpoint() : trainer.PlaceFinish());

    private string BuildPracticeMenuText9()
    {
        if (trainer.Mode != 1)
        {
            return "Puts the finish ring where your head is";
        }

        return "Adds the next checkpoint where your head is";
    }

    private string BuildPracticeMenuText10()
    {
        if (trainer.Mode != 1)
        {
            return "PLACE FINISH HERE";
        }

        return "ADD CHECKPOINT";
    }

    private string BuildPracticeMenuText11()
    {
        if (!AreEqual(PracticeUiResources.tMP_FontAsset3, null))
        {
            if (trainer.Mode == 1)
            {
                return "\ue710";
            }

            return "\ue7c1";
        }

        return "";
    }

    private string BuildPracticeMenuText12() =>
            GetToUpperInvariant(trainer.Mode switch
                                {
                                        2     => "Stopwatch",
                                        1     => BuildPracticeMenuText19("Laps · route ", (trainer.Slot + 1).ToString()),
                                        var _ => BuildPracticeMenuText19("Route ",        (trainer.Slot + 1).ToString()),
                                });

    private string BuildPracticeMenuText13() => GetToUpperInvariant(trainer.Mode == 2 ? "Start and stop it with the first tile" : trainer.RouteSummary);

    internal static bool GetTime(Stats.Report inputReport)
    {
        if (inputReport != null && inputReport.time > 0f)
        {
            return inputReport.score < 0;
        }

        return false;
    }

    private string BuildPracticeMenuText14() =>
            trainer.Mode switch
            {
                    1     => "Loops: every time you come back round to the start ring is a lap",
                    2     => "Start and stop the clock yourself from Home",
                    var _ => "From the start ring to the finish ring, through the checkpoints",
            };

    private bool CheckPracticeMenuState3(int inputIndex) => trainer.Mode == inputIndex;

    private void SetModeState2(int inputIndex) => trainer.SetMode(inputIndex);

    private bool CheckPracticeMenuState4(int inputIndex) => trainer.Slot == inputIndex;

    private void SetSlotState(int inputIndex) => trainer.SetSlot(inputIndex);

    private string BuildPracticeMenuText15()
    {
        if (!trainer.Route.hasStart)
        {
            return "Not placed yet";
        }

        return trainer.StartInfo;
    }

    private void UpdatePracticeMenuState17() => UpdatePracticeMenuState4(trainer.GoToStart());

    private void PlaceStartState2() => UpdatePracticeMenuState4(trainer.PlaceStart());

    private string GetFinishInfo() => trainer.FinishInfo;

    private void ClearFinishState() => UpdatePracticeMenuState4(trainer.ClearFinish());

    private void PlaceFinishState() => UpdatePracticeMenuState4(trainer.PlaceFinish());

    private string GetCheckpointInfo() => trainer.CheckpointInfo;

    private void AddCheckpointState2() => UpdatePracticeMenuState4(trainer.AddCheckpoint());

    private bool CheckPracticeMenuState5(int inputIndex) => settings.Splits.Value == inputIndex;

    private void UpdatePracticeMenuState18(int inputIndex) => settings.Splits.Value = inputIndex;

    private string ClampResult()
    {
        int    num  = Settings.RandomRings[Mathf.Clamp(settings.RouteSize.Value, 0, 2)];
        string text = Clamp(settings.RouteSize.Value);
        if (trainer.Mode != 1)
        {
            return BuildPracticeMenuText21(num.ToString(), " checkpoints and a finish ", text, ", starting where you stand");
        }

        return Concat(new string[5]
        {
                "A loop of ",
                num.ToString(),
                " rings ",
                text,
                ", starting where you stand",
        });
    }

    private int ComputePracticeMenuValue14() => settings.RouteSize.Value;

    private void UpdatePracticeMenuState19(int inputIndex) => settings.RouteSize.Value = inputIndex;

    private bool CheckPracticeMenuState6() => trainer.Route.hasStart;

    private string BuildPracticeMenuText16() => BuildPracticeMenuText19("Press again to replace route ", (trainer.Slot + 1).ToString());

    private bool CheckPracticeMenuState7() => settings.Race.Value;

    private void UpdatePracticeMenuState20(bool inputEnabled) => settings.Race.Value = inputEnabled;

    private string BuildPracticeMenuText17()
    {
        if (trainer.Mode != 1)
        {
            return "Your best run, or the one you just did";
        }

        return "Your best lap, or the lap you just did";
    }

    private bool CheckPracticeMenuState8(int inputIndex) => settings.Against.Value == inputIndex;

    private void UpdatePracticeMenuState21(int inputIndex) => settings.Against.Value = inputIndex;

    private bool CheckPracticeMenuState9(int inputIndex) => settings.Look.Value == inputIndex;

    private void UpdatePracticeMenuState22(int inputIndex) => settings.Look.Value = inputIndex;

    private float ComputePracticeMenuValue15() => settings.GhostSpeed.Value;

    private void UpdatePracticeMenuState23(float inputValue) => settings.GhostSpeed.Value = inputValue;

    private bool CheckPracticeMenuState10() => settings.Trail.Value;

    private void UpdatePracticeMenuState24(bool inputEnabled) => settings.Trail.Value = inputEnabled;

    private void UpdatePracticeMenuState25() => UpdatePracticeMenuState4(trainer.Watch());

    private string BuildPracticeMenuText18()
    {
        if (!trainer.Watching)
        {
            return "WATCH";
        }

        return "STOP WATCHING";
    }

    private string GetGhostInfo() => trainer.GhostInfo;

    private bool CheckPracticeMenuState11(int inputIndex) => settings.Button.Value == inputIndex;

    private void UpdatePracticeMenuState26(int inputIndex) => settings.Button.Value = inputIndex;

    private bool CheckPracticeMenuState12() => settings.DoublePress.Value;

    private void UpdatePracticeMenuState27(bool inputEnabled) => settings.DoublePress.Value = inputEnabled;

    private bool CheckPracticeMenuState13() => settings.Wrist.Value;

    private void UpdatePracticeMenuState28(bool inputEnabled) => settings.Wrist.Value = inputEnabled;

    private bool CheckPracticeMenuState14(int inputIndex) => settings.WatchFace.Value == inputIndex;

    private void UpdatePracticeMenuState29(int inputIndex) => settings.WatchFace.Value = inputIndex;

    private bool CheckPracticeMenuState15(int inputIndex) => settings.Units.Value == inputIndex;

    private void UpdatePracticeMenuState30(int inputIndex) => settings.Units.Value = inputIndex;

    private bool CheckPracticeMenuState16(int inputIndex) => settings.RingSize.Value == inputIndex;

    private void UpdatePracticeMenuState31(int inputIndex) => settings.RingSize.Value = inputIndex;

    private bool CheckPracticeMenuState17() => settings.Sounds.Value;

    private void UpdatePracticeMenuState32(bool inputEnabled) => settings.Sounds.Value = inputEnabled;

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetPivot(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.pivot = inputPosition;

    private static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static bool GetActiveInHierarchy(GameObject inputGameObject) => inputGameObject.activeInHierarchy;

    private static Vector3 GetInverseTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.InverseTransformPoint(inputPosition);

    private static Rect GetRect(RectTransform inputRectTransform) => inputRectTransform.rect;

    private static string GetToString(object inputInput) => inputInput.ToString();

    private static string BuildPracticeMenuText19(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static Vector2 GetSizeDelta(RectTransform inputRectTransform) => inputRectTransform.sizeDelta;

    private static Vector3 GetTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformPoint(inputPosition);

    private static bool GetIsNullOrEmpty(string inputText) => string.IsNullOrEmpty(inputText);

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

    private static bool AreDifferent2(string inputText, string inputText2) => inputText != inputText2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static RectTransform GetRectTransform(Graphic inputGraphic) => inputGraphic.rectTransform;

    private static Vector2 GetAnchoredPosition(RectTransform inputRectTransform) => inputRectTransform.anchoredPosition;

    private static void SetEnabled(Behaviour inputBehaviour, bool inputEnabled) => inputBehaviour.enabled = inputEnabled;

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static Color GetPixelBilinear(Texture2D inputTexture2D, float inputValue, float inputValue2) => inputTexture2D.GetPixelBilinear(inputValue, inputValue2);

    private static void SetTexture(RawImage inputRawImage, Texture inputTexture) => inputRawImage.texture = inputTexture;

    private static void SetPixels(Texture2D inputTexture2D, Color[] inputColorArray) => inputTexture2D.SetPixels(inputColorArray);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled) => inputTexture2D.Apply(inputEnabled);

    private static void SetEnableAutoSizing(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.enableAutoSizing = inputEnabled;

    private static float GetFontSize(TMP_Text inputTMP_Text) => inputTMP_Text.fontSize;

    private static void SetFontSizeMax(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMax = inputValue;

    private static void SetFontSizeMin(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMin = inputValue;

    private static double GetRound(double inputValue, int inputIndex) => Math.Round(inputValue, inputIndex);

    private static Vector4 GetBorder(Sprite inputSprite) => inputSprite.border;

    private static void SetType(Image inputImage, Image.Type inputType) => inputImage.type = inputType;

    private static void SetPixelsPerUnitMultiplier(Image inputImage, float inputValue) => inputImage.pixelsPerUnitMultiplier = inputValue;

    private static void SetFont(TMP_Text inputTMP_Text, TMP_FontAsset inputTMP_FontAsset) => inputTMP_Text.font = inputTMP_FontAsset;

    private static void SetFontSharedMaterial(TMP_Text inputTMP_Text, Material inputMaterial) => inputTMP_Text.fontSharedMaterial = inputMaterial;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetFontStyle(TMP_Text inputTMP_Text, FontStyles inputFontStyles) => inputTMP_Text.fontStyle = inputFontStyles;

    private static void SetCharacterSpacing(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.characterSpacing = inputValue;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetOverflowMode(TMP_Text inputTMP_Text, TextOverflowModes inputTextOverflowModes) => inputTMP_Text.overflowMode = inputTextOverflowModes;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetLayer(GameObject inputGameObject, int inputIndex) => inputGameObject.layer = inputIndex;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetShowMaskGraphic(Mask inputMask, bool inputEnabled) => inputMask.showMaskGraphic = inputEnabled;

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static RectTransform GetRectTransform2(TMP_Text inputTMP_Text) => inputTMP_Text.rectTransform;

    private static CultureInfo GetInvariantCulture() => CultureInfo.InvariantCulture;

    private static GTPlayer GetInstance() => GTPlayer.Instance;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static string BuildPracticeMenuText20(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);

    private static string BuildPracticeMenuText21(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    public sealed class PracticeMenuHelper
    {

        public Action callback;

        public float elapsedTime;

        public float elapsedTime2;

        public PracticeMenuElementKind enum0;

        public TMP_Text labelText;

        public TMP_Text labelText2;

        public Image panelImage;

        public Image panelImage2;

        public Image         panelImage3;
        public RectTransform panelTransform;

        public Func<bool> valueProvider;

        public Func<string> valueProvider2;
    }

    [Serializable]
    private sealed class PracticeMenuCallbackState
    {
        public static readonly PracticeMenuCallbackState instance = new();

        public static Func<Color> valueProvider;

        public static Func<Color> valueProvider2;

        public static Func<Color> valueProvider3;

        public static Func<Color> valueProvider4;

        public static Func<Color> valueProvider5;

        public static Func<Color> valueProvider6;

        public static Func<Color> valueProvider7;

        public static Func<Color> valueProvider8;

        public static Func<Color> valueProvider9;

        public static Func<Color> valueProvider10;

        public static Func<Color> valueProvider11;

        public static Func<Color> valueProvider12;

        public static Func<Color> valueProvider13;

        public static Func<Color> valueProvider14;

        public static Func<Color> valueProvider15;

        public static Func<Color> valueProvider16;

        public static Func<Color> valueProvider17;

        public static Func<string> valueProvider18;

        public static Func<string> valueProvider19;

        public static Func<string> valueProvider20;

        public static Func<string> valueProvider21;

        public static Func<string> valueProvider22;

        public static Func<string> valueProvider23;

        public static Func<string> valueProvider24;

        public static Func<string> valueProvider25;

        public static Func<string> valueProvider26;

        public static Func<Color> valueProvider27;

        public static Func<Color> valueProvider28;

        public static Func<Color> valueProvider29;

        public static Func<string> valueProvider30;

        public static Func<string> valueProvider31;

        public static Func<Color> valueProvider32;

        public static Func<string> valueProvider33;

        public static Func<string> valueProvider34;

        public static Func<Color> valueProvider35;

        public static Func<Color> valueProvider36;

        public static Func<Color> valueProvider37;

        public static Func<Color> valueProvider38;

        public static Func<Color> valueProvider39;

        public static Func<Color> valueProvider40;

        public static Func<Color> valueProvider41;

        public static Func<Color> valueProvider42;

        public static Func<Color> valueProvider43;

        public static Func<Color> valueProvider44;

        public static Func<Color> valueProvider45;

        public static Func<Color> valueProvider46;

        public static Func<Color> valueProvider47;

        public static Func<string> valueProvider48;

        public static Func<string> valueProvider49;

        public static Func<string> valueProvider50;

        public static Func<string> valueProvider51;

        public static Func<Color> valueProvider52;

        public static Func<Color> valueProvider53;

        public static Func<Color> valueProvider54;

        public static Func<Color> valueProvider55;

        public static Func<Color> valueProvider56;

        public static Func<Color> valueProvider57;

        public static Func<Color> valueProvider58;

        public static Func<Color> valueProvider59;

        public static Func<Color> valueProvider60;

        public static Func<Color> valueProvider61;

        public static Func<Color> valueProvider62;

        public static Func<string> valueProvider63;

        public static Func<Color> valueProvider64;

        public static Func<Color> valueProvider65;

        public static Func<Color> valueProvider66;

        public static Func<string> valueProvider67;

        public static Func<string> valueProvider68;

        public static Func<Color> valueProvider69;

        public static Func<Color> valueProvider70;

        public static Func<Color> valueProvider71;

        public static Func<Color> valueProvider72;

        public static Func<Color> valueProvider73;

        public static Func<Color> valueProvider74;

        public static Func<Color> valueProvider75;

        public static Func<Color> valueProvider76;

        public static Func<Color> valueProvider77;

        public static Func<Color> valueProvider78;

        public static Func<Color> valueProvider79;

        public static Func<Color> valueProvider80;

        public static Func<Color> valueProvider81;

        public static Func<string> valueProvider82;

        public static Func<Color> valueProvider83;

        public static Func<string> valueProvider84;

        public static Func<Color> valueProvider85;

        public static Func<Color> valueProvider86;

        public static Func<string> valueProvider87;

        public static Func<string> valueProvider88;

        public static Func<string> valueProvider89;

        public static Func<string> valueProvider90;

        public static Func<string> valueProvider91;

        public static Func<string> valueProvider92;

        public static Func<string> valueProvider93;

        public static Func<string> valueProvider94;

        public static Func<string> valueProvider95;

        public static Func<string> valueProvider96;

        public static Func<string> valueProvider97;

        public static Func<string> valueProvider98;

        public static Func<string> valueProvider99;

        public static Func<float, string> valueProvider100;

        public static Func<string> valueProvider101;

        public static Func<string> valueProvider102;

        public static Func<string> valueProvider103;

        public static Func<Color> valueProvider104;

        public static Func<Color> valueProvider105;

        public static Func<Color> valueProvider106;

        public static Func<Color> valueProvider107;

        public static Func<string> valueProvider108;

        public static Func<float, string> valueProvider109;

        public static Func<string> valueProvider110;

        public static Func<string> valueProvider111;

        public static Func<string> valueProvider112;

        public static Func<string> valueProvider113;

        public static Func<string> valueProvider114;

        public static Func<string> valueProvider115;

        public static Func<string> valueProvider116;

        public static Func<float, string> valueProvider117;

        public static Func<string> valueProvider118;

        public static Func<string> valueProvider119;

        public static Func<string> valueProvider120;

        public static Func<string> valueProvider121;

        public static Func<string> valueProvider122;

        public static Func<string> valueProvider123;

        public static Func<string> valueProvider124;

        public static Func<string> valueProvider125;

        public static Func<string> valueProvider126;

        public static Func<float, string> valueProvider127;

        public static Func<string> valueProvider128;

        public static Func<int, bool> valueProvider129;

        public static Func<string> valueProvider130;

        public static Func<string> valueProvider131;

        public static Func<string> valueProvider132;

        public static Func<string> valueProvider133;

        public static Func<string> valueProvider134;

        public static Func<string> valueProvider135;

        public static Func<string> valueProvider136;

        public static Func<string> valueProvider137;

        public static Func<string> valueProvider138;

        public static Func<string> valueProvider139;

        public static Func<string> valueProvider140;

        public static Func<string> valueProvider141;

        public static Func<Color> valueProvider142;

        internal Color ComputePracticeMenuValue() => GetA(themeColor, 0.7f);

        internal Color ComputePracticeMenuValue2() => GetA(CurrentColor, 0.8f);

        internal Color ComputePracticeMenuValue3() => GetA(CurrentColor, 0.28f);

        internal Color ComputePracticeMenuValue4() => GetA(themeColor4, 0.85f);

        internal Color CreateColor() => new(0.02f, 0.06f, 0.1f, 0.95f);

        internal Color ComputePracticeMenuValue5() => GetA(Color.white, 0.9f);

        internal Color ComputePracticeMenuValue6() => GetA(CurrentColor2, 0.75f);

        internal Color ComputePracticeMenuValue7() => GetA(themeColor3, 0.75f);

        internal Color ComputePracticeMenuValue8() => CurrentColor3;

        internal Color ComputePracticeMenuValue9() => themeColor4;

        internal Color ComputePracticeMenuValue10() => themeColor2;

        internal Color ComputePracticeMenuValue11() => CurrentColor3;

        internal Color ComputePracticeMenuValue12() => themeColor;

        internal Color ComputePracticeMenuValue13() => GetA(CurrentColor, 0.05f);

        internal Color ComputePracticeMenuValue14() => GetA(CurrentColor, 0.08f);

        internal Color ComputePracticeMenuValue15() => GetA(CurrentColor, 0.9f);

        internal Color ComputePracticeMenuValue16() => GetA(CurrentColor, 0.32f);

        internal string BuildPracticeMenuText() => "Rings are placed where your head is";

        internal string BuildPracticeMenuText2() => "A copy of a past run that starts with you";

        internal string BuildPracticeMenuText3() => "Break targets by touching them with either hand";

        internal string BuildPracticeMenuText4() => "Bots only you can see. They never pass through anything";

        internal string BuildPracticeMenuText5() => "Practice helpers that work alongside everything else";

        internal string BuildPracticeMenuText6() => "Works offline, in private rooms and in modded lobbies";

        internal string BuildPracticeMenuText7() => "Ready-made routes in the trees. Press SHOW ME to see one, then PLAY. Beat the gold time";

        internal string BuildPracticeMenuText8() => "Your training adds up here. Finish a run to get its report and a tip from the coach";

        internal string BuildPracticeMenuText9() => "Slow motion, and a practice wall for verticals, Lucio runs and slip slaps";

        internal Color ComputePracticeMenuValue17() => CurrentColor2;

        internal Color ComputePracticeMenuValue18() => themeColor4;

        internal Color ComputePracticeMenuValue19() => themeColor4;

        internal string BuildPracticeMenuText10()
        {
            string[] array = new string[5];
            array[0] = "<color=#";
            array[1] = GetToHtmlStringRGB(CurrentColor);
            array[2] = ">SENTINEL</color><color=#";
            array[3] = GetToHtmlStringRGB(themeColor5);
            array[4] = "> // </color>TRAINING";

            return Concat(array);
        }

        internal string BuildPracticeMenuText11() => GetToUpperInvariant(PracticeLobbyPolicy.DisplayText);

        internal Color ComputePracticeMenuValue20()
        {
            if (!PracticeLobbyPolicy.GetFalse)
            {
                return PracticeTheme.themeColor4;
            }

            return themeColor5;
        }

        internal string BuildPracticeMenuText12() => "Puts the hologram back in front of you";

        internal string BuildPracticeMenuText13() => "Puts the hologram away";

        internal Color ComputePracticeMenuValue21() => GetA(themeColor3, 0.95f);

        internal Color ComputePracticeMenuValue22() => GetA(CurrentColor, 0.7f);

        internal Color ComputePracticeMenuValue23() => themeColor4;

        internal Color ComputePracticeMenuValue24() => GetA(CurrentColor, 0.4f);

        internal Color ComputePracticeMenuValue25() => GetA(CurrentColor, 0.55f);

        internal Color ComputePracticeMenuValue26() => CurrentColor;

        internal Color ComputePracticeMenuValue27() => themeColor5;

        internal Color ComputePracticeMenuValue28() => GetA(CurrentColor, 0.8f);

        internal Color ComputePracticeMenuValue29() => themeColor4;

        internal Color ComputePracticeMenuValue30() => themeColor5;

        internal Color ComputePracticeMenuValue31() => GetA(CurrentColor, 0.14f);

        internal Color ComputePracticeMenuValue32() => themeColor4;

        internal Color ComputePracticeMenuValue33() => themeColor4;

        internal string BuildPracticeMenuText14() => "Drops the run you're on";

        internal string BuildPracticeMenuText15() => "A copy of a past run starts with you";

        internal string BuildPracticeMenuText16() => "The ghost replays your last run, without the clock";

        internal string BuildPracticeMenuText17() => "Puts the start ring where your head is";

        internal Color ComputePracticeMenuValue34() => CurrentColor;

        internal Color ComputePracticeMenuValue35() => themeColor5;

        internal Color ComputePracticeMenuValue36() => themeColor4;

        internal Color ComputePracticeMenuValue37() => CurrentColor;

        internal Color ComputePracticeMenuValue38() => themeColor5;

        internal Color ComputePracticeMenuValue39() => themeColor5;

        internal Color ComputePracticeMenuValue40() => GetA(CurrentColor, 0.2f);

        internal Color ComputePracticeMenuValue41() => themeColor5;

        internal Color ComputePracticeMenuValue42() => themeColor4;

        internal Color ComputePracticeMenuValue43() => themeColor4;

        internal Color GetGoldColour() => Packs.GoldColour;

        internal string BuildPracticeMenuText18() => "Gold · silver · bronze, packs and routes";

        internal Color ComputePracticeMenuValue44() => CurrentColor;

        internal Color ComputePracticeMenuValue45() => themeColor5;

        internal Color ComputePracticeMenuValue46() => themeColor4;

        internal string BuildPracticeMenuText19() => "An older run's report (the last twelve are kept)";

        internal string BuildPracticeMenuText20() => "A newer run's report";

        internal Color ComputePracticeMenuValue47() => themeColor4;

        internal Color ComputePracticeMenuValue48() => GetA(CurrentColor, 0.5f);

        internal Color ComputePracticeMenuValue49() => themeColor4;

        internal Color ComputePracticeMenuValue50() => CurrentColor;

        internal Color ComputePracticeMenuValue51() => themeColor4;

        internal Color ComputePracticeMenuValue52() => CurrentColor;

        internal Color ComputePracticeMenuValue53() => themeColor5;

        internal Color ComputePracticeMenuValue54() => themeColor4;

        internal Color ComputePracticeMenuValue55() => themeColor5;

        internal Color ComputePracticeMenuValue56() => GetA(CurrentColor, 0.5f);

        internal Color ComputePracticeMenuValue57() => CurrentColor;

        internal Color ComputePracticeMenuValue58() => themeColor5;

        internal Color ComputePracticeMenuValue59() => themeColor4;

        internal string BuildPracticeMenuText21() => "Follow the arrows to each target and touch it with your hand. Where the path splits, pick either target";

        internal Color ComputePracticeMenuValue60() => themeColor5;

        internal string BuildPracticeMenuText22() => "Arrows of light from you to the next target, ring or hoop";

        internal Color ComputePracticeMenuValue61() => themeColor4;

        internal Color ComputePracticeMenuValue62() => themeColor5;

        internal string BuildPracticeMenuText23() => "Shows this route's targets round you, numbered, while this page is open";

        internal string BuildPracticeMenuText24() => "Starts a 3-2-1, then puts the hologram away. Touch the targets in order";

        internal string BuildPracticeMenuText25() => "Each route keeps its own rings, best times and ghosts";

        internal string BuildPracticeMenuText26() => "Moves you back to the start ring";

        internal string BuildPracticeMenuText27() => "Puts the start ring where your head is";

        internal string BuildPracticeMenuText28() => "Takes the finish ring away";

        internal string BuildPracticeMenuText29() => "Puts the finish ring where your head is";

        internal string BuildPracticeMenuText30() => "Adds the next checkpoint where your head is";

        internal string BuildPracticeMenuText31() => "Compare each checkpoint with your best run or your last one";

        internal string BuildPracticeMenuText32() => "Removes this route's rings, times, ghosts and placed targets";

        internal string BuildPracticeMenuText33() => "A see-through copy of a past run starts with you";

        internal string BuildPracticeMenuText34() => "How the ghost is drawn";

        internal string BuildPracticeMenuText35() => "Slow it down to learn a route. The gap only shows at 1x";

        internal string BuildPracticeMenuText36(float inputValue) => BuildPracticeMenuText73(inputValue.ToString("0.00"), "x");

        internal string BuildPracticeMenuText37() => "A line along the ghost's whole route";

        internal string BuildPracticeMenuText38() => "The ghost replays it, without the clock";

        internal string BuildPracticeMenuText39() => "The ghost replays your last run";

        internal Color ComputePracticeMenuValue63() => CurrentColor;

        internal Color ComputePracticeMenuValue64() => themeColor5;

        internal Color ComputePracticeMenuValue65() => themeColor4;

        internal Color ComputePracticeMenuValue66() => themeColor5;

        internal string BuildPracticeMenuText40() => "The same six as on the Routes page";

        internal string BuildPracticeMenuText41(float inputValue) => Mathf.RoundToInt(inputValue).ToString();

        internal string BuildPracticeMenuText42() => "Placed where your head is, broken in this order";

        internal string BuildPracticeMenuText43() => "Places a target where your head is";

        internal string BuildPracticeMenuText44() => "Smaller targets need more precise hands";

        internal string BuildPracticeMenuText45() => "Moving: they drift. One at a time: the next appears after each hit";

        internal string BuildPracticeMenuText46() => "Targets drift back and forth";

        internal string BuildPracticeMenuText47() => "Clear all: the next target only appears after you break one";

        internal string BuildPracticeMenuText48() => "Bots at once";

        internal string BuildPracticeMenuText49(float inputValue) => Mathf.RoundToInt(inputValue).ToString();

        internal string BuildPracticeMenuText50() => "Your controllers buzz when a chasing bot gets close";

        internal string BuildPracticeMenuText51() => "Moves you back to your saved spot";

        internal string BuildPracticeMenuText52() => "Saves where your head is as your spot";

        internal string BuildPracticeMenuText53() => "Stand on the floor and press: the lava line goes just above it";

        internal string BuildPracticeMenuText54() => "Touch anything below the line and you're sent back";

        internal string BuildPracticeMenuText55() => "Places a hoop where your head is, facing where you look";

        internal string BuildPracticeMenuText56() => "Shows the hoops and times you through them";

        internal string BuildPracticeMenuText57() => "A dot where each hand hits, fading after 4 seconds";

        internal string BuildPracticeMenuText58() => "A tick and a buzz on each beat to keep your swings even";

        internal string BuildPracticeMenuText59(float inputValue)
        {
            if (!(inputValue <= 50.5f))
            {
                return BuildPracticeMenuText73(Mathf.RoundToInt(inputValue).ToString(), " bpm");
            }

            return "Off";
        }

        internal string BuildPracticeMenuText60()
        {
            if (!SlowMo.Active)
            {
                return "Everything runs slower. Your pushes stay as strong, so you hang in the air longer";
            }

            return BuildPracticeMenuText74("Running at ", SlowMo.Label, ". Bests, medals and stats are paused until it's off");
        }

        internal bool CheckPracticeMenuState(int inputIndex) => SlowMo.Pick == inputIndex;

        internal string BuildPracticeMenuText61() => "Takes the practice wall away";

        internal string BuildPracticeMenuText62() => "Puts the wall up just in front of you, facing the way you look";

        internal string BuildPracticeMenuText63() => "Vertical and Lucio: bronze 3 m, silver 6 m, gold 10 m. Slip slap: 2, 4 and 7 m (your head above the floor)";

        internal string BuildPracticeMenuText64() => "The controller button that opens this hologram";

        internal string BuildPracticeMenuText65() => "Press the button twice to open or close it";

        internal string BuildPracticeMenuText66() => "A watch on your left wrist. Tap it with your right finger to switch screens";

        internal string BuildPracticeMenuText67() => "Which way the watch screen faces on your wrist";

        internal string BuildPracticeMenuText68() => "How your speed is shown";

        internal string BuildPracticeMenuText69() => "How close you need to get to a ring";

        internal string BuildPracticeMenuText70() => "Beeps for the start, checkpoints and finish";

        internal string BuildPracticeMenuText71() => "Training turns itself off there. The watch stays, as just a watch";

        internal string BuildPracticeMenuText72() => GetToUpperInvariant(PracticeLobbyPolicy.DisplayText);

        internal Color ComputePracticeMenuValue67()
        {
            if (!PracticeLobbyPolicy.GetFalse)
            {
                return PracticeTheme.themeColor4;
            }

            return CurrentColor2;
        }

        internal static string GetToHtmlStringRGB(Color inputColor) => ColorUtility.ToHtmlStringRGB(inputColor);

        internal static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

        internal static string BuildPracticeMenuText73(string inputText, string inputText2) => inputText + inputText2;

        internal static string BuildPracticeMenuText74(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;
    }

    private sealed class PracticeMenuCallbackState2
    {

        public PracticeMenu practiceMenu;
        public int          selectedIndex;

        internal void UpdatePracticeMenuState() => practiceMenu.UpdatePracticeMenuState5(selectedIndex);

        internal bool CheckPracticeMenuState() => practiceMenu.SelectedIndex == selectedIndex;
    }

    private sealed class PracticeMenuCallbackState3
    {
        public int selectedIndex;

        internal Color Clamp01Result() => GetA(CurrentColor, 0.25f + 0.6f * Mathf.Clamp01(Mathf.Sin(GetUnscaledTime() * 1.6f - selectedIndex * 0.45f) * 0.5f + 0.5f));

        internal static float GetUnscaledTime() => Time.unscaledTime;
    }

    private sealed class PracticeMenuCallbackState4
    {
        public Func<string> valueProvider;

        public Func<string> valueProvider2;

        internal string BuildPracticeMenuText() => GetToUpperInvariant(valueProvider() ?? "");

        internal string BuildPracticeMenuText2() => GetToUpperInvariant(valueProvider2() ?? "");

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();
    }

    private sealed class PracticeMenuCallbackState5
    {
        public Packs packs;

        public PracticeMenu practiceMenu;

        public Func<string> valueProvider;

        internal string BuildPracticeMenuText()
        {
            int      streak = packs.Streak;
            string[] array  = new string[5];
            array[0] = packs.Today.Blurb;
            array[1] = " · ";
            array[2] = packs.Today.Summary;
            array[3] = " · ";
            array[4] = streak > 0 ? BuildPracticeMenuText2("streak ", streak.ToString(), streak == 1 ? " day" : " days") : "new every day";

            return Concat(array);
        }

        internal static string BuildPracticeMenuText2(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

        internal static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);
    }

    private sealed class PracticeMenuCallbackState6
    {
        public Packs.Pack pack;

        public PracticeMenuCallbackState5 practiceMenuCallbackState5;

        public int selectedIndex;

        public int selectedIndex2;

        internal string BuildPracticeMenuText() => BuildPracticeMenuText6(pack.Steps.Length.ToString(), " steps: ", pack.Summary);

        internal string BuildPracticeMenuText2() => GetToUpperInvariant(practiceMenuCallbackState5.packs.BestText(selectedIndex));

        internal Color ComputePracticeMenuValue()
        {
            int num = practiceMenuCallbackState5.packs.BestMedal(selectedIndex);
            if (num <= 0)
            {
                return themeColor5;
            }

            return Packs.MedalColour(num);
        }

        internal void StopByUserState()
        {
            if (practiceMenuCallbackState5.packs.IsRunning(selectedIndex))
            {
                practiceMenuCallbackState5.practiceMenu.UpdatePracticeMenuState4(practiceMenuCallbackState5.packs.StopByUser());

                return;
            }

            string capturedDisplayText = practiceMenuCallbackState5.practiceMenu.trainer.StartPack(selectedIndex);
            if (practiceMenuCallbackState5.packs.Running)
            {
                practiceMenuCallbackState5.practiceMenu.callback();
            }
            else
            {
                practiceMenuCallbackState5.practiceMenu.UpdatePracticeMenuState4(capturedDisplayText);
            }
        }

        internal bool CheckPracticeMenuState() => practiceMenuCallbackState5.packs.IsRunning(selectedIndex);

        internal string BuildPracticeMenuText3() => BuildPracticeMenuText6("Plays its ", selectedIndex2.ToString(), " steps one after another. The hologram puts itself away");

        internal string BuildPracticeMenuText4()
        {
            if (!practiceMenuCallbackState5.packs.IsRunning(selectedIndex))
            {
                return "START";
            }

            return "STOP";
        }

        internal string BuildPracticeMenuText5()
        {
            if (!AreEqual(PracticeUiResources.tMP_FontAsset3, null))
            {
                if (practiceMenuCallbackState5.packs.IsRunning(selectedIndex))
                {
                    return "\ue71a";
                }

                return "\ue768";
            }

            return "";
        }

        internal static string BuildPracticeMenuText6(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

        internal static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;
    }

    private sealed class PracticeMenuCallbackState7
    {

        public PracticeMenuCallbackState6 practiceMenuCallbackState6;
        public int                        selectedIndex;

        internal Color ComputePracticeMenuValue()
        {
            int num = practiceMenuCallbackState6.practiceMenuCallbackState5.packs.LastMedal(practiceMenuCallbackState6.selectedIndex, selectedIndex);
            if (num < 0)
            {
                return GetA(themeColor5, 0.22f);
            }

            return num switch
                   {
                           0     => GetA(PracticeTheme.themeColor4, 0.55f),
                           4     => GetA(themeColor4,               0.7f),
                           var _ => Packs.MedalColour(num),
                   };
        }
    }

    private sealed class PracticeMenuCallbackState8
    {
        public float elapsedTime;

        public float elapsedTime2;

        public float elapsedTime3;

        public float elapsedTime4;

        public float elapsedTime5;

        public float elapsedTime6;

        public (int Gold, int Silver, int Bronze) intGoldIntSilverIntBronze;

        public Packs packs;

        public PracticeMenu practiceMenu;

        public RectTransform[] rectTransformArray;

        public RectTransform[] rectTransformArray2;

        public int selectedIndex;

        public Stats stats;

        internal float ComputePracticeMenuValue(int inputIndex) => 60f + inputIndex * (elapsedTime + 24f);

        internal (int Gold, int Silver, int Bronze) ComputePracticeMenuValue2()
        {
            if (GetUnscaledTime() < elapsedTime2)
            {
                return intGoldIntSilverIntBronze;
            }

            elapsedTime2 = GetUnscaledTime() + 0.5f;
            int[] array = new int[TreeRoutes.Kinds.Length];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = practiceMenu.trainer.Targets.TreeMedal(i);
            }

            return intGoldIntSilverIntBronze = packs.MedalCounts(array);
        }

        internal string BuildPracticeMenuText() => Stats.Duration(stats.TodaySeconds);

        internal string BuildPracticeMenuText2() => BuildPracticeMenuText23("All time ", Stats.Duration(stats.TotalSeconds));

        internal string BuildPracticeMenuText3() => BuildPracticeMenuText23(packs.Streak.ToString(), packs.Streak == 1 ? " day" : " days");

        internal Color ComputePracticeMenuValue3()
        {
            if (packs.Streak <= 0)
            {
                return themeColor4;
            }

            return Packs.GoldColour;
        }

        internal string BuildPracticeMenuText4()
        {
            if (packs.TodayMedal < 1)
            {
                return "Play today's challenge on Packs";
            }

            return BuildPracticeMenuText23("Today's challenge: ", Packs.MedalName(packs.TodayMedal));
        }

        internal string BuildPracticeMenuText5() => stats.Bests.ToString();

        internal string BuildPracticeMenuText6()
        {
            if (stats.TodayBests <= 0)
            {
                return BuildPracticeMenuText23(stats.BestsSince(7).ToString(), " this week");
            }

            return BuildPracticeMenuText23(stats.TodayBests.ToString(), " today");
        }

        internal string BuildPracticeMenuText7()
        {
            (int, int, int) tuple = ComputePracticeMenuValue2();
            string[]        array = new string[5];
            array[0] = tuple.Item1.ToString();
            array[1] = " · ";
            array[2] = tuple.Item2.ToString();
            array[3] = " · ";
            array[4] = tuple.Item3.ToString();

            return Concat(array);
        }

        internal Stats.Report ClampResult() => stats.ReportAt(Mathf.Clamp(selectedIndex, 0, Mathf.Max(0, stats.ReportCount - 1)));

        internal string BuildPracticeMenuText8()
        {
            if (stats.ReportCount != 0)
            {
                if (selectedIndex != 0)
                {
                    return BuildPracticeMenuText24("RUN ", (selectedIndex + 1).ToString(), " OF ", stats.ReportCount.ToString());
                }

                return "LAST RUN";
            }

            return "LAST RUN";
        }

        internal string BuildPracticeMenuText9()
        {
            Stats.Report report = ClampResult();
            if (report == null)
            {
                return "NO RUNS YET";
            }

            return GetToUpperInvariant(BuildPracticeMenuText25(report.name, " · ", GetTryParseExact(report.day)));
        }

        internal void UpdatePracticeMenuState()
        {
            if (selectedIndex < stats.ReportCount - 1)
            {
                selectedIndex++;
            }
            else
            {
                practiceMenu.UpdatePracticeMenuState4(stats.ReportCount == 0 ? "No runs yet" : "That's the oldest one kept");
            }
        }

        internal void UpdatePracticeMenuState2()
        {
            if (selectedIndex > 0)
            {
                selectedIndex--;
            }
            else
            {
                practiceMenu.UpdatePracticeMenuState4("That's your last run");
            }
        }

        internal string BuildPracticeMenuText10()
        {
            Stats.Report report = ClampResult();
            if (report == null)
            {
                return "—";
            }

            return GetToUpperInvariant(GetTime(report) ? Trainer.Clock(report.time) : report.result);
        }

        internal string BuildPracticeMenuText11()
        {
            Stats.Report report = ClampResult();
            if (report != null)
            {
                if (report.newBest)
                {
                    return "NEW BEST";
                }

                if (report.medal >= 1 && report.medal <= 3)
                {
                    return GetToUpperInvariant(Packs.MedalName(report.medal));
                }

                if (!GetTime(report) || !(report.best > 0f))
                {
                    return GetToUpperInvariant(report.result);
                }

                return BuildPracticeMenuText23(Trainer.Delta(report.time - report.best), " ON YOUR BEST");
            }

            return "";
        }

        internal Color ComputePracticeMenuValue4()
        {
            Stats.Report report = ClampResult();
            if (report == null)
            {
                return themeColor5;
            }

            if (report.newBest)
            {
                return PracticeTheme.themeColor3;
            }

            if (report.medal >= 1 && report.medal <= 3)
            {
                return Packs.MedalColour(report.medal);
            }

            if (GetTime(report) && !(report.best <= 0f))
            {
                return PracticeTheme.GetAbs(report.time - report.best);
            }

            return themeColor5;
        }

        internal void Clamp01State()
        {
            Stats.Report report = ClampResult();
            for (int i = 0; i < rectTransformArray.Length; i++)
            {
                float num  = report == null || report.speeds == null || i >= report.speeds.Length || report.top <= 0f ? 0f : Mathf.Clamp01(report.speeds[i] / report.top);
                float num2 = Mathf.Max(3f, (elapsedTime3 - 4f) * num);
                SetSizeDelta(rectTransformArray[i], new Vector2(GetSizeDelta(rectTransformArray[i]).x,               num2));
                SetAnchoredPosition(rectTransformArray[i], new Vector2(GetAnchoredPosition(rectTransformArray[i]).x, 0f - (elapsedTime4 + elapsedTime3 - num2)));
            }
        }

        internal string BuildPracticeMenuText12()
        {
            Stats.Report report = ClampResult();
            if (report == null)
            {
                return "";
            }

            return GetToUpperInvariant(Concat(new string[7]
            {
                    "Top ",
                    practiceMenu.settings.Speed(report.top),
                    "   ·   average ",
                    practiceMenu.settings.Speed(report.average),
                    "   ·   in the air ",
                    Mathf.RoundToInt(report.air * 100f).ToString(),
                    "%",
            }));
        }

        internal string BuildPracticeMenuText13()
        {
            Stats.Report report = ClampResult();
            if (report != null)
            {
                return report.tip;
            }

            return "Finish a route, a tree route, a hoop course, a target game or a tag round to see its report here";
        }

        internal string BuildPracticeMenuText14()
        {
            float num = 0f;
            for (int i = 0; i < 7; i++)
            {
                num += stats.DaySeconds(i);
            }

            return GetToUpperInvariant(Stats.Duration(num));
        }

        internal void Clamp01State2()
        {
            float num = 60f;
            for (int i = 0; i < 7; i++)
            {
                num = Mathf.Max(num, stats.DaySeconds(i));
            }

            for (int j = 0; j < 7; j++)
            {
                float num2 = Mathf.Max(3f, (elapsedTime5 - 4f) * Mathf.Clamp01(stats.DaySeconds(6 - j) / num));
                SetSizeDelta(rectTransformArray2[j], new Vector2(GetSizeDelta(rectTransformArray2[j]).x,               num2));
                SetAnchoredPosition(rectTransformArray2[j], new Vector2(GetAnchoredPosition(rectTransformArray2[j]).x, 0f - (elapsedTime6 + elapsedTime5 - num2)));
            }
        }

        internal string BuildPracticeMenuText15()
        {
            if (!(stats.TopSpeed > 0f))
            {
                return "—";
            }

            return practiceMenu.settings.Speed(stats.TopSpeed);
        }

        internal string BuildPracticeMenuText16()
        {
            if (!(practiceMenu.trainer.Drills.BestJump > 0f))
            {
                return "—";
            }

            return practiceMenu.BuildPracticeMenuText(practiceMenu.trainer.Drills.BestJump);
        }

        internal string BuildPracticeMenuText17()
        {
            if (!(practiceMenu.trainer.Drills.BestHeight > 0f))
            {
                return "—";
            }

            return practiceMenu.BuildPracticeMenuText(practiceMenu.trainer.Drills.BestHeight);
        }

        internal string BuildPracticeMenuText18() => practiceMenu.BuildPracticeMenuText(stats.Distance);

        internal string BuildPracticeMenuText19() => stats.TargetsBroken.ToString();

        internal string BuildPracticeMenuText20() => stats.Jumps.ToString();

        internal string BuildPracticeMenuText21() => BuildPracticeMenuText25(stats.Survived.ToString(), " · ", stats.Caught.ToString());

        internal string BuildPracticeMenuText22()
        {
            int num = 0;
            for (int i = 0; i < TreeRoutes.Kinds.Length; i++)
            {
                if (practiceMenu.trainer.Targets.TreeMedal(i) == 3)
                {
                    num++;
                }
            }

            return BuildPracticeMenuText25(num.ToString(), " OF ", TreeRoutes.Kinds.Length.ToString());
        }

        internal static float GetUnscaledTime() => Time.unscaledTime;

        internal static string BuildPracticeMenuText23(string inputText, string inputText2) => inputText + inputText2;

        internal static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

        internal static string BuildPracticeMenuText24(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

        internal static string BuildPracticeMenuText25(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

        internal static Vector2 GetSizeDelta(RectTransform inputRectTransform) => inputRectTransform.sizeDelta;

        internal static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

        internal static Vector2 GetAnchoredPosition(RectTransform inputRectTransform) => inputRectTransform.anchoredPosition;

        internal static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;
    }

    private sealed class PracticeMenuCallbackState9
    {

        public PracticeMenuCallbackState8 practiceMenuCallbackState8;
        public int                        selectedIndex;

        internal Color LerpResult()
        {
            Stats.Report report = practiceMenuCallbackState8.ClampResult();
            float        num    = report == null || report.speeds == null || selectedIndex >= report.speeds.Length || report.top <= 0f ? 0f : report.speeds[selectedIndex] / report.top;

            return GetA(Color.Lerp(CurrentColor, Color.white, 0.45f * num), report == null ? 0.12f : 0.35f + 0.6f * num);
        }
    }

    private sealed class PracticeMenuCallbackState10
    {

        public PracticeMenuCallbackState8 practiceMenuCallbackState8;
        public int                        selectedIndex;

        internal Color ComputePracticeMenuValue()
        {
            if (selectedIndex != 0)
            {
                return GetA(CurrentColor, 0.55f);
            }

            return GetA(CurrentColor, 0.95f);
        }

        internal string BuildPracticeMenuText() => Stats.DayName(selectedIndex);

        internal Color ComputePracticeMenuValue2()
        {
            if (selectedIndex != 0)
            {
                return themeColor5;
            }

            return themeColor4;
        }

        internal string BuildPracticeMenuText2()
        {
            if (!(practiceMenuCallbackState8.stats.DaySeconds(selectedIndex) >= 60f))
            {
                if (!(practiceMenuCallbackState8.stats.DaySeconds(selectedIndex) > 0f))
                {
                    return "";
                }

                return "<1M";
            }

            return BuildPracticeMenuText3(Mathf.FloorToInt(practiceMenuCallbackState8.stats.DaySeconds(selectedIndex) / 60f).ToString(), "M");
        }

        internal static string BuildPracticeMenuText3(string inputText, string inputText2) => inputText + inputText2;
    }

    private sealed class PracticeMenuCallbackState11
    {
        public (string Caption, Func<string> Value) stringCaptionFuncStringValue;

        internal string BuildPracticeMenuText() => GetToUpperInvariant(stringCaptionFuncStringValue.Value() ?? "");

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();
    }

    private sealed class PracticeMenuCallbackState12
    {
        public PracticeMenu practiceMenu;

        public TargetGame targetGame;

        internal bool CheckPracticeMenuState() => practiceMenu.settings.GuideLine.Value;

        internal void UpdatePracticeMenuState(bool inputEnabled) => practiceMenu.settings.GuideLine.Value = inputEnabled;
    }

    private sealed class PracticeMenuCallbackState13
    {

        public PracticeMenuCallbackState12 practiceMenuCallbackState12;
        public int                         selectedIndex;

        public Color themeColor;

        internal bool CheckPracticeMenuState() => practiceMenuCallbackState12.practiceMenu.settings.TreeRoutePick.Value == selectedIndex;

        internal bool CheckPracticeMenuState2()
        {
            if (practiceMenuCallbackState12.targetGame.Active)
            {
                return practiceMenuCallbackState12.targetGame.PlayingTree == selectedIndex;
            }

            return false;
        }

        internal Color LerpResult()
        {
            if (!CheckPracticeMenuState())
            {
                return themeColor2;
            }

            return GetA(Color.Lerp(themeColor2, CurrentColor, 0.22f), themeColor2.a);
        }

        internal Color ComputePracticeMenuValue()
        {
            if (!CheckPracticeMenuState())
            {
                return CurrentColor3;
            }

            return CurrentColor;
        }

        internal Color ComputePracticeMenuValue2() => themeColor;

        internal Color ComputePracticeMenuValue3() => GetValue2126f(themeColor);

        internal string BuildPracticeMenuText()
        {
            string text = practiceMenuCallbackState12.targetGame.TreeBest(selectedIndex);
            if (text == null)
            {
                return "NOT PLAYED YET";
            }

            return BuildPracticeMenuText8("BEST ", text, practiceMenuCallbackState12.targetGame.TreeMedal(selectedIndex) >= 1 ? BuildPracticeMenuText7(" · ", GetToUpperInvariant(Packs.MedalName(practiceMenuCallbackState12.targetGame.TreeMedal(selectedIndex)))) : "");
        }

        internal Color ComputePracticeMenuValue4()
        {
            if (practiceMenuCallbackState12.targetGame.TreeMedal(selectedIndex) < 1)
            {
                if (practiceMenuCallbackState12.targetGame.TreeBest(selectedIndex) == null)
                {
                    return themeColor5;
                }

                return themeColor4;
            }

            return Packs.MedalColour(practiceMenuCallbackState12.targetGame.TreeMedal(selectedIndex));
        }

        internal string BuildPracticeMenuText2() => GetToUpperInvariant(practiceMenuCallbackState12.targetGame.TreeAt(selectedIndex)?.Name ?? TreeRoutes.Kinds[selectedIndex].Name);

        internal string BuildPracticeMenuText3()
        {
            if (!practiceMenuCallbackState12.targetGame.TreeIsMadeForHere(selectedIndex))
            {
                return stringArray3[selectedIndex];
            }

            return stringArray4[selectedIndex];
        }

        internal string BuildPracticeMenuText4() => BuildPracticeMenuText7(GetMax(practiceMenuCallbackState12.targetGame.TreeAt(selectedIndex)), practiceMenuCallbackState12.targetGame.TreeGold(selectedIndex) > 0f ? BuildPracticeMenuText7(" · GOLD ", GetReplace(GetReplace(Trainer.Clock(practiceMenuCallbackState12.targetGame.TreeGold(selectedIndex)), ".00", ""), ".50", ".5")) : "");

        internal Color ComputePracticeMenuValue5() => themeColor;

        internal void UpdatePracticeMenuState()
        {
            practiceMenuCallbackState12.practiceMenu.settings.TreeRoutePick.Value = selectedIndex;
            TreeRoute treeRoute = practiceMenuCallbackState12.targetGame.TreeAt(selectedIndex);
            practiceMenuCallbackState12.practiceMenu.UpdatePracticeMenuState4(treeRoute == null ? "No trees or platforms to make a route from here" : BuildPracticeMenuText8("Look around: the numbers show where ", GetToLowerInvariant(treeRoute.Name), " goes"));
        }

        internal void StopByUserState()
        {
            if (CheckPracticeMenuState2())
            {
                practiceMenuCallbackState12.practiceMenu.UpdatePracticeMenuState4(practiceMenuCallbackState12.targetGame.StopByUser());

                return;
            }

            string capturedDisplayText = practiceMenuCallbackState12.practiceMenu.trainer.StartTreeRoute(selectedIndex);
            if (!practiceMenuCallbackState12.targetGame.Active)
            {
                practiceMenuCallbackState12.practiceMenu.UpdatePracticeMenuState4(capturedDisplayText);
            }
            else
            {
                practiceMenuCallbackState12.practiceMenu.callback();
            }
        }

        internal string BuildPracticeMenuText5()
        {
            if (!CheckPracticeMenuState2())
            {
                return "PLAY";
            }

            return "STOP";
        }

        internal string BuildPracticeMenuText6()
        {
            if (!AreEqual(PracticeUiResources.tMP_FontAsset3, null))
            {
                if (!CheckPracticeMenuState2())
                {
                    return "\ue768";
                }

                return "\ue71a";
            }

            return "";
        }

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

        internal static string BuildPracticeMenuText7(string inputText, string inputText2) => inputText + inputText2;

        internal static string BuildPracticeMenuText8(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

        internal static string GetReplace(string inputText, string inputText2, string inputText3) => inputText.Replace(inputText2, inputText3);

        internal static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();

        internal static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;
    }

    private sealed class PracticeMenuCallbackState14
    {

        public string displayText;

        public string displayText2;

        public float elapsedTime;

        public PracticeMenu practiceMenu;
        public Func<int>    valueProvider;

        public Func<bool> valueProvider2;

        public Func<string> valueProvider3;

        public Func<string> valueProvider4;

        internal bool CheckPracticeMenuState(int inputIndex) => valueProvider() == inputIndex;

        internal void UpdatePracticeMenuState()
        {
            if (valueProvider2() && GetUnscaledTime() >= elapsedTime)
            {
                elapsedTime = GetUnscaledTime() + 3f;
                practiceMenu.UpdatePracticeMenuState4(valueProvider3());
            }
            else
            {
                elapsedTime = -1f;
                practiceMenu.UpdatePracticeMenuState4(valueProvider4());
            }
        }

        internal string BuildPracticeMenuText() => displayText;

        internal string BuildPracticeMenuText2()
        {
            if (!(GetUnscaledTime() < elapsedTime))
            {
                return displayText2;
            }

            return "PRESS AGAIN";
        }

        internal static float GetUnscaledTime() => Time.unscaledTime;
    }

    private sealed class PracticeMenuCallbackState15
    {

        public string displayText;

        public PracticeMenu practiceMenu;
        public Func<bool>   valueProvider;

        public Func<string> valueProvider2;

        public Func<string> valueProvider3;

        public Func<string> valueProvider4;

        public Func<string> valueProvider5;

        public Func<string> valueProvider6;

        internal string BuildPracticeMenuText()
        {
            if (!valueProvider())
            {
                return "BEST";
            }

            return "PLAYING NOW";
        }

        internal string BuildPracticeMenuText2() => GetToUpperInvariant(valueProvider() ? valueProvider2() : valueProvider3());

        internal string BuildPracticeMenuText3() => GetToUpperInvariant(valueProvider4());

        internal void UpdatePracticeMenuState()
        {
            if (valueProvider())
            {
                practiceMenu.UpdatePracticeMenuState4(valueProvider5());

                return;
            }

            string capturedDisplayText = valueProvider6();
            if (valueProvider())
            {
                practiceMenu.callback();
            }
            else
            {
                practiceMenu.UpdatePracticeMenuState4(capturedDisplayText);
            }
        }

        internal string BuildPracticeMenuText4() => displayText;

        internal string BuildPracticeMenuText5()
        {
            if (!valueProvider())
            {
                return "START";
            }

            return "STOP";
        }

        internal string BuildPracticeMenuText6()
        {
            if (!AreEqual(PracticeUiResources.tMP_FontAsset3, null))
            {
                if (valueProvider())
                {
                    return "\ue71a";
                }

                return "\ue768";
            }

            return "";
        }

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

        internal static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;
    }

    private sealed class PracticeMenuCallbackState16
    {

        public PracticeMenu practiceMenu;
        public TargetGame   targetGame;

        internal bool GetActive() => targetGame.Active;

        internal string BuildPracticeMenuText() => targetGame.Clock(GetTime());

        internal string GetBestText() => targetGame.BestText;

        internal bool CheckPracticeMenuState() => practiceMenu.settings.TargetLayout.Value == 1;

        internal bool CheckPracticeMenuState2() => practiceMenu.settings.TargetLayout.Value == 2;

        internal string BuildPracticeMenuText2()
        {
            if (CheckPracticeMenuState2())
            {
                return "Tree routes are clear all, one step at a time";
            }

            return practiceMenu.settings.TargetMode.Value switch
                   {
                           1     => "Break as many as you can in 60 seconds",
                           2     => "They vanish fast. Miss 3 and it's over",
                           3     => "One lights up within reach. Hit it fast, 10 times",
                           var _ => "Break every target as fast as you can",
                   };
        }

        internal bool CheckPracticeMenuState3(int inputIndex) => practiceMenu.settings.TargetMode.Value == inputIndex;

        internal void UpdatePracticeMenuState(int inputIndex) => practiceMenu.settings.TargetMode.Value = inputIndex;

        internal string BuildPracticeMenuText3()
        {
            if (!CheckPracticeMenuState())
            {
                if (CheckPracticeMenuState2())
                {
                    return "Up in the trees and on the platforms. A fork shows two targets: either one counts";
                }

                return "New random spots near you every game";
            }

            return BuildPracticeMenuText7(targetGame.OwnCount.ToString(), " placed on route ", (practiceMenu.trainer.Slot + 1).ToString(), ", shown while this page is open");
        }

        internal bool CheckPracticeMenuState4(int inputIndex) => practiceMenu.settings.TargetLayout.Value == inputIndex;

        internal void UpdatePracticeMenuState2(int inputIndex) => practiceMenu.settings.TargetLayout.Value = inputIndex;

        internal string BuildPracticeMenuText4() => BuildPracticeMenuText8(targetGame.RouteInfo, ". Shown while this page is open");

        internal bool CheckPracticeMenuState5(int inputIndex) => practiceMenu.settings.TreeRoutePick.Value == inputIndex;

        internal void UpdatePracticeMenuState3(int inputIndex) => practiceMenu.settings.TreeRoutePick.Value = inputIndex;

        internal bool CheckPracticeMenuState6()
        {
            if (!CheckPracticeMenuState())
            {
                return !CheckPracticeMenuState2();
            }

            return false;
        }

        internal string BuildPracticeMenuText5()
        {
            if (practiceMenu.settings.TargetMode.Value != 0)
            {
                return "Only used by Clear all";
            }

            return "How many to break";
        }

        internal float ComputePracticeMenuValue() => practiceMenu.settings.TargetCount.Value;

        internal void UpdatePracticeMenuState4(float inputValue) => practiceMenu.settings.TargetCount.Value = Mathf.RoundToInt(inputValue);

        internal void AddTargetHereState() => practiceMenu.UpdatePracticeMenuState4(practiceMenu.trainer.AddTargetHere());

        internal bool CheckPracticeMenuState7(int inputIndex) => practiceMenu.settings.TargetSize.Value == inputIndex;

        internal void UpdatePracticeMenuState5(int inputIndex) => practiceMenu.settings.TargetSize.Value = inputIndex;

        internal string BuildPracticeMenuText6()
        {
            if (practiceMenu.settings.TargetMode.Value != 3)
            {
                if (practiceMenu.settings.TargetsWholeMap)
                {
                    if (practiceMenu.settings.TargetMode.Value == 2)
                    {
                        return "Endless targets vanish too fast for the whole map: they use Far";
                    }

                    if (practiceMenu.settings.TargetMode.Value == 1)
                    {
                        return "New ones appear anywhere on the map within 30 m of you";
                    }

                    return "Spread over every part of the map you can get to";
                }

                return "How far from you they can appear: 6, 12 or 20 m, or the whole map";
            }

            return "Reaction targets are always within reach";
        }

        internal bool CheckPracticeMenuState8(int inputIndex) => practiceMenu.settings.TargetArea.Value == inputIndex;

        internal void UpdatePracticeMenuState6(int inputIndex) => practiceMenu.settings.TargetArea.Value = inputIndex;

        internal void UpdatePracticeMenuState7() => practiceMenu.settings.TargetMoving.Value = !practiceMenu.settings.TargetMoving.Value;

        internal bool CheckPracticeMenuState9() => practiceMenu.settings.TargetMoving.Value;

        internal void UpdatePracticeMenuState8() => practiceMenu.settings.TargetChain.Value = !practiceMenu.settings.TargetChain.Value;

        internal bool CheckPracticeMenuState10() => practiceMenu.settings.TargetChain.Value;

        internal static float GetTime() => Time.time;

        internal static string BuildPracticeMenuText7(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

        internal static string BuildPracticeMenuText8(string inputText, string inputText2) => inputText + inputText2;
    }

    private sealed class PracticeMenuCallbackState17
    {

        public PracticeMenu practiceMenu;
        public TagGame      tagGame;

        internal bool GetActive() => tagGame.Active;

        internal string BuildPracticeMenuText() => tagGame.Clock(GetTime());

        internal string GetBestText() => tagGame.BestText;

        internal bool CheckPracticeMenuState() => practiceMenu.settings.TagRole.Value == 0;

        internal string BuildPracticeMenuText2()
        {
            if (!CheckPracticeMenuState())
            {
                return "Tag every bot with your hand before time runs out";
            }

            return "Stay untagged until the round runs out";
        }

        internal bool CheckPracticeMenuState2(int inputIndex) => practiceMenu.settings.TagRole.Value == inputIndex;

        internal void UpdatePracticeMenuState(int inputIndex) => practiceMenu.settings.TagRole.Value = inputIndex;

        internal string GetSkillHelp() => tagGame.SkillHelp;

        internal bool CheckPracticeMenuState3(int inputIndex) => practiceMenu.settings.TagSkill.Value == inputIndex;

        internal void UpdatePracticeMenuState2(int inputIndex) => practiceMenu.settings.TagSkill.Value = inputIndex;

        internal float ComputePracticeMenuValue() => practiceMenu.settings.TagBots.Value;

        internal void UpdatePracticeMenuState3(float inputValue) => practiceMenu.settings.TagBots.Value = Mathf.RoundToInt(inputValue);

        internal string BuildPracticeMenuText3()
        {
            if (!practiceMenu.settings.TagEndless)
            {
                if (!CheckPracticeMenuState())
                {
                    return "How long you have to tag them";
                }

                return "How long you have to stay away";
            }

            if (CheckPracticeMenuState())
            {
                return "No end: chasers just keep coming. Tagged, they drop back and come again";
            }

            return "No end: tag one and a new one runs off. Stop from here";
        }

        internal bool CheckPracticeMenuState4(int inputIndex) => practiceMenu.settings.TagRound.Value == inputIndex;

        internal void UpdatePracticeMenuState4(int inputIndex) => practiceMenu.settings.TagRound.Value = inputIndex;

        internal string FindMovesClipResult()
        {
            if (practiceMenu.settings.TagMoves.Value)
            {
                if (practiceMenu.trainer.FindMovesClip() != null)
                {
                    return "Bots copy the arm swings from your saved runs";
                }

                return "Finish a route run to give bots your moves. Until then they run in their own styles";
            }

            return "Off: each bot has its own colour and runs in its own style, like real players";
        }

        internal bool CheckPracticeMenuState5() => practiceMenu.settings.TagMoves.Value;

        internal void UpdatePracticeMenuState5(bool inputEnabled) => practiceMenu.settings.TagMoves.Value = inputEnabled;

        internal bool CheckPracticeMenuState6() => practiceMenu.settings.TagWarn.Value;

        internal void UpdatePracticeMenuState6(bool inputEnabled) => practiceMenu.settings.TagWarn.Value = inputEnabled;

        internal static float GetTime() => Time.time;
    }

    private sealed class PracticeMenuCallbackState18
    {
        public Drills drills;

        public PracticeMenu practiceMenu;

        internal string GetSpotInfo() => drills.SpotInfo;

        internal void UpdatePracticeMenuState() => practiceMenu.UpdatePracticeMenuState4(drills.GoBack());

        internal void SaveHereState() => practiceMenu.UpdatePracticeMenuState4(drills.SaveHere());

        internal string BuildPracticeMenuText()
        {
            if (practiceMenu.settings.QuickReturnMode != 0)
            {
                return "Tap it to go back to your spot, hold it 1 s to save a new one";
            }

            return "Go back and save without opening this hologram";
        }

        internal bool CheckPracticeMenuState(int inputIndex) => practiceMenu.settings.QuickReturnMode == inputIndex;

        internal void UpdatePracticeMenuState2(int inputIndex)
        {
            practiceMenu.settings.QuickButton.Value        = inputIndex;
            practiceMenu.settings.QuickReturnEnabled.Value = inputIndex != 0;
        }

        internal string GetLavaInfo() => drills.LavaInfo;

        internal void SetLavaHereState() => practiceMenu.UpdatePracticeMenuState4(drills.SetLavaHere());

        internal bool CheckPracticeMenuState2() => practiceMenu.settings.Lava.Value;

        internal void UpdatePracticeMenuState3(bool inputEnabled) => practiceMenu.settings.Lava.Value = inputEnabled;

        internal string GetHoopInfo() => drills.HoopInfo;

        internal void AddHoopState()
        {
            string capturedDisplayText = drills.AddHoop();
            if (!practiceMenu.settings.Hoops.Value)
            {
                practiceMenu.settings.Hoops.Value = true;
            }

            practiceMenu.UpdatePracticeMenuState4(capturedDisplayText);
        }

        internal bool CheckPracticeMenuState3() => practiceMenu.settings.Hoops.Value;

        internal void UpdatePracticeMenuState4(bool inputEnabled) => practiceMenu.settings.Hoops.Value = inputEnabled;

        internal string ClampResult() => BuildPracticeMenuText4(Settings.RandomHoops[Mathf.Clamp(practiceMenu.settings.HoopSize.Value, 0, 2)].ToString(), " hoops ", Clamp(practiceMenu.settings.HoopSize.Value), ", in order from where you are");

        internal int ComputePracticeMenuValue() => practiceMenu.settings.HoopSize.Value;

        internal void UpdatePracticeMenuState5(int inputIndex) => practiceMenu.settings.HoopSize.Value = inputIndex;

        internal bool CheckPracticeMenuState4() => practiceMenu.trainer.Route.hoops.Count > 0;

        internal string BuildPracticeMenuText2() => BuildPracticeMenuText5("Press again to replace route ", (practiceMenu.trainer.Slot + 1).ToString(), "'s hoops");

        internal string BuildPracticeMenuText3()
        {
            string result = drills.MakeRandomHoops();
            if (practiceMenu.trainer.Route.hoops.Count > 0 && !practiceMenu.settings.Hoops.Value)
            {
                practiceMenu.settings.Hoops.Value = true;
            }

            return result;
        }

        internal string GetJumpInfo() => drills.JumpInfo;

        internal bool CheckPracticeMenuState5() => practiceMenu.settings.JumpMeter.Value;

        internal void UpdatePracticeMenuState6(bool inputEnabled) => practiceMenu.settings.JumpMeter.Value = inputEnabled;

        internal bool CheckPracticeMenuState6() => practiceMenu.settings.HandTaps.Value;

        internal void UpdatePracticeMenuState7(bool inputEnabled) => practiceMenu.settings.HandTaps.Value = inputEnabled;

        internal float ComputePracticeMenuValue2() => practiceMenu.settings.SwingBpm.Value;

        internal void UpdatePracticeMenuState8(float inputValue) => practiceMenu.settings.SwingBpm.Value = Mathf.RoundToInt(inputValue);

        internal static string BuildPracticeMenuText4(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

        internal static string BuildPracticeMenuText5(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;
    }

    private sealed class PracticeMenuCallbackState19
    {
        public PracticeMenu practiceMenu;

        public WallTrainer wallTrainer;

        internal void UpdatePracticeMenuState(int inputIndex)
        {
            SlowMo.Pick = inputIndex;
            practiceMenu.UpdatePracticeMenuState4(inputIndex == 0 ? "Back to full speed" : BuildPracticeMenuText3("Slow motion ", SlowMo.Names[inputIndex], ". Bests and stats pause while it's on"));
        }

        internal string BuildPracticeMenuText() => WallTrainer.HowTo(practiceMenu.settings.WallKind.Value);

        internal bool CheckPracticeMenuState(int inputIndex) => practiceMenu.settings.WallKind.Value == inputIndex;

        internal void UpdatePracticeMenuState2(int inputIndex) => practiceMenu.settings.WallKind.Value = inputIndex;

        internal string GetInfo() => wallTrainer.Info;

        internal void RemoveState() => practiceMenu.UpdatePracticeMenuState4(wallTrainer.Remove());

        internal void PlaceHereState() => practiceMenu.UpdatePracticeMenuState4(wallTrainer.PlaceHere());

        internal string BuildPracticeMenuText2()
        {
            if (GetLength(wallTrainer.LastText) <= 0)
            {
                return "Hit the wall to start a go. It ends a second after your hands leave it";
            }

            return wallTrainer.LastText;
        }

        internal string GetBestsText() => wallTrainer.BestsText;

        internal static string BuildPracticeMenuText3(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

        internal static int GetLength(string inputText) => inputText.Length;
    }

    private sealed class PracticeMenuCallbackState20
    {
        public string displayText;

        internal bool CheckPracticeMenuState(PracticeMenuHelper inputPracticeMenuHelper)
        {
            if (inputPracticeMenuHelper.callback != null && AreDifferent(inputPracticeMenuHelper.labelText2, null) && GetActiveInHierarchy(GetGameObject(inputPracticeMenuHelper.panelTransform)))
            {
                return GetEquals(GetText(inputPracticeMenuHelper.labelText2), displayText, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        internal static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

        internal static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

        internal static bool GetActiveInHierarchy(GameObject inputGameObject) => inputGameObject.activeInHierarchy;

        internal static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

        internal static bool GetEquals(string inputText, string inputText2, StringComparison inputStringComparison) => string.Equals(inputText, inputText2, inputStringComparison);
    }

    private sealed class PracticeMenuCallbackState21
    {
        public Action<int> callback;

        public Func<int, bool> valueProvider;
    }

    private sealed class PracticeMenuCallbackState22
    {

        public PracticeMenuCallbackState21 practiceMenuCallbackState21;
        public int                         selectedIndex;

        internal void UpdatePracticeMenuState() => practiceMenuCallbackState21.callback(selectedIndex);

        internal bool CheckPracticeMenuState() => practiceMenuCallbackState21.valueProvider(selectedIndex);
    }

    private sealed class PracticeMenuCallbackState23
    {
        public Action<bool> callback;

        public Func<bool> valueProvider;

        internal void UpdatePracticeMenuState() => callback(!valueProvider());

        internal Color ComputePracticeMenuValue()
        {
            if (!valueProvider())
            {
                return themeColor5;
            }

            return CurrentColor2;
        }

        internal string BuildPracticeMenuText()
        {
            if (!valueProvider())
            {
                return "OFF";
            }

            return "ON";
        }
    }

    private sealed class PracticeMenuCallbackState24
    {

        public Action<float> callback;

        public float elapsedTime;

        public float elapsedTime2;

        public float        elapsedTime3;
        public PracticeMenu practiceMenu;

        public Func<float> valueProvider;

        public Func<float, string> valueProvider2;

        internal void UpdatePracticeMenuState() => practiceMenu.ClampState(valueProvider, callback, elapsedTime, elapsedTime2, elapsedTime3, -1f);

        internal Color ComputePracticeMenuValue()
        {
            if (!(valueProvider() <= elapsedTime + 0.0001f))
            {
                return themeColor4;
            }

            return GetA(themeColor5, 0.4f);
        }

        internal string BuildPracticeMenuText() => GetToUpperInvariant(valueProvider2(valueProvider()));

        internal void UpdatePracticeMenuState2() => practiceMenu.ClampState(valueProvider, callback, elapsedTime, elapsedTime2, elapsedTime3, 1f);

        internal Color ComputePracticeMenuValue2()
        {
            if (!(valueProvider() >= elapsedTime2 - 0.0001f))
            {
                return themeColor4;
            }

            return GetA(themeColor5, 0.4f);
        }

        internal static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();
    }

    private sealed class PracticeMenuCallbackState25
    {

        public string displayText;

        public string displayText2;
        public float  elapsedTime;

        public PracticeMenu practiceMenu;

        public Func<string> valueProvider;

        internal void UpdatePracticeMenuState()
        {
            if (GetUnscaledTime() < elapsedTime)
            {
                elapsedTime = -1f;
                practiceMenu.UpdatePracticeMenuState4(valueProvider());
            }
            else
            {
                elapsedTime = GetUnscaledTime() + 3f;
                practiceMenu.UpdatePracticeMenuState4(BuildPracticeMenuText3("Press again to ", GetToLowerInvariant(displayText)));
            }
        }

        internal string BuildPracticeMenuText() => displayText2;

        internal string BuildPracticeMenuText2()
        {
            if (!(GetUnscaledTime() < elapsedTime))
            {
                return displayText;
            }

            return "PRESS AGAIN";
        }

        internal static float GetUnscaledTime() => Time.unscaledTime;

        internal static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();

        internal static string BuildPracticeMenuText3(string inputText, string inputText2) => inputText + inputText2;
    }
}