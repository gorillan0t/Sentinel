using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentinel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal sealed class CameraMenu
{
    public enum CameraMenuElementKind
    {
        Nav,
        Segment,
        Toggle,
        Primary,
        Record,
        Plain,
        Bare,
    }

    public const float elapsedTime = 2000f;

    public const float elapsedTime2 = 1160f;

    public const float elapsedTime3 = 40f;

    public const float elapsedTime4 = 40f;

    public const float elapsedTime5 = 20f;

    public const float elapsedTime6 = 230f;

    public const float elapsedTime7 = 152f;

    public const float elapsedTime8 = 1096f;

    public const float elapsedTime9 = 616f;

    private const float elapsedTime10 = 216f;

    private const float elapsedTime11 = 138f;

    private const float elapsedTime12 = 1124f;

    private const float elapsedTime13 = 644f;

    private const float elapsedTime14 = 16f;

    private const float elapsedTime15 = 18f;

    private static readonly Color themeColor = new(0.05f, 0.11f, 0.17f);

    private static readonly Color themeColor2 = new(0.035f, 0.075f, 0.12f);

    private static readonly Color themeColor3 = new(0.02f, 0.052f, 0.082f);

    private static readonly Color themeColor4 = new(0.016f, 0.055f, 0.1f, 0.6f);

    private static readonly Color themeColor5 = new(0.035f, 0.09f, 0.14f, 0.8f);

    private static readonly Color themeColor6 = new(0.008f, 0.024f, 0.04f);

    private static readonly Color themeColor7 = new(0.92f, 0.97f, 1f);

    private static readonly Color themeColor8 = new(0.55f, 0.72f, 0.82f);

    private static readonly Color themeColor9 = new(1f, 0.3f, 0.26f);

    private static readonly Color themeColor10 = new(0.02f, 0.05f, 0.08f, 0.82f);

    private readonly Action callback;

    private readonly Action callback2;

    private readonly CamRig camRig;

    public readonly float[] floatArray = new float[2];

    private readonly List<(PracticeStrokeGraphic S, Func<Color> First, Func<Color> Second)> items = new();

    public readonly List<CameraMenuHelper> items2 = new();

    private readonly List<CameraMenuHelper2> items3 = new();

    private readonly List<RawImage> items4 = new();

    private readonly List<(Graphic G, Func<Color> C)> items5 = new();

    private readonly List<(TMP_Text T, Func<string> V)> items6 = new();

    private readonly RectTransform panelTransform;

    private readonly int selectedIndex;

    private CameraCaptureRecorder cameraCaptureRecorder;

    private float elapsedTime16 = -1f;

    private float elapsedTime17;

    private float elapsedTime18 = -10f;

    private float elapsedTime19;

    private float elapsedTime20;

    private float elapsedTime21;

    private TMP_Text labelText;

    private TMP_Text labelText2;

    private TMP_Text labelText3;

    private TMP_Text labelText4;

    private TMP_Text labelText5;

    private Image panelImage;

    private RectTransform panelTransform2;

    private RectTransform panelTransform3;

    private RectTransform panelTransform4;

    private RectTransform panelTransform5;

    private RectTransform panelTransform6;

    private RectTransform panelTransform7;

    private RectTransform panelTransform8;

    private RawImage rawImage;

    private int selectedIndex2 = -1;

    private int selectedIndex3;

    private int selectedIndex4;

    private Texture2D texture;

    static CameraMenu() { }

    public CameraMenu(CamRig inputCamRig, RectTransform inputRectTransform, RectTransform inputRectTransform2, RectTransform inputRectTransform3, int inputIndex, Action inputAction, Action inputAction2)
    {
        camRig         = inputCamRig;
        selectedIndex  = inputIndex;
        callback       = inputAction;
        callback2      = inputAction2;
        panelTransform = inputRectTransform3;
        CameraUiResources.Clamp01();
        AddComponentState2(inputRectTransform);
        AddComponentState(inputRectTransform2);
    }

    private static Color CurrentColor => CameraPalette.GetMain;

    private static Color CurrentColor2 => CameraPalette.GetSoft;

    private static Color CurrentColor3 => GetA(CurrentColor, 0.36f);

    private static Color GetLerp => Color.Lerp(themeColor5, GetA(CurrentColor, 1f), 0.2f);

    private void AddComponentState(RectTransform inputRectTransform)
    {
        PracticeGeometry.SetBack(AddComponentResult(inputRectTransform, "Back", () =>
                                                                                {
                                                                                    return themeColor;
                                                                                }, () =>
                                                                                   {
                                                                                       return CurrentColor;
                                                                                   }));

        RawImage val = GetGameObject(ComputeCameraMenuValue9(inputRectTransform, "Logo", 850f, 370f, 300f, 300f)).AddComponent<RawImage>();
        SetRaycastTarget(val, false);
        items4.Add(val);
        ComputeCameraMenuValue7(inputRectTransform, "SENTINEL CLIENT", 500f, 710f, 1000f, 80f, 56f, () =>
                                                                                                    {
                                                                                                        return themeColor7;
                                                                                                    }, (TextAlignmentOptions)514, true, 18f);
    }

    public PracticeStrokeGraphic ComputeCameraMenuValue(RectTransform inputRectTransform, string inputText) =>
            AddComponentResult(inputRectTransform, inputText, () =>
                                                              {
                                                                  return themeColor;
                                                              }, () =>
                                                                 {
                                                                     return CurrentColor;
                                                                 });

    public void LerpState(int inputIndex, RectTransform inputRectTransform, float inputValue)
    {
        PracticeStrokeGraphic @class = AddComponentResult(inputRectTransform, "Handle", () =>
                                                                                        {
                                                                                            return Color.Lerp(themeColor2, CurrentColor, 0.35f * floatArray[inputIndex]);
                                                                                        }, () =>
                                                                                           {
                                                                                               return CurrentColor;
                                                                                           });

        @class.struct214 = PracticeStrokeGraphic.struct212;
        @class.isEnabled = true;
        PracticeGeometry.Add3(@class, inputValue);
    }

    private PracticeStrokeGraphic AddComponentResult(RectTransform inputRectTransform, string inputText, Func<Color> inputFuncColor, Func<Color> inputFuncColor2)
    {
        GameObject val = CreateGameObject(inputText, new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetLayer(val, selectedIndex);
        SetParent(GetTransform(val), inputRectTransform, false);
        RectTransform val2 = (RectTransform)GetTransform(val);
        Vector2       val3 = new(0.5f, 0.5f);
        SetPivot(val2, val3);
        Vector2 capturedVector2;
        SetAnchorMax(val2, capturedVector2 = val3);
        SetAnchorMin(val2, capturedVector2);
        SetAnchoredPosition(val2, Vector2.zero);
        SetSizeDelta(val2, GetSizeDelta(inputRectTransform));
        PracticeStrokeGraphic @class = val.AddComponent<PracticeStrokeGraphic>();
        SetRaycastTarget(@class, false);
        @class.UpdatePracticeStrokeGraphicState(inputFuncColor(), inputFuncColor2());
        items.Add((@class, inputFuncColor, inputFuncColor2));

        return @class;
    }

    private void UpdateCameraMenuState()
    {
        foreach ((PracticeStrokeGraphic @class, Func<Color> func, Func<Color> func2) in items)
        {
            @class.UpdatePracticeStrokeGraphicState(func(), func2());
        }
    }

    public int ComputeCameraMenuValue2(Vector3 inputPosition)
    {
        int num = items2.Count - 1;
        while (true)
        {
            if (num >= 0)
            {
                CameraMenuHelper @class = items2[num];
                if (@class.callback != null && GetActiveInHierarchy(GetGameObject(@class.panelTransform)))
                {
                    Vector3 val  = GetInverseTransformPoint(@class.panelTransform, inputPosition);
                    Rect    val2 = GetRect(@class.panelTransform);
                    if (val.x >= val2.xMin - 16f && val.x <= val2.xMax + 16f && val.y >= val2.yMin - 16f && !(val.y > val2.yMax + 16f))
                    {
                        break;
                    }
                }

                num--;

                continue;
            }

            return -1;
        }

        return num;
    }

    public void UpdateCameraMenuState2(int inputIndex)
    {
        if (inputIndex >= 0 && inputIndex < items2.Count && items2[inputIndex].callback != null)
        {
            try
            {
                items2[inputIndex].callback();
            }
            catch (Exception exception)
            {
                LogWarning(BuildCameraMenuText5("Sentinel camera: ", GetMessage(exception)));
                UpdateCameraMenuState4("That didn't work. Try again.");
            }

            elapsedTime20 = 0f;
        }
    }

    public void UpdateCameraMenuState3(Vector3? inputVector3)
    {
        if (!AreEqual3(panelTransform4, null))
        {
            bool hasValue = inputVector3.HasValue;
            if (GetActiveSelf(GetGameObject(panelTransform4)) != hasValue)
            {
                SetActive(GetGameObject(panelTransform4), hasValue);
            }

            if (hasValue)
            {
                Vector3 val = GetInverseTransformPoint(panelTransform2, inputVector3.Value);
                SetAnchoredPosition(panelTransform4, new Vector2(val.x - GetSizeDelta(panelTransform4).x * 0.5f, val.y + GetSizeDelta(panelTransform4).y * 0.5f));
            }
        }
    }

    public Vector3 ComputeCameraMenuValue3(int inputIndex)
    {
        RectTransform field = items2[inputIndex].panelTransform;
        Rect          val   = GetRect(items2[inputIndex].panelTransform);

        return GetTransformPoint(field, val.center);
    }

    public void UpdateCameraMenuState4(string inputText)
    {
        if (!AreEqual3(labelText2, null))
        {
            SetText(labelText2, GetToUpperInvariant(inputText));
            elapsedTime19 = GetUnscaledTime() + 2.6f;
        }
    }

    public void Clamp01State(float inputValue, int inputIndex)
    {
        selectedIndex2 = inputIndex;
        foreach ((Graphic G, Func<Color> C) item in items5)
        {
            SetColor(item.G, item.C());
        }

        UpdateCameraMenuState();
        UpdateCameraMenuState10();
        MoveTowardsState(inputValue);
        UpdateCameraMenuState7();
        UpdateCameraMenuState8();
        float num = GetUnscaledTime();
        SetTexture(rawImage, camRig.Running ? camRig.Preview : null);
        SetEnabled(rawImage, AreDifferent(GetTexture(rawImage), null));
        SetText(labelText, camRig.Running ? "" : camRig.Status);
        SetColor(panelImage, GetA(Color.white, Mathf.Clamp01(1f - (num - elapsedTime18) / 0.35f) * 0.85f));
        UpdateCameraMenuState9(num);
        bool recording = camRig.Recording;
        if (GetActiveSelf(GetGameObject(panelTransform8)) != recording)
        {
            SetActive(GetGameObject(panelTransform8), recording);
        }

        if (recording)
        {
            SetText(labelText4, BuildCameraMenuText5("REC  ", GetFloorToInt(camRig.RecordSeconds)));
        }

        if (cameraCaptureRecorder != null && cameraCaptureRecorder.IsAvailable)
        {
            UpdateCameraMenuState4(cameraCaptureRecorder.FailureMessage == null ? "Video saved to Videos › Sentinel Camera" : BuildCameraMenuText5("Recording failed: ", cameraCaptureRecorder.FailureMessage));
            cameraCaptureRecorder = null;
        }

        bool flag = num < elapsedTime19;
        if (GetActiveSelf(GetGameObject(panelTransform3)) != flag)
        {
            SetActive(GetGameObject(panelTransform3), flag);
        }

        if (num < elapsedTime20)
        {
            return;
        }

        elapsedTime20 = num + 0.2f;
        foreach ((TMP_Text T, Func<string> V) item2 in items6)
        {
            SetText(item2.T, item2.V() ?? "");
        }
    }

    public void UpdateCameraMenuState5()
    {
        elapsedTime21  = 0f;
        selectedIndex3 = -1;
        if (AreDifferent(panelTransform7, null))
        {
            SetActive(GetGameObject(panelTransform7), false);
        }
    }

    public void UpdateCameraMenuState6()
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
        Color val4 = GetLerp;
        Color val5 = GetA(val, 0.3f);
        for (int i = 0; i < items2.Count; i++)
        {
            CameraMenuHelper @class = items2[i];
            if (@class.enum3 != CameraMenuElementKind.Bare)
            {
                bool flag = @class.valueProvider != null && @class.valueProvider();
                @class.elapsedTime = Mathf.MoveTowards(@class.elapsedTime, i == selectedIndex2 ? 1f : 0f, inputValue * 10f);
                float field = @class.elapsedTime;
                Color capturedThemeColor;
                Color capturedThemeColor2;
                Color val6;
                Color capturedThemeColor3;
                switch (@class.enum3)
                {
                    default:
                        capturedThemeColor  = Color.Lerp(flag ? val4 : themeColor4,                                                                                                       val5,        field);
                        capturedThemeColor2 = Color.Lerp(flag ? val : val3,                                                                                                               val2,        field);
                        val6                = Color.Lerp(flag || @class.enum3 == CameraMenuElementKind.Plain || @class.enum3 == CameraMenuElementKind.Toggle ? themeColor7 : themeColor8, themeColor7, field);
                        capturedThemeColor3 = flag ? val2 : val6;

                        break;

                    case CameraMenuElementKind.Record:
                        capturedThemeColor  = flag ? GetA(themeColor9,               0.34f + 0.1f * field) : Color.Lerp(themeColor4, GetA(themeColor9, 0.24f), field);
                        capturedThemeColor2 = flag ? themeColor9 : GetA(themeColor9, Mathf.Lerp(0.55f, 0.95f, field));
                        val6                = themeColor7;
                        capturedThemeColor3 = flag ? themeColor7 : themeColor9;

                        break;

                    case CameraMenuElementKind.Primary:
                        capturedThemeColor  = GetA(val, Mathf.Lerp(0.24f, 0.4f, field));
                        capturedThemeColor2 = Color.Lerp(val2, Color.white, 0.4f * field);
                        val6                = capturedThemeColor3 = themeColor7;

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
                    SetColor(@class.labelText2, val6);
                }
            }
        }
    }

    private void UpdateCameraMenuState7()
    {
        float num = 20f;
        foreach (CameraMenuHelper2 item in items3)
        {
            bool flag = item.valueProvider();
            if (GetActiveSelf(GetGameObject(item.panelTransform)) != flag)
            {
                SetActive(GetGameObject(item.panelTransform), flag);
            }

            if (flag)
            {
                SetAnchoredPosition(item.panelTransform, new Vector2(num, GetAnchoredPosition(item.panelTransform).y));
                num += item.elapsedTime + 10f;
            }
        }
    }

    private void UpdateCameraMenuState8()
    {
        if (!AreEqual3(labelText5, null))
        {
            string capturedDisplayText = selectedIndex4 != 1 || selectedIndex2 < 0 || selectedIndex2 >= items2.Count ? "" : items2[selectedIndex2].displayText ?? "";
            if (AreDifferent2(GetText(labelText5), capturedDisplayText))
            {
                SetText(labelText5, capturedDisplayText);
            }
        }
    }

    private void UpdateCameraMenuState9(float inputValue)
    {
        if (elapsedTime21 > 0f)
        {
            float num = elapsedTime21 - inputValue;
            if (num <= 0f)
            {
                elapsedTime21 = 0f;
                UpdateCameraMenuState12();
            }
            else
            {
                int num2 = Mathf.CeilToInt(num);
                if (num2 != selectedIndex3)
                {
                    selectedIndex3 = num2;
                    SetText(labelText3, num2.ToString());
                    CameraPalette.SetClickSound();
                }

                SetLocalScale(panelTransform7, Vector3.one * (1f + 0.08f * (num - Mathf.Floor(num))));
            }
        }

        bool flag = elapsedTime21 > 0f;
        if (GetActiveSelf(GetGameObject(panelTransform7)) != flag)
        {
            SetActive(GetGameObject(panelTransform7), flag);
        }
    }

    private void UpdateCameraMenuState10()
    {
        if (items4.Count == 0 || AreDifferent(texture, null) && !(GetUnscaledTime() >= elapsedTime17))
        {
            return;
        }

        float num  = default;
        float num2 = default;
        float num3 = default;
        Color.RGBToHSV(CurrentColor, out num, out num2, out num3);
        if (AreDifferent(texture, null) && Mathf.Abs(Mathf.DeltaAngle(num * 360f, elapsedTime16 * 360f)) < 0.5f)
        {
            return;
        }

        elapsedTime16 = num;
        elapsedTime17 = GetUnscaledTime() + 0.25f;
        Texture2D val = CameraPalette.GetMenuIcon;
        if (AreEqual3(val, null))
        {
            foreach (RawImage item in items4)
            {
                SetEnabled(item, false);
            }

            return;
        }

        if (AreEqual3(texture, null))
        {
            Texture2D val2 = CreateTexture2D(192, 192, (TextureFormat)4, true);
            SetName(val2, "Sentinel camera logo");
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
            foreach (RawImage item2 in items4)
            {
                SetTexture(item2, val);
            }

            return;
        }

        SetPixels(texture, array);
        Apply(texture, true);
        foreach (RawImage item3 in items4)
        {
            SetTexture(item3, texture);
        }
    }

    private void UpdateCameraMenuState11()
    {
        if (elapsedTime21 > 0f)
        {
            elapsedTime21 = 0f;
            UpdateCameraMenuState4("Timer cancelled");

            return;
        }

        int value = camRig.Settings.Timer.Value;
        if (value <= 0)
        {
            UpdateCameraMenuState12();

            return;
        }

        elapsedTime21  = GetUnscaledTime() + value;
        selectedIndex3 = -1;
    }

    private void UpdateCameraMenuState12()
    {
        if (camRig.Snap())
        {
            elapsedTime18 = GetUnscaledTime();
            CameraPalette.OpenSound();
            UpdateCameraMenuState4("Photo saved to Pictures › Sentinel Camera");
        }
        else
        {
            UpdateCameraMenuState4(camRig.Running ? "Still saving the last photo" : "The camera isn't running");
        }
    }

    private void StopRecordingState()
    {
        if (camRig.Recording)
        {
            cameraCaptureRecorder = camRig.CurrentCameraCaptureRecorder;
            camRig.StopRecording();
            UpdateCameraMenuState4("Saving video…");
        }
        else if (!camRig.StartRecording())
        {
            UpdateCameraMenuState4(camRig.Running ? "Can't record right now" : "The camera isn't running");
        }
    }

    private void UpdateCameraMenuState13(int inputIndex)
    {
        selectedIndex4 = inputIndex;
        SetActive(GetGameObject(panelTransform5), inputIndex == 0);
        SetActive(GetGameObject(panelTransform6), inputIndex == 1);
        SetActive(GetGameObject(panelTransform),  inputIndex == 0);
        elapsedTime20 = 0f;
    }

    private static string GetFloorToInt(float inputValue)
    {
        int num = Mathf.FloorToInt(inputValue);

        return BuildCameraMenuText6((num / 60).ToString("00"), ":", (num % 60).ToString("00"));
    }

    private CameraMenuHelper AddResult(Transform inputTransform, CameraMenuElementKind inputCameraMenuElementKind, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, string inputText2, Action inputAction, Func<bool> inputFuncBool = null, string inputText3 = null)
    {
        CameraMenuHelper @class = new()
        {
                enum3         = inputCameraMenuElementKind,
                callback      = inputAction,
                valueProvider = inputFuncBool,
                displayText   = inputText3,
        };

        @class.panelImage     = AddComponentResult2(inputTransform, "Button",      inputValue, inputValue2, inputValue3, inputValue4, CameraUiResources.sprite,  2.6666667f, null);
        @class.panelImage2    = AddComponentResult2(inputTransform, "Button edge", inputValue, inputValue2, inputValue3, inputValue4, CameraUiResources.sprite3, 2.6666667f, null);
        @class.panelTransform = GetRectTransform(@class.panelImage);
        if (inputText != null && inputText2 != null)
        {
            @class.labelText  = ComputeCameraMenuValue8(inputTransform, inputText, inputValue, inputValue2 + inputValue4                   * 0.13f, inputValue3, inputValue4       * 0.44f, Mathf.Min(46f, inputValue4 * 0.28f), null);
            @class.labelText2 = ComputeCameraMenuValue7(inputTransform, inputText2, inputValue             + 6f, inputValue2 + inputValue4 * 0.58f, inputValue3 - 12f, inputValue4 * 0.3f, 24f, null, (TextAlignmentOptions)514, true);
        }
        else if (inputText != null)
        {
            @class.labelText = ComputeCameraMenuValue8(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, Mathf.Min(inputValue3, inputValue4) * 0.4f, null);
        }
        else if (inputText2 != null)
        {
            @class.labelText2 = ComputeCameraMenuValue7(inputTransform, inputText2, inputValue, inputValue2, inputValue3, inputValue4, 26f, null, (TextAlignmentOptions)514, true);
        }

        if (AreDifferent(@class.labelText2, null))
        {
            SetEnableAutoSizing(@class.labelText2, true);
            SetFontSizeMax(@class.labelText2, GetFontSize(@class.labelText2));
            SetFontSizeMin(@class.labelText2, GetFontSize(@class.labelText2) * 0.7f);
        }

        items2.Add(@class);

        return @class;
    }

    private void UpdateCameraMenuState14(Transform inputTransform, float inputValue, string inputText, string inputText2, Action inputAction, Func<bool> inputFuncBool) => AddResult(inputTransform, CameraMenuElementKind.Nav, 20f, inputValue, 164f, 112f, inputText, inputText2, inputAction, inputFuncBool);

    private CameraMenuHelper AddResult2(Transform inputTransform, CameraMenuElementKind inputCameraMenuElementKind, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, Func<string> inputFuncString, Action inputAction, Func<bool> inputFuncBool = null, string inputText2 = null)
    {
        CameraMenuHelper @class = AddResult(inputTransform, inputCameraMenuElementKind, inputValue, inputValue2, inputValue3, inputValue4, null, null, inputAction, inputFuncBool, inputText2);
        ComputeCameraMenuValue7(inputTransform, inputText, inputValue + 12f, inputValue2 + inputValue4 * 0.15f, inputValue3 - 24f, inputValue4 * 0.3f, 24f, () =>
                                                                                                                                                            {
                                                                                                                                                                return themeColor8;
                                                                                                                                                            }, (TextAlignmentOptions)514, true);

        @class.labelText2 = ComputeCameraMenuValue7(inputTransform, "", inputValue + 12f, inputValue2 + inputValue4 * 0.43f, inputValue3 - 24f, inputValue4 * 0.44f, 40f, null, (TextAlignmentOptions)514, true);
        items6.Add((@class.labelText2, inputFuncString));

        return @class;
    }

    private void UpdateCameraMenuState15(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, Func<bool> inputFuncBool, Action<bool> inputActionBool, string inputText2) =>
            AddResult2(inputTransform, CameraMenuElementKind.Toggle, inputValue, inputValue2, inputValue3, inputValue4, inputText, () => !inputFuncBool() ? "OFF" : "ON", () =>
                                                                                                                                                                          {
                                                                                                                                                                              inputActionBool(!inputFuncBool());
                                                                                                                                                                          }, inputFuncBool, inputText2);

    private void ClampState(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, string inputText, string[] inputStringArray, Func<int> inputFuncInt, Action<int> inputActionInt, string inputText2)
    {
        int selectedIndex = inputStringArray.Length;
        Action capturedCallback = () =>
                                  {
                                      inputActionInt((inputFuncInt() + selectedIndex - 1) % selectedIndex);
                                  };

        Action capturedCallback2 = () =>
                                   {
                                       inputActionInt((inputFuncInt() + 1) % selectedIndex);
                                   };

        AddResult(inputTransform, CameraMenuElementKind.Plain, inputValue, inputValue2, 128f, inputValue4, null, null, capturedCallback, null, inputText2);
        UpdateCameraMenuState16(inputTransform, inputValue + 64f, inputValue2 + inputValue4 * 0.5f, 34f, false, () =>
                                                                                                                {
                                                                                                                    return themeColor7;
                                                                                                                });

        AddResult2(inputTransform, CameraMenuElementKind.Plain, inputValue              + 128f + 12f, inputValue2, inputValue3 - 280f, inputValue4, inputText, () => inputStringArray[Mathf.Clamp(inputFuncInt(), 0, selectedIndex - 1)], capturedCallback2, null, inputText2);
        AddResult(inputTransform, CameraMenuElementKind.Plain, inputValue + inputValue3 - 128f, inputValue2, 128f, inputValue4, null, null, capturedCallback2, null, inputText2);
        UpdateCameraMenuState16(inputTransform, inputValue + inputValue3 - 64f, inputValue2 + inputValue4 * 0.5f, 34f, true, () =>
                                                                                                                             {
                                                                                                                                 return themeColor7;
                                                                                                                             });
    }

    private void RunEncoder(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, string inputText, float inputValue4, float inputValue5, float inputValue6, Func<float> inputFuncFloat, Action<float> inputActionFloat, Func<float, string> inputFuncFloatString)
    {
        ComputeCameraMenuValue7(inputTransform, inputText, inputValue, inputValue2, inputValue3, 40f, 24f, () =>
                                                                                                           {
                                                                                                               return themeColor8;
                                                                                                           }, (TextAlignmentOptions)513, true);

        float num  = inputValue2 + 48f;
        float num2 = num         + 52f;
        AddResult(inputTransform, CameraMenuElementKind.Plain, inputValue, num, 120f, 104f, null, null, () =>
                                                                                                        {
                                                                                                            ClampState2(inputFuncFloat, inputActionFloat, inputValue4, inputValue5, inputValue6, -1f);
                                                                                                        });

        ComputeCameraMenuValue6(inputTransform, "Minus", inputValue + 60f - 19f, num2 - 3f, 38f, 6f, () =>
                                                                                                     {
                                                                                                         return !(inputFuncFloat() <= inputValue4 + 0.0001f) ? themeColor7 : GetA(themeColor8, 0.45f);
                                                                                                     });

        ComputeCameraMenuValue4(inputTransform, BuildCameraMenuText5(inputText, " value"), inputValue + 120f + 12f, num, inputValue3 - 264f, 104f);
        items6.Add((ComputeCameraMenuValue7(inputTransform, "", inputValue + 120f + 12f, num, inputValue3 - 264f, 104f, 44f, () =>
                                                                                                                             {
                                                                                                                                 return themeColor7;
                                                                                                                             }, (TextAlignmentOptions)514, true), () => inputFuncFloatString(inputFuncFloat())));

        AddResult(inputTransform, CameraMenuElementKind.Plain, inputValue + inputValue3 - 120f, num, 120f, 104f, null, null, () =>
                                                                                                                             {
                                                                                                                                 ClampState2(inputFuncFloat, inputActionFloat, inputValue4, inputValue5, inputValue6, 1f);
                                                                                                                             });

        Func<Color> capturedValueProvider = () =>
                                            {
                                                return !(inputFuncFloat() >= inputValue5 - 0.0001f) ? themeColor7 : GetA(themeColor8, 0.45f);
                                            };

        ComputeCameraMenuValue6(inputTransform, "Plus", inputValue + inputValue3 - 60f - 19f, num2 - 3f,  38f, 6f,  capturedValueProvider);
        ComputeCameraMenuValue6(inputTransform, "Plus", inputValue + inputValue3 - 60f - 3f,  num2 - 19f, 6f,  38f, capturedValueProvider);
    }

    private void ClampState2(Func<float> inputFuncFloat, Action<float> inputActionFloat, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        float num = Mathf.Clamp((float)GetRound(Mathf.Round((inputFuncFloat() + inputValue4 * inputValue3) / inputValue3) * inputValue3, 3), inputValue, inputValue2);
        if (Mathf.Abs(num - inputFuncFloat()) > 0.0001f)
        {
            inputActionFloat(num);
        }
    }

    private static Color CreateColor(float inputValue) => new(inputValue, inputValue * 1.02f, inputValue * 1.1f, 1f);

    private static Color GetA(Color inputColor, float inputValue)
    {
        inputColor.a = inputValue;

        return inputColor;
    }

    private static RectTransform GetValue5f(Component inputComponent, float inputValue, float inputValue2, float inputValue3)
    {
        RectTransform val = (RectTransform)GetTransform2(inputComponent);
        SetPivot(val, new Vector2(0.5f,                  0.5f));
        SetAnchoredPosition(val, new Vector2(inputValue, 0f - inputValue2));
        SetLocalRotation(val, Quaternion.Euler(0f, 0f, inputValue3));

        return val;
    }

    private void UpdateCameraMenuState16(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, bool inputEnabled, Func<Color> inputFuncColor)
    {
        float num  = inputEnabled ? 1f : -1f;
        float num2 = inputValue3 * 0.354f;
        float num3 = inputValue                                                                                      + num * num2;
        GetValue5f(ComputeCameraMenuValue6(inputTransform, "Chevron", 0f, 0f, inputValue3, 6f, inputFuncColor), num3 - num * num2, inputValue2 - num2, num * -45f);
        GetValue5f(ComputeCameraMenuValue6(inputTransform, "Chevron", 0f, 0f, inputValue3, 6f, inputFuncColor), num3 - num * num2, inputValue2 + num2, num * 45f);
    }

    private void UpdateCameraMenuState17(Transform inputTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor)
    {
        (float, float)[] array = new (float, float)[2]
        {
                (inputValue, 1f),
                (inputValue + inputValue3, -1f),
        };

        for (int i = 0; i < array.Length; i++)
        {
            (float, float) tuple = array[i];
            float          item  = tuple.Item1;
            float          item2 = tuple.Item2;
            (float, float)[] array2 = new (float, float)[2]
            {
                    (inputValue2, 1f),
                    (inputValue2 + inputValue4, -1f),
            };

            for (int j = 0; j < array2.Length; j++)
            {
                (float num, float num2) = array2[j];
                ComputeCameraMenuValue6(inputTransform, "Corner", item2 > 0f ? item : item - inputValue5, num2 > 0f ? num : num - 4f,          inputValue5, 4f,          inputFuncColor);
                ComputeCameraMenuValue6(inputTransform, "Corner", item2 > 0f ? item : item - 4f,          num2 > 0f ? num : num - inputValue5, 4f,          inputValue5, inputFuncColor);
            }
        }
    }

    private Image ComputeCameraMenuValue4(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, Func<Color> inputFuncColor = null)
    {
        Image result = AddComponentResult2(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, CameraUiResources.sprite, 2.6666667f, inputFuncColor ?? (Func<Color>)(() =>
                                                                                                                                                                                               {
                                                                                                                                                                                                   return themeColor4;
                                                                                                                                                                                               }));

        AddComponentResult2(inputTransform, BuildCameraMenuText5(inputText, " edge"), inputValue, inputValue2, inputValue3, inputValue4, CameraUiResources.sprite3, 2.6666667f, () =>
                                                                                                                                                                                {
                                                                                                                                                                                    return CurrentColor3;
                                                                                                                                                                                });

        return result;
    }

    private Image ComputeCameraMenuValue5(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor) => AddComponentResult2(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, CameraUiResources.sprite, 48f / Mathf.Max(1f, inputValue5), inputFuncColor);

    private Image AddComponentResult2(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, Sprite inputSprite, float inputValue5, Func<Color> inputFuncColor)
    {
        Image val = GetGameObject(ComputeCameraMenuValue9(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<Image>();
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
            items5.Add((val, inputFuncColor));
            SetColor(val, inputFuncColor());
        }

        return val;
    }

    private Image ComputeCameraMenuValue6(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, Func<Color> inputFuncColor) => AddComponentResult2(inputTransform, inputText, inputValue, inputValue2, inputValue3, inputValue4, null, 1f, inputFuncColor);

    private TMP_Text ComputeCameraMenuValue7(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor, TextAlignmentOptions inputTextAlignmentOptions, bool inputEnabled = false, float inputValue6 = 0f) => AddComponentResult3(inputTransform, inputEnabled ? CameraUiResources.tMP_FontAsset2 : CameraUiResources.tMP_FontAsset, inputText, inputValue, inputValue2, inputValue3, inputValue4, inputValue5, inputFuncColor, inputTextAlignmentOptions, inputValue6);

    private TMP_Text ComputeCameraMenuValue8(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor) => AddComponentResult3(inputTransform, CameraUiResources.tMP_FontAsset3, AreDifferent(CameraUiResources.tMP_FontAsset3, null) ? inputText : "", inputValue, inputValue2, inputValue3, inputValue4, inputValue5, inputFuncColor, (TextAlignmentOptions)514, 0f);

    private TMP_Text AddComponentResult3(Transform inputTransform, TMP_FontAsset inputTMP_FontAsset, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, Func<Color> inputFuncColor, TextAlignmentOptions inputTextAlignmentOptions, float inputValue6)
    {
        TextMeshProUGUI val = GetGameObject(ComputeCameraMenuValue9(inputTransform, "Text", inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<TextMeshProUGUI>();
        if (AreDifferent(inputTMP_FontAsset, null))
        {
            SetFont(val, inputTMP_FontAsset);
        }

        if (AreDifferent(inputTMP_FontAsset, null) && AreEqual3(inputTMP_FontAsset, CameraUiResources.tMP_FontAsset) && AreDifferent(CameraUiResources.material, null))
        {
            SetFontSharedMaterial(val, CameraUiResources.material);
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
            items5.Add((val, inputFuncColor));
            SetColor(val, inputFuncColor());
        }

        return val;
    }

    private RectTransform ComputeCameraMenuValue9(Transform inputTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4)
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

    private void AddComponentState2(RectTransform inputRectTransform)
    {
        panelTransform2 = ComputeCameraMenuValue9(inputRectTransform, "Menu", 40f, 40f, 1920f, 1080f);
        Transform field = panelTransform2;
        ComputeCameraMenuValue5(field, "Screen", 0f, 0f, 1920f, 1080f, 36f, () =>
                                                                            {
                                                                                return themeColor3;
                                                                            });

        UpdateCameraMenuState17(field, 14f, 14f, 1892f, 1052f, 44f, () =>
                                                                    {
                                                                        return GetA(CurrentColor2, 0.8f);
                                                                    });

        AddComponentState3(field);
        UpdateCameraMenuState18(field);
        panelTransform5 = ComputeCameraMenuValue9(field, "Camera page", 0f, 0f, 1920f, 1080f);
        AddComponentState4(panelTransform5);
        AddState3(panelTransform5);
        SetModeState(panelTransform5);
        panelTransform6 = ComputeCameraMenuValue9(field, "Settings page", 0f, 0f, 1920f, 1080f);
        UpdateCameraMenuState20(panelTransform6);
        SetActive(GetGameObject(panelTransform6), false);
        panelTransform4 = ComputeCameraMenuValue9(field, "Finger", 0f, 0f, 40f, 40f);
        Image val = GetGameObject(panelTransform4).AddComponent<Image>();
        SetSprite(val, CameraUiResources.sprite7);
        SetRaycastTarget(val, false);
        items5.Add((val, () =>
                         {
                             return CurrentColor2;
                         }));

        AddComponentResult2(panelTransform4, "Finger core", 14f, 14f, 12f, 12f, CameraUiResources.sprite5, 1f, () =>
                                                                                                               {
                                                                                                                   return themeColor7;
                                                                                                               });

        SetActive(GetGameObject(panelTransform4), false);
    }

    private void AddComponentState3(Transform inputTransform)
    {
        RawImage val = GetGameObject(ComputeCameraMenuValue9(inputTransform, "Logo", 28f, 24f, 52f, 52f)).AddComponent<RawImage>();
        SetRaycastTarget(val, false);
        items4.Add(val);
        TMP_Text val2 = ComputeCameraMenuValue7(inputTransform, "", 96f, 22f, 900f, 56f, 34f, () =>
                                                                                              {
                                                                                                  return themeColor7;
                                                                                              }, (TextAlignmentOptions)513, true);

        SetRichText(val2, true);
        items6.Add((val2, () =>
                          {
                              string[] array = new string[6];
                              array[0] = "<color=#";
                              array[1] = GetToHtmlStringRGB(CurrentColor);
                              array[2] = ">SENTINEL</color><color=#";
                              array[3] = GetToHtmlStringRGB(themeColor8);
                              array[4] = ">  /  </color>";
                              array[5] = selectedIndex4 == 0 ? "CAMERA" : "SETTINGS";

                              return Concat(array);
                          }));

        AddResult(inputTransform, CameraMenuElementKind.Plain, 1832f, 20f, 64f, 64f, null, null, callback);
        GetValue5f(ComputeCameraMenuValue6(inputTransform, "Close mark", 0f, 0f, 28f, 4f, () =>
                                                                                          {
                                                                                              return themeColor7;
                                                                                          }), 1864f, 52f, 45f);

        GetValue5f(ComputeCameraMenuValue6(inputTransform, "Close mark", 0f, 0f, 28f, 4f, () =>
                                                                                          {
                                                                                              return themeColor7;
                                                                                          }), 1864f, 52f, -45f);

        ComputeCameraMenuValue6(inputTransform, "Header line", 24f, 100f, 1872f, 3f, () =>
                                                                                     {
                                                                                         return CurrentColor3;
                                                                                     });
    }

    private void UpdateCameraMenuState18(Transform inputTransform)
    {
        UpdateCameraMenuState14(inputTransform, 120f, "\ue714", "CAMERA", () =>
                                                                          {
                                                                              UpdateCameraMenuState13(0);
                                                                          }, () => selectedIndex4 == 0);

        UpdateCameraMenuState14(inputTransform, 244f, "\ue713", "SETTINGS", () =>
                                                                            {
                                                                                UpdateCameraMenuState13(1);
                                                                            }, () => selectedIndex4 == 1);

        UpdateCameraMenuState14(inputTransform, 368f, "\ue73f", "RECENTER", callback2, null);
        ComputeCameraMenuValue6(inputTransform, "Sidebar line", 200f, 120f, 3f, 936f, () =>
                                                                                      {
                                                                                          return CurrentColor3;
                                                                                      });
    }

    private void AddComponentState4(Transform inputTransform)
    {
        ComputeCameraMenuValue4(inputTransform, "Picture frame", 216f, 138f, 1124f, 644f);
        ComputeCameraMenuValue5(inputTransform, "Video", 230f, 152f, 1096f, 616f, 6f, () =>
                                                                                      {
                                                                                          return themeColor6;
                                                                                      });

        UpdateCameraMenuState17(inputTransform, 221f, 143f, 1114f, 634f, 54f, () =>
                                                                              {
                                                                                  return CurrentColor2;
                                                                              });

        Transform field = panelTransform;
        Image capturedPanelImage = ComputeCameraMenuValue5(field, "Video", 0f, 0f, 1096f, 616f, 6f, () =>
                                                                                                    {
                                                                                                        return themeColor6;
                                                                                                    });

        SetShowMaskGraphic(GetGameObject(capturedPanelImage).AddComponent<Mask>(), true);
        rawImage = GetGameObject(ComputeCameraMenuValue9(GetTransform2(capturedPanelImage), "Feed", 0f, 0f, 1096f, 616f)).AddComponent<RawImage>();
        SetRaycastTarget(rawImage, false);
        panelImage = ComputeCameraMenuValue6(GetTransform2(capturedPanelImage), "Flash", 0f, 0f, 1096f, 616f, null);
        SetColor(panelImage, GetA(Color.white, 0f));
        AddComponentResult2(field, "Video edge", 0f, 0f, 1096f, 616f, CameraUiResources.sprite2, 8f, () =>
                                                                                                     {
                                                                                                         return GetA(CurrentColor, 0.22f);
                                                                                                     });

        labelText = ComputeCameraMenuValue7(field, "", 40f, 0f, 1016f, 616f, 28f, () =>
                                                                                  {
                                                                                      return themeColor8;
                                                                                  }, (TextAlignmentOptions)514);

        AddState2(field, "\ue77b", "ROLL LOCK", 196f, () => camRig.Settings.HeadLock.Value);
        AddState2(field, "\ue895", "FLIPPED",   170f, () => camRig.Flipped);
        panelTransform7 = GetValue5f(ComputeCameraMenuValue9(field, "Countdown", 0f, 0f, 200f, 200f), 548f, 308f, 0f);
        AddComponentResult2(panelTransform7, "Count disc", 0f, 0f, 200f, 200f, CameraUiResources.sprite5, 1f, () =>
                                                                                                              {
                                                                                                                  return themeColor10;
                                                                                                              });

        AddComponentResult2(panelTransform7, "Count ring", 0f, 0f, 200f, 200f, CameraUiResources.sprite7, 1f, () =>
                                                                                                              {
                                                                                                                  return CurrentColor2;
                                                                                                              });

        labelText3 = ComputeCameraMenuValue7(panelTransform7, "", 0f, -4f, 200f, 200f, 110f, () =>
                                                                                             {
                                                                                                 return themeColor7;
                                                                                             }, (TextAlignmentOptions)514, true);

        SetActive(GetGameObject(panelTransform7), false);
        panelTransform8 = ComputeCameraMenuValue9(field, "Recording", 20f, 20f, 200f, 50f);
        UpdateCameraMenuState19(panelTransform8, 200f, 50f, () =>
                                                            {
                                                                return GetA(themeColor9, 0.85f);
                                                            });

        AddComponentResult2(panelTransform8, "Rec dot", 18f, 17f, 16f, 16f, CameraUiResources.sprite5, 1f, () =>
                                                                                                           {
                                                                                                               return GetA(themeColor9, 0.6f + 0.4f * Mathf.Sin(CameraMenuCallbackState.GetUnscaledTime() * 4f));
                                                                                                           });

        labelText4 = ComputeCameraMenuValue7(panelTransform8, "REC  00:00", 44f, 0f, 150f, 50f, 22f, () =>
                                                                                                     {
                                                                                                         return themeColor7;
                                                                                                     }, (TextAlignmentOptions)513, true);

        SetActive(GetGameObject(panelTransform8), false);
        panelTransform3 = ComputeCameraMenuValue9(field, "Toast", 148f, 20f, 800f, 54f);
        UpdateCameraMenuState19(panelTransform3, 800f, 54f, () =>
                                                            {
                                                                return CurrentColor3;
                                                            });

        labelText2 = ComputeCameraMenuValue7(panelTransform3, "", 12f, 0f, 776f, 54f, 22f, () =>
                                                                                           {
                                                                                               return themeColor7;
                                                                                           }, (TextAlignmentOptions)514, true);

        SetEnableAutoSizing(labelText2, true);
        SetFontSizeMin(labelText2, 14f);
        SetFontSizeMax(labelText2, 22f);
        SetActive(GetGameObject(panelTransform3), false);
    }

    private void UpdateCameraMenuState19(Transform inputTransform, float inputValue, float inputValue2, Func<Color> inputFuncColor)
    {
        AddComponentResult2(inputTransform, "Badge", 0f, 0f, inputValue, inputValue2, CameraUiResources.sprite, 2.6666667f, () =>
                                                                                                                            {
                                                                                                                                return themeColor10;
                                                                                                                            });

        AddComponentResult2(inputTransform, "Badge edge", 0f, 0f, inputValue, inputValue2, CameraUiResources.sprite3, 2.6666667f, inputFuncColor);
    }

    private void AddState2(Transform inputTransform, string inputText, string inputText2, float inputValue, Func<bool> inputFuncBool)
    {
        RectTransform val = ComputeCameraMenuValue9(inputTransform, inputText2, 20f, 550f, inputValue, 46f);
        UpdateCameraMenuState19(val, inputValue, 46f, () =>
                                                      {
                                                          return CurrentColor3;
                                                      });

        ComputeCameraMenuValue8(val, inputText, 10f, 5f, 36f, 36f, 20f, () =>
                                                                        {
                                                                            return CurrentColor2;
                                                                        });

        ComputeCameraMenuValue7(val, inputText2, 50f, 0f, inputValue - 58f, 46f, 21f, () =>
                                                                                      {
                                                                                          return themeColor7;
                                                                                      }, (TextAlignmentOptions)513, true);

        SetActive(GetGameObject(val), false);
        items3.Add(new CameraMenuHelper2
        {
                panelTransform = val,
                valueProvider  = inputFuncBool,
                elapsedTime    = inputValue,
        });
    }

    private void AddState3(Transform inputTransform)
    {
        ComputeCameraMenuValue4(inputTransform, "Adjust", 1364f, 138f, 532f, 644f);
        RunEncoder(inputTransform, 1392f, 166f, 476f, "FIELD OF VIEW", 30f, 130f, 10f, () => camRig.Settings.Fov.Value, value =>
                                                                                                                        {
                                                                                                                            camRig.Settings.Fov.Value = value;
                                                                                                                        }, num =>
                                                                                                                           {
                                                                                                                               return CameraMenuCallbackState.BuildCameraMenuText4(Mathf.RoundToInt(num).ToString(), "°");
                                                                                                                           });

        RunEncoder(inputTransform, 1392f, 360f, 476f, "SMOOTHING", 0f, 1f, 0.1f, () => camRig.Settings.Smooth.Value, value =>
                                                                                                                     {
                                                                                                                         camRig.Settings.Smooth.Value = value;
                                                                                                                     }, num =>
                                                                                                                        {
                                                                                                                            return CameraMenuCallbackState.BuildCameraMenuText4(Mathf.RoundToInt(num * 100f).ToString(), "%");
                                                                                                                        });

        ComputeCameraMenuValue6(inputTransform, "Adjust line", 1392f, 560f, 476f, 3f, () =>
                                                                                      {
                                                                                          return CurrentColor3;
                                                                                      });

        ComputeCameraMenuValue7(inputTransform, "COLOUR", 1392f, 590f, 476f, 40f, 24f, () =>
                                                                                       {
                                                                                           return themeColor8;
                                                                                       }, (TextAlignmentOptions)513, true);

        ComputeCameraMenuValue4(inputTransform, "Colour value", 1392f, 638f, 476f, 84f);
        AddComponentResult2(inputTransform, "Swatch", 1418f, 663f, 34f, 34f, CameraUiResources.sprite5, 1f, () =>
                                                                                                            {
                                                                                                                return CurrentColor;
                                                                                                            });

        items6.Add((ComputeCameraMenuValue7(inputTransform, "", 1470f, 638f, 376f, 84f, 34f, () =>
                                                                                             {
                                                                                                 return themeColor7;
                                                                                             }, (TextAlignmentOptions)513, true), () => CameraPalette.GetName));

        ComputeCameraMenuValue7(inputTransform, "MATCHES YOUR SENTINEL COLOUR", 1392f, 732f, 476f, 34f, 20f, () =>
                                                                                                             {
                                                                                                                 return themeColor8;
                                                                                                             }, (TextAlignmentOptions)513, true);
    }

    private void SetModeState(Transform inputTransform)
    {
        ComputeCameraMenuValue4(inputTransform, "Controls", 216f, 820f, 1680f, 236f);
        AddResult(inputTransform, CameraMenuElementKind.Segment, 240f, 848f, 210f, 180f, "\ue9a6", "FIRST PERSON", () =>
                                                                                                                   {
                                                                                                                       camRig.SetMode(0);
                                                                                                                   }, () => camRig.Mode == 0);

        AddResult(inputTransform, CameraMenuElementKind.Segment, 460f, 848f, 214f, 180f, "\ue805", "THIRD PERSON", () =>
                                                                                                                   {
                                                                                                                       camRig.SetMode(2);
                                                                                                                   }, () => camRig.Mode == 2);

        AddResult(inputTransform, CameraMenuElementKind.Segment, 684f, 848f, 170f, 180f, "\ue8d4", "SELFIE", () =>
                                                                                                             {
                                                                                                                 camRig.SetMode(1);
                                                                                                             }, () => camRig.Mode == 1);

        AddResult(inputTransform, CameraMenuElementKind.Toggle, 876f,  848f, 186f, 180f, "\ue77b", "ROLL LOCK", camRig.ToggleHeadLock, () => camRig.Settings.HeadLock.Value);
        AddResult(inputTransform, CameraMenuElementKind.Toggle, 1072f, 848f, 150f, 180f, "\ue895", "FLIP",      camRig.ToggleFlip,     () => camRig.Flipped);
        AddResult(inputTransform, CameraMenuElementKind.Plain,  1244f, 848f, 156f, 180f, "\ue777", "RESET",     camRig.ResetAll);
        CameraMenuHelper @class = AddResult(inputTransform, CameraMenuElementKind.Primary, 1422f, 848f, 220f, 180f, "\ue722", "PHOTO", UpdateCameraMenuState11);
        items6.Add((@class.labelText2, () => !(elapsedTime21 > 0f) ? "PHOTO" : "CANCEL"));
        CameraMenuHelper cameraMenuHelper = AddResult(inputTransform, CameraMenuElementKind.Record, 1652f, 848f, 220f, 180f, "\ue7c8", "RECORD", StopRecordingState, () => camRig.Recording);
        items6.Add((cameraMenuHelper.labelText2, () => !camRig.Recording ? "RECORD" : "STOP"));
        if (AreDifferent(CameraUiResources.tMP_FontAsset3, null))
        {
            items6.Add((cameraMenuHelper.labelText, () => !camRig.Recording ? "\ue7c8" : "\ue71a"));
        }
    }

    private void UpdateCameraMenuState20(Transform inputTransform)
    {
        CamSettings camSettings = camRig.Settings;
        ClampState(inputTransform, 216f, 150f, 820f, 160f, "OPEN BUTTON", new string[4] { "X", "Y", "A", "B", }, () => camSettings.Button.Value, value =>
                                                                                                                                                 {
                                                                                                                                                     camSettings.Button.Value = value;
                                                                                                                                                 }, "The controller button that shows and hides the camera");

        UpdateCameraMenuState15(inputTransform, 1076f, 150f, 820f, 160f, "PRESS TWICE", () => camSettings.DoublePress.Value, value =>
                                                                                                                             {
                                                                                                                                 camSettings.DoublePress.Value = value;
                                                                                                                             }, "Press the button twice to show or hide the camera");

        int[] array = new int[4];
        array = new[] { 0, 3, 5, 10, };
        int[] intArray = array;
        ClampState(inputTransform, 216f, 344f, 820f, 160f, "PHOTO TIMER", new string[4] { "OFF", "3 S", "5 S", "10 S", }, () => Mathf.Max(0, Array.IndexOf(intArray, camSettings.Timer.Value)), num =>
                                                                                                                                                                                                {
                                                                                                                                                                                                    camSettings.Timer.Value = intArray[num];
                                                                                                                                                                                                }, "Countdown before a photo is taken");

        UpdateCameraMenuState15(inputTransform, 1076f, 344f, 820f, 160f, "CAMERA IN SHOTS", () => camSettings.ShowInShots.Value, value =>
                                                                                                                                 {
                                                                                                                                     camSettings.ShowInShots.Value = value;
                                                                                                                                 }, "The camera appears in your photos, videos and on the monitor");

        ClampState(inputTransform, 216f, 538f, 820f, 160f, "VIDEO RESOLUTION", new string[2] { "720P", "1080P", }, () => camSettings.VideoHeight.Value != 720 ? 1 : 0, num =>
                                                                                                                                                                       {
                                                                                                                                                                           camSettings.VideoHeight.Value = num == 0 ? 720 : 1080;
                                                                                                                                                                       }, "Size of the videos you record");

        ClampState(inputTransform, 1076f, 538f, 820f, 160f, "VIDEO FRAME RATE", new string[2] { "30 FPS", "60 FPS", }, () => camSettings.VideoFps.Value != 30 ? 1 : 0, num =>
                                                                                                                                                                       {
                                                                                                                                                                           camSettings.VideoFps.Value = num == 0 ? 30 : 60;
                                                                                                                                                                       }, "Higher is smoother, but takes more from your PC");

        float[] array2 = new float[3];
        array2 = new[] { 1f, 1.60000002f, 2.4000001f, };
        float[] floatArray = array2;
        ClampState(inputTransform, 216f, 732f, 820f, 160f, "THIRD PERSON DISTANCE", new string[3] { "CLOSE", "NORMAL", "FAR", }, () => GetLength(floatArray, camSettings.Distance.Value), num =>
                                                                                                                                                                                          {
                                                                                                                                                                                              camSettings.Distance.Value = floatArray[num];
                                                                                                                                                                                          }, "How far behind you the third person camera sits");

        UpdateCameraMenuState15(inputTransform, 1076f, 732f, 820f, 160f, "KEEP VIEW WHEN PUT AWAY", () => camSettings.KeepView.Value, value =>
                                                                                                                                      {
                                                                                                                                          camSettings.KeepView.Value = value;
                                                                                                                                      }, "The camera keeps its view and recording after you put it away");

        labelText5 = ComputeCameraMenuValue7(inputTransform, "", 216f, 948f, 1680f, 50f, 26f, () =>
                                                                                              {
                                                                                                  return themeColor8;
                                                                                              }, (TextAlignmentOptions)514);
    }

    private static int GetLength(float[] inputFloatArray, float inputValue)
    {
        int num = 0;
        for (int i = 1; i < inputFloatArray.Length; i++)
        {
            if (Mathf.Abs(inputFloatArray[i] - inputValue) < Mathf.Abs(inputFloatArray[num] - inputValue))
            {
                num = i;
            }
        }

        return num;
    }

    private string BuildCameraMenuText()
    {
        string[] array = new string[6];
        array[0] = "<color=#";
        array[1] = GetToHtmlStringRGB(CurrentColor);
        array[2] = ">SENTINEL</color><color=#";
        array[3] = GetToHtmlStringRGB(themeColor8);
        array[4] = ">  /  </color>";
        array[5] = selectedIndex4 == 0 ? "CAMERA" : "SETTINGS";

        return Concat(array);
    }

    private void UpdateCameraMenuState21() => UpdateCameraMenuState13(0);

    private bool AreEqual() => selectedIndex4 == 0;

    private void UpdateCameraMenuState22() => UpdateCameraMenuState13(1);

    private bool AreEqual2() => selectedIndex4 == 1;

    private bool CheckCameraMenuState() => camRig.Settings.HeadLock.Value;

    private bool GetFlipped() => camRig.Flipped;

    private float ComputeCameraMenuValue10() => camRig.Settings.Fov.Value;

    private void UpdateCameraMenuState23(float inputValue) => camRig.Settings.Fov.Value = inputValue;

    private float ComputeCameraMenuValue11() => camRig.Settings.Smooth.Value;

    private void UpdateCameraMenuState24(float inputValue) => camRig.Settings.Smooth.Value = inputValue;

    private void SetModeState2() => camRig.SetMode(0);

    private bool CheckCameraMenuState2() => camRig.Mode == 0;

    private void SetModeState3() => camRig.SetMode(2);

    private bool CheckCameraMenuState3() => camRig.Mode == 2;

    private void SetModeState4() => camRig.SetMode(1);

    private bool CheckCameraMenuState4() => camRig.Mode == 1;

    private bool CheckCameraMenuState5() => camRig.Settings.HeadLock.Value;

    private bool GetFlipped2() => camRig.Flipped;

    private string BuildCameraMenuText2()
    {
        if (!(elapsedTime21 > 0f))
        {
            return "PHOTO";
        }

        return "CANCEL";
    }

    private bool GetRecording() => camRig.Recording;

    private string BuildCameraMenuText3()
    {
        if (!camRig.Recording)
        {
            return "RECORD";
        }

        return "STOP";
    }

    private string BuildCameraMenuText4()
    {
        if (!camRig.Recording)
        {
            return "\ue7c8";
        }

        return "\ue71a";
    }

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetLayer(GameObject inputGameObject, int inputIndex) => inputGameObject.layer = inputIndex;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetPivot(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.pivot = inputPosition;

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;

    private static Vector2 GetSizeDelta(RectTransform inputRectTransform) => inputRectTransform.sizeDelta;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static bool GetActiveInHierarchy(GameObject inputGameObject) => inputGameObject.activeInHierarchy;

    private static Vector3 GetInverseTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.InverseTransformPoint(inputPosition);

    private static Rect GetRect(RectTransform inputRectTransform) => inputRectTransform.rect;

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildCameraMenuText5(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static bool AreEqual3(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static Vector3 GetTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformPoint(inputPosition);

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static void SetTexture(RawImage inputRawImage, Texture inputTexture) => inputRawImage.texture = inputTexture;

    private static Texture GetTexture(RawImage inputRawImage) => inputRawImage.texture;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void SetEnabled(Behaviour inputBehaviour, bool inputEnabled) => inputBehaviour.enabled = inputEnabled;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static Vector2 GetAnchoredPosition(RectTransform inputRectTransform) => inputRectTransform.anchoredPosition;

    private static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

    private static bool AreDifferent2(string inputText, string inputText2) => inputText != inputText2;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static Color GetPixelBilinear(Texture2D inputTexture2D, float inputValue, float inputValue2) => inputTexture2D.GetPixelBilinear(inputValue, inputValue2);

    private static void SetPixels(Texture2D inputTexture2D, Color[] inputColorArray) => inputTexture2D.SetPixels(inputColorArray);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled) => inputTexture2D.Apply(inputEnabled);

    private static string BuildCameraMenuText6(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static RectTransform GetRectTransform(Graphic inputGraphic) => inputGraphic.rectTransform;

    private static void SetEnableAutoSizing(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.enableAutoSizing = inputEnabled;

    private static float GetFontSize(TMP_Text inputTMP_Text) => inputTMP_Text.fontSize;

    private static void SetFontSizeMax(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMax = inputValue;

    private static void SetFontSizeMin(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMin = inputValue;

    private static double GetRound(double inputValue, int inputIndex) => Math.Round(inputValue, inputIndex);

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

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

    private static void SetShowMaskGraphic(Mask inputMask, bool inputEnabled) => inputMask.showMaskGraphic = inputEnabled;

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);

    private static string GetToHtmlStringRGB(Color inputColor) => ColorUtility.ToHtmlStringRGB(inputColor);

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    public sealed class CameraMenuHelper
    {

        public Action callback;

        public string displayText;

        public float elapsedTime;

        public CameraMenuElementKind enum3;

        public TMP_Text labelText;

        public TMP_Text labelText2;

        public Image panelImage;

        public Image         panelImage2;
        public RectTransform panelTransform;

        public Func<bool> valueProvider;
    }

    private sealed class CameraMenuHelper2
    {

        public float         elapsedTime;
        public RectTransform panelTransform;

        public Func<bool> valueProvider;
    }

    [Serializable]
    private sealed class CameraMenuCallbackState
    {
        public static readonly CameraMenuCallbackState instance = new();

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

        public static Func<Color> valueProvider18;

        public static Func<Color> valueProvider19;

        public static Func<Color> valueProvider20;

        public static Func<Color> valueProvider21;

        public static Func<Color> valueProvider22;

        public static Func<Color> valueProvider23;

        public static Func<Color> valueProvider24;

        public static Func<Color> valueProvider25;

        public static Func<Color> valueProvider26;

        public static Func<Color> valueProvider27;

        public static Func<Color> valueProvider28;

        public static Func<Color> valueProvider29;

        public static Func<Color> valueProvider30;

        public static Func<Color> valueProvider31;

        public static Func<Color> valueProvider32;

        public static Func<Color> valueProvider33;

        public static Func<Color> valueProvider34;

        public static Func<Color> valueProvider35;

        public static Func<Color> valueProvider36;

        public static Func<Color> valueProvider37;

        public static Func<Color> valueProvider38;

        public static Func<Color> valueProvider39;

        public static Func<float, string> valueProvider40;

        public static Func<float, string> valueProvider41;

        public static Func<Color> valueProvider42;

        public static Func<Color> valueProvider43;

        public static Func<Color> valueProvider44;

        public static Func<Color> valueProvider45;

        public static Func<string> valueProvider46;

        public static Func<Color> valueProvider47;

        public static Func<Color> valueProvider48;

        internal Color ComputeCameraMenuValue() => themeColor;

        internal Color ComputeCameraMenuValue2() => CurrentColor;

        internal Color ComputeCameraMenuValue3() => themeColor7;

        internal Color ComputeCameraMenuValue4() => themeColor;

        internal Color ComputeCameraMenuValue5() => CurrentColor;

        internal Color ComputeCameraMenuValue6() => CurrentColor;

        internal Color ComputeCameraMenuValue7() => themeColor8;

        internal Color ComputeCameraMenuValue8() => themeColor7;

        internal Color ComputeCameraMenuValue9() => themeColor7;

        internal Color ComputeCameraMenuValue10() => themeColor8;

        internal Color ComputeCameraMenuValue11() => themeColor7;

        internal Color ComputeCameraMenuValue12() => themeColor4;

        internal Color ComputeCameraMenuValue13() => CurrentColor3;

        internal Color ComputeCameraMenuValue14() => themeColor3;

        internal Color ComputeCameraMenuValue15() => GetA(CurrentColor2, 0.8f);

        internal Color ComputeCameraMenuValue16() => CurrentColor2;

        internal Color ComputeCameraMenuValue17() => themeColor7;

        internal Color ComputeCameraMenuValue18() => themeColor7;

        internal Color ComputeCameraMenuValue19() => themeColor7;

        internal Color ComputeCameraMenuValue20() => themeColor7;

        internal Color ComputeCameraMenuValue21() => CurrentColor3;

        internal Color ComputeCameraMenuValue22() => CurrentColor3;

        internal Color ComputeCameraMenuValue23() => themeColor6;

        internal Color ComputeCameraMenuValue24() => CurrentColor2;

        internal Color ComputeCameraMenuValue25() => themeColor6;

        internal Color ComputeCameraMenuValue26() => GetA(CurrentColor, 0.22f);

        internal Color ComputeCameraMenuValue27() => themeColor8;

        internal Color ComputeCameraMenuValue28() => themeColor10;

        internal Color ComputeCameraMenuValue29() => CurrentColor2;

        internal Color ComputeCameraMenuValue30() => themeColor7;

        internal Color ComputeCameraMenuValue31() => GetA(themeColor9, 0.85f);

        internal Color ComputeCameraMenuValue32() => GetA(themeColor9, 0.6f + 0.4f * Mathf.Sin(GetUnscaledTime() * 4f));

        internal Color ComputeCameraMenuValue33() => themeColor7;

        internal Color ComputeCameraMenuValue34() => CurrentColor3;

        internal Color ComputeCameraMenuValue35() => themeColor7;

        internal Color ComputeCameraMenuValue36() => themeColor10;

        internal Color ComputeCameraMenuValue37() => CurrentColor3;

        internal Color ComputeCameraMenuValue38() => CurrentColor2;

        internal Color ComputeCameraMenuValue39() => themeColor7;

        internal string BuildCameraMenuText(float inputValue) => BuildCameraMenuText4(Mathf.RoundToInt(inputValue).ToString(), "°");

        internal string BuildCameraMenuText2(float inputValue) => BuildCameraMenuText4(Mathf.RoundToInt(inputValue * 100f).ToString(), "%");

        internal Color ComputeCameraMenuValue40() => CurrentColor3;

        internal Color ComputeCameraMenuValue41() => themeColor8;

        internal Color ComputeCameraMenuValue42() => CurrentColor;

        internal Color ComputeCameraMenuValue43() => themeColor7;

        internal string BuildCameraMenuText3() => CameraPalette.GetName;

        internal Color ComputeCameraMenuValue44() => themeColor8;

        internal Color ComputeCameraMenuValue45() => themeColor8;

        internal static float GetUnscaledTime() => Time.unscaledTime;

        internal static string BuildCameraMenuText4(string inputText, string inputText2) => inputText + inputText2;
    }

    private sealed class CameraMenuCallbackState2
    {

        public Action<bool> callback;
        public Func<bool>   valueProvider;

        internal string BuildCameraMenuText()
        {
            if (!valueProvider())
            {
                return "OFF";
            }

            return "ON";
        }

        internal void UpdateCameraMenuState() => callback(!valueProvider());
    }

    private sealed class CameraMenuCallbackState3
    {
        public Action<int> callback;

        public int selectedIndex;

        public string[] stringArray;

        public Func<int> valueProvider;

        internal void UpdateCameraMenuState() => callback((valueProvider() + selectedIndex - 1) % selectedIndex);

        internal void UpdateCameraMenuState2() => callback((valueProvider() + 1) % selectedIndex);

        internal string ClampResult() => stringArray[Mathf.Clamp(valueProvider(), 0, selectedIndex - 1)];
    }

    private sealed class CameraMenuCallbackState4
    {

        public Action<float> callback;
        public CameraMenu    cameraMenu;

        public float elapsedTime;

        public float elapsedTime2;

        public float elapsedTime3;

        public Func<float> valueProvider;

        public Func<float, string> valueProvider2;

        internal void UpdateCameraMenuState() => cameraMenu.ClampState2(valueProvider, callback, elapsedTime, elapsedTime2, elapsedTime3, -1f);

        internal Color ComputeCameraMenuValue()
        {
            if (!(valueProvider() <= elapsedTime + 0.0001f))
            {
                return themeColor7;
            }

            return GetA(themeColor8, 0.45f);
        }

        internal string BuildCameraMenuText() => valueProvider2(valueProvider());

        internal void UpdateCameraMenuState2() => cameraMenu.ClampState2(valueProvider, callback, elapsedTime, elapsedTime2, elapsedTime3, 1f);

        internal Color ComputeCameraMenuValue2()
        {
            if (!(valueProvider() >= elapsedTime2 - 0.0001f))
            {
                return themeColor7;
            }

            return GetA(themeColor8, 0.45f);
        }
    }

    private sealed class CameraMenuCallbackState5
    {
        public CamSettings camSettings;

        public float[] floatArray;

        public int[] intArray;

        internal int ComputeCameraMenuValue() => camSettings.Button.Value;

        internal void UpdateCameraMenuState(int inputIndex) => camSettings.Button.Value = inputIndex;

        internal bool CheckCameraMenuState() => camSettings.DoublePress.Value;

        internal void UpdateCameraMenuState2(bool inputEnabled) => camSettings.DoublePress.Value = inputEnabled;

        internal int ComputeCameraMenuValue2() => Mathf.Max(0, Array.IndexOf(intArray, camSettings.Timer.Value));

        internal void UpdateCameraMenuState3(int inputIndex) => camSettings.Timer.Value = intArray[inputIndex];

        internal bool CheckCameraMenuState2() => camSettings.ShowInShots.Value;

        internal void UpdateCameraMenuState4(bool inputEnabled) => camSettings.ShowInShots.Value = inputEnabled;

        internal int ComputeCameraMenuValue3() => camSettings.VideoHeight.Value != 720 ? 1 : 0;

        internal void UpdateCameraMenuState5(int inputIndex) => camSettings.VideoHeight.Value = inputIndex == 0 ? 720 : 1080;

        internal int ComputeCameraMenuValue4() => camSettings.VideoFps.Value != 30 ? 1 : 0;

        internal void UpdateCameraMenuState6(int inputIndex) => camSettings.VideoFps.Value = inputIndex == 0 ? 30 : 60;

        internal int ComputeCameraMenuValue5() => GetLength(floatArray, camSettings.Distance.Value);

        internal void UpdateCameraMenuState7(int inputIndex) => camSettings.Distance.Value = floatArray[inputIndex];

        internal bool CheckCameraMenuState3() => camSettings.KeepView.Value;

        internal void UpdateCameraMenuState8(bool inputEnabled) => camSettings.KeepView.Value = inputEnabled;
    }

    private sealed class CameraMenuCallbackState6
    {
        public CameraMenu cameraMenu;

        public int selectedIndex;

        internal Color LerpResult() => Color.Lerp(themeColor2, CurrentColor, 0.35f * cameraMenu.floatArray[selectedIndex]);
    }
}