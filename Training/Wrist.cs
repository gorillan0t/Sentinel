using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class Wrist
{

    private const float elapsedTime = 0.75f;

    private const float elapsedTime2 = 0.06f;

    private const float elapsedTime3 = 0.051000003f;

    private const float elapsedTime4 = 0.01f;

    private const float elapsedTime5 = 0.003f;

    private const float elapsedTime6 = 0.013499999f;

    private const float elapsedTime7 = 0.002f;

    private const float elapsedTime8 = 0.03f;

    private const float elapsedTime9 = 0.0025f;

    private const float elapsedTime10 = 470f;

    private const float elapsedTime11 = 570f;

    private const float elapsedTime12 = 9.375E-05f;

    private const int selectedIndex = 40;

    private static readonly Color themeColor = new(0.94f, 0.95f, 0.96f);

    private static readonly Color themeColor2 = new(0.62f, 0.64f, 0.68f);

    private static readonly Color themeColor3 = new(0.13f, 0.135f, 0.15f, 1f);

    private static readonly Color themeColor4 = new(0.1f, 0.1f, 0.11f);

    private static readonly Color themeColor5 = new(0.62f, 0.63f, 0.66f);

    private static readonly Color themeColor6 = new(0.012f, 0.012f, 0.016f);

    private static readonly Color themeColor7 = new(0.055f, 0.055f, 0.06f);

    private static readonly Color themeColor8 = new(0.2f, 0.2f, 0.22f);

    private static readonly string displayText = GetContains(GetShortTimePattern(GetDateTimeFormat(GetCurrentCulture())), "t") ? "h:mm" : "HH:mm";

    private readonly Image[] imageArray = new Image[3];

    private readonly Image[] imageArray2 = new Image[40];

    private readonly List<Vector2> items = new();

    private readonly List<Object> items2 = new();

    private readonly RectTransform[] rectTransformArray = new RectTransform[3];

    private CanvasGroup canvasGroup;

    private string displayText2 = "not made yet";

    private string displayText3 = "";

    private float elapsedTime13 = float.NaN;

    private float elapsedTime14 = -10f;

    private float elapsedTime15;

    private float elapsedTime16;

    private float elapsedTime17 = 0.07f;

    private float elapsedTime18 = 0.07f;

    private float elapsedTime19 = -1f;

    private float elapsedTime20 = -1f;

    private float elapsedTime21 = 1f;

    private GameObject hostObject;

    private bool isEnabled;

    private bool isEnabled2;

    private bool isEnabled3;

    private bool isEnabled4;

    private TMP_Text labelText;

    private TMP_Text labelText10;

    private TMP_Text labelText11;

    private TMP_Text labelText12;

    private TMP_Text labelText13;

    private TMP_Text labelText14;

    private TMP_Text labelText15;

    private TMP_Text labelText2;

    private TMP_Text labelText3;

    private TMP_Text labelText4;

    private TMP_Text labelText5;

    private TMP_Text labelText6;

    private TMP_Text labelText7;

    private TMP_Text labelText8;

    private TMP_Text labelText9;

    private MeshFilter meshFilter;

    private MeshRenderer meshRenderer;

    private MeshRenderer meshRenderer2;

    private MeshRenderer meshRenderer3;

    private MeshRenderer meshRenderer4;

    private MeshRenderer meshRenderer5;

    private Image panelImage;

    private Image panelImage2;

    private RectTransform panelTransform;

    private int selectedIndex3 = -1;

    private int selectedIndex4 = -1;

    private int selectedIndex5 = -1;

    private int selectedIndex6 = -1;

    private int selectedIndex7;

    private SkinnedMeshRenderer skinnedMeshRenderer;

    private Transform targetTransform;

    private Transform targetTransform2;

    private Transform targetTransform3;

    private Transform targetTransform4;

    private Transform targetTransform5;

    private Transform targetTransform6;

    private Transform targetTransform7;

    private Vector3 worldPosition;

    private Vector3 worldPosition2 = Vector3.forward;

    private Vector3 worldPosition3 = Vector3.up;

    private Vector3 worldPosition4 = Vector3.up;

    private Vector3 worldPosition5;

    private Vector3 worldPosition6;

    private Vector3 worldPosition7 = Vector3.forward;

    static Wrist() { }

    public Wrist()
    {
        GetComponentState();
        SetOnBeforeRender(Clamp01State2);
    }

    public int Page { get; private set; }

    public Stats Stats { get; set; }

    public Packs Packs { get; set; }

    public Func<float, string> SpeedText { get; set; } = inputValue =>
                                                         {
                                                             return WristCallbackState.BuildWristText2(inputValue.ToString("0.0"), " m/s");
                                                         };

    public float Tilt { get; set; }

    public bool AtRest { get; set; }

    public bool Visible
    {
        get
        {
            if (AreDifferent(hostObject, null))
            {
                return GetActiveSelf(hostObject);
            }

            return false;
        }
    }

    public string TitleText
    {
        get
        {
            if (!AreDifferent(labelText6, null))
            {
                return "";
            }

            return GetText(labelText6);
        }
    }

    public string LineText
    {
        get
        {
            if (!AreDifferent(labelText3, null))
            {
                return "";
            }

            return GetText(labelText3);
        }
    }

    public Transform Root => panelTransform;

    public Transform Frame
    {
        get
        {
            if (!AreDifferent(hostObject, null))
            {
                return null;
            }

            return GetTransform2(hostObject);
        }
    }

    public string FitInfo
    {
        get
        {
            string[] array = new string[27];
            array[0]  = "skin crossings ";
            array[1]  = selectedIndex7.ToString();
            array[2]  = ", strap ";
            array[3]  = (elapsedTime17 * 200f).ToString("0.0");
            array[4]  = " across inside, centred ";
            array[5]  = (worldPosition5.magnitude * (AreDifferent(targetTransform5, null) ? Mathf.Abs(GetLossyScale(targetTransform5).x) : 1f) * 100f).ToString("0.0");
            array[6]  = " off the bone line, bone scale ";
            array[7]  = AreDifferent(targetTransform5, null) ? GetLossyScale(targetTransform5).x.ToString("0.###") : "?";
            array[8]  = ", forearm bone ";
            array[9]  = AreDifferent(targetTransform5, null) ? GetName(targetTransform5) : "missing";
            array[10] = ", fixed to ";
            array[11] = AreDifferent(hostObject, null) && AreDifferent(GetParent(GetTransform2(hostObject)), null) ? GetName(GetParent(GetTransform2(hostObject))) : "nothing";
            array[12] = ", strap middle ";
            array[13] = (elapsedTime15 * 100f).ToString("0.0");
            array[14] = " cm from the wrist joint, skin there ";
            array[15] = (elapsedTime16 * 100f).ToString("0");
            array[16] = "% moved by the hand, ";
            array[17] = displayText3;
            array[18] = ", outline ";
            array[19] = BuildWristText();
            array[20] = AreDifferent(targetTransform4, null) && GetActiveSelf(GetGameObject(targetTransform4)) ? BuildWristText3(", case base ", (GetLocalScale(targetTransform4).y * 100f).ToString("0.0"), " cm") : ", no case base";
            array[21] = ", tilt ";
            array[22] = Tilt.ToString("0");
            array[23] = ", measured for scale ";
            array[24] = elapsedTime19.ToString("0.00");
            array[25] = ", material ";
            array[26] = displayText2;

            return Concat(array);
        }
    }

    private void GetComponentState()
    {
        hostObject = CreateGameObject("Training watch");
        SetDontDestroyOnLoad(hostObject);
        isEnabled4      = false;
        isEnabled3      = false;
        elapsedTime20   = -1f;
        targetTransform = GetTransform(CreateGameObject("Watch"));
        SetParent(targetTransform, GetTransform2(hostObject), false);
        Transform field = targetTransform;
        Mesh      val   = CreateMesh();
        SetName(val, "Training watch strap");
        meshFilter       = AddComponent(field, "Strap", AddResult(val), out meshRenderer);
        targetTransform2 = GetTransform3(meshFilter);
        targetTransform3 = GetTransform3(AddComponent(targetTransform, "Case", AddResult(Add("Training watch case", 0.03f, 0.025500001f, 0.013499999f, 0.01f, 0.002f, 8)), out meshRenderer2));
        isEnabled        = false;
        targetTransform4 = GetTransform3(AddComponent(targetTransform3, "Case base", AddResult(Add("Training watch case base", 0.0288f, 0.024300002f, 0.0123f, 1f, 1E-05f, 8)), out meshRenderer5));
        SetActive(GetGameObject(targetTransform4), false);
        float     num                     = 0.0028f;
        float     capturedElapsedTime     = 0.0038f;
        Transform capturedTargetTransform = GetTransform3(AddComponent(targetTransform3, "Crown", AddResult(Add("Training watch crown", num, num, num, capturedElapsedTime, 0.0008f, 6)), out meshRenderer3));
        SetLocalRotation(capturedTargetTransform, Quaternion.FromToRotation(Vector3.up, Vector3.forward));
        SetLocalPosition(capturedTargetTransform, new Vector3(-0.012f, 0.0065f, 0.0249f));
        Transform capturedTargetTransform2 = GetTransform3(AddComponent(targetTransform3, "Button", AddResult(Add("Training watch button", 0.0054f, 0.0017f, 0.0016f, 0.002f, 0.0006f, 4)), out meshRenderer4));
        SetLocalRotation(capturedTargetTransform2, Quaternion.FromToRotation(Vector3.up, Vector3.forward));
        SetLocalPosition(capturedTargetTransform2, new Vector3(0.0077999993f, 0.0065f, 0.025100002f));
        GameObject val2 = CreateGameObject2("Watch screen", new Type[4]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
                GetTypeFromHandle(typeof(CanvasGroup).TypeHandle),
        });

        SetParent(GetTransform2(val2), targetTransform3, false);
        Canvas component = val2.GetComponent<Canvas>();
        SetRenderMode(component, (RenderMode)2);
        SetSortingOrder(component, 30);
        SetDynamicPixelsPerUnit(val2.GetComponent<CanvasScaler>(), 4f);
        canvasGroup    = val2.GetComponent<CanvasGroup>();
        panelTransform = (RectTransform)GetTransform2(val2);
        SetSizeDelta(panelTransform, new Vector2(470f, 570f));
        SetPivot(panelTransform, new Vector2(0.5f,     0.5f));
        SetLocalRotation(panelTransform, Quaternion.LookRotation(Vector3.down, Vector3.left));
        SetLocalPosition(panelTransform, Vector3.up * 0.010199999f);
        SetLocalScale(panelTransform, Vector3.one   * 9.375E-05f);
        for (int i = 0; i < rectTransformArray.Length; i++)
        {
            rectTransformArray[i] = ComputeWristValue2(panelTransform, i switch
                                                                       {
                                                                               1     => "Speed",
                                                                               0     => "Main",
                                                                               var _ => "Today",
                                                                       }, 0f, 0f, 470f, 570f);
        }

        RectTransform capturedPanelTransform = rectTransformArray[0];
        labelText = AddComponent3(capturedPanelTransform, 0f, 30f, 470f, 44f, 32f, (TextAlignmentOptions)514);
        SetCharacterSpacing(labelText, 3f);
        SetColor(labelText, themeColor2);
        labelText2 = AddComponent3(capturedPanelTransform, 10f, 66f, 450f, 214f, 175f, (TextAlignmentOptions)514);
        SetEnableAutoSizing(labelText2, true);
        SetFontSizeMin(labelText2, 100f);
        SetFontSizeMax(labelText2, 175f);
        SetColor(labelText2, themeColor);
        labelText3 = AddComponent3(capturedPanelTransform, 24f, 284f, 422f, 52f, 30f, (TextAlignmentOptions)514);
        SetEnableAutoSizing(labelText3, true);
        SetFontSizeMin(labelText3, 18f);
        SetFontSizeMax(labelText3, 30f);
        panelImage = AddComponent2(capturedPanelTransform, 22f, 350f, 140f, 140f, PracticeUiResources.sprite4);
        labelText4 = AddComponent3(capturedPanelTransform, 22f, 376f, 140f, 62f, 50f, (TextAlignmentOptions)514);
        SetEnableAutoSizing(labelText4, true);
        SetFontSizeMin(labelText4, 28f);
        SetFontSizeMax(labelText4, 50f);
        labelText5 = AddComponent3(capturedPanelTransform, 22f, 436f, 140f, 30f, 22f, (TextAlignmentOptions)514);
        SetCharacterSpacing(labelText5, 2f);
        panelImage2 = AddComponent2(capturedPanelTransform, 176f, 350f, 272f, 140f, PracticeUiResources.sprite);
        SetType(panelImage2, (Image.Type)1);
        SetPixelsPerUnitMultiplier(panelImage2, 0.8f);
        labelText6 = AddComponent3(capturedPanelTransform, 186f, 368f, 252f, 34f, 24f, (TextAlignmentOptions)514);
        SetCharacterSpacing(labelText6, 3f);
        SetEnableAutoSizing(labelText6, true);
        SetFontSizeMin(labelText6, 16f);
        SetFontSizeMax(labelText6, 24f);
        labelText7 = AddComponent3(capturedPanelTransform, 186f, 402f, 252f, 70f, 56f, (TextAlignmentOptions)514);
        SetEnableAutoSizing(labelText7, true);
        SetFontSizeMin(labelText7, 30f);
        SetFontSizeMax(labelText7, 56f);
        TMP_Text field2 = labelText4;
        Color    field3;
        SetColor(labelText7, field3 = themeColor);
        SetColor(field2,     field3);
        SetColor(labelText5, themeColor2);
        Image field4 = panelImage;
        SetColor(panelImage2, field3 = themeColor3);
        SetColor(field4,      field3);
        RectTransform capturedPanelTransform2 = rectTransformArray[1];
        TMP_Text      capturedLabelText       = AddComponent3(capturedPanelTransform2, 0f, 30f, 470f, 44f, 32f, (TextAlignmentOptions)514);
        SetCharacterSpacing(capturedLabelText, 3f);
        SetColor(capturedLabelText, themeColor2);
        SetText(capturedLabelText, "SPEED");
        labelText8 = AddComponent3(capturedPanelTransform2, 10f, 70f, 450f, 180f, 160f, (TextAlignmentOptions)514);
        SetEnableAutoSizing(labelText8, true);
        SetFontSizeMin(labelText8, 90f);
        SetFontSizeMax(labelText8, 160f);
        SetColor(labelText8, themeColor);
        labelText9 = AddComponent3(capturedPanelTransform2, 0f, 246f, 470f, 40f, 30f, (TextAlignmentOptions)514);
        SetCharacterSpacing(labelText9, 3f);
        SetColor(labelText9, themeColor2);
        float num2 = 10.05f;
        for (int j = 0; j < 40; j++)
        {
            imageArray2[j] = AddComponent2(capturedPanelTransform2, 34f + j * num2 + 1f, 457f, num2 - 2f, 3f, null);
        }

        SetColor(AddComponent2(capturedPanelTransform2, 34f, 460f, 402f, 2f, null), themeColor3);
        labelText10 = AddComponent3(capturedPanelTransform2, 0f, 474f, 470f, 40f, 28f, (TextAlignmentOptions)514);
        SetCharacterSpacing(labelText10, 2f);
        SetColor(labelText10, themeColor2);
        RectTransform capturedPanelTransform3 = rectTransformArray[2];
        TMP_Text      capturedLabelText2      = AddComponent3(capturedPanelTransform3, 0f, 30f, 470f, 44f, 32f, (TextAlignmentOptions)514);
        SetCharacterSpacing(capturedLabelText2, 3f);
        SetColor(capturedLabelText2, themeColor2);
        SetText(capturedLabelText2, "TODAY");
        labelText11 = AddComponent3(capturedPanelTransform3, 10f, 70f, 450f, 160f, 130f, (TextAlignmentOptions)514);
        SetEnableAutoSizing(labelText11, true);
        SetFontSizeMin(labelText11, 70f);
        SetFontSizeMax(labelText11, 130f);
        SetColor(labelText11, themeColor);
        TMP_Text capturedLabelText3 = AddComponent3(capturedPanelTransform3, 0f, 228f, 470f, 40f, 28f, (TextAlignmentOptions)514);
        SetCharacterSpacing(capturedLabelText3, 3f);
        SetColor(capturedLabelText3, themeColor2);
        SetText(capturedLabelText3, "TRAINED");
        labelText12 = AddComponent3(capturedPanelTransform3, 20f, 288f, 430f, 44f, 32f, (TextAlignmentOptions)514);
        labelText13 = AddComponent3(capturedPanelTransform3, 20f, 336f, 430f, 44f, 32f, (TextAlignmentOptions)514);
        labelText14 = AddComponent3(capturedPanelTransform3, 20f, 384f, 430f, 44f, 32f, (TextAlignmentOptions)514);
        labelText15 = AddComponent3(capturedPanelTransform3, 20f, 432f, 430f, 44f, 30f, (TextAlignmentOptions)514);
        TMP_Text[] array = new TMP_Text[4] { labelText12, labelText13, labelText14, labelText15, };
        foreach (TMP_Text capturedLabelText4 in array)
        {
            SetEnableAutoSizing(capturedLabelText4, true);
            SetFontSizeMin(capturedLabelText4, 18f);
            SetFontSizeMax(capturedLabelText4, GetFontSize(capturedLabelText4));
            SetColor(capturedLabelText4, themeColor);
        }

        for (int l = 0; l < imageArray.Length; l++)
        {
            imageArray[l] = AddComponent2(panelTransform, 198f + l * 30f, 524f, 14f, 14f, PracticeUiResources.sprite4);
        }

        for (int m = 1; m < rectTransformArray.Length; m++)
        {
            SetActive(GetGameObject(rectTransformArray[m]), false);
        }

        SetActive(hostObject, false);
    }

    public void Touch(Vector3? tip, float now)
    {
        if (!AreEqual(hostObject, null) && GetActiveSelf(hostObject) && !AreEqual(panelTransform, null) && tip.HasValue)
        {
            Vector3 val = GetInverseTransformPoint(panelTransform, tip.Value);
            float   num = val.z * GetLossyScale(panelTransform).x;
            bool    field;
            if ((field = Mathf.Abs(val.x) <= 275f && Mathf.Abs(val.y) <= 325f && num > -0.03f && num < 0.025f) && !isEnabled2 && now - elapsedTime14 > 0.4f)
            {
                elapsedTime14 = now;
                Page          = (Page + 1) % rectTransformArray.Length;
                UpdateWristState();
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Click);
                try
                {
                    if (AreDifferent(GetInstance(), null))
                    {
                        StartVibration(GetInstance(), false, 0.3f, 0.03f);
                    }
                }
                catch (Exception) { }
            }

            isEnabled2 = field;
        }
        else
        {
            isEnabled2 = false;
        }
    }

    public void SetPage(int page)
    {
        Page = Mathf.Clamp(page, 0, rectTransformArray.Length - 1);
        UpdateWristState();
    }

    private void UpdateWristState()
    {
        for (int i = 0; i < rectTransformArray.Length; i++)
        {
            if (AreDifferent(rectTransformArray[i], null) && GetActiveSelf(GetGameObject(rectTransformArray[i])) != (i == Page))
            {
                SetActive(GetGameObject(rectTransformArray[i]), i == Page);
            }
        }
    }

    private void Clamp01State()
    {
        Color field = PracticeTheme.themeColor;
        for (int i = 0; i < imageArray.Length; i++)
        {
            SetColor(imageArray[i], i == Page ? field : new Color(themeColor2.r, themeColor2.g, themeColor2.b, 0.45f));
        }

        if (Stats == null)
        {
            return;
        }

        if (Page == 1)
        {
            string text = SpeedText(Stats.WatchSpeed(0));
            int    num  = GetIndexOf(text, ' ');
            UpdateWristState5(labelText8, num > 0 ? GetSubstring(text, 0, num) : text);
            UpdateWristState5(labelText9, num > 0 ? GetSubstring2(text, num + 1) : "");
            float num2 = 4f;
            for (int j = 0; j < 100; j++)
            {
                num2 = Mathf.Max(num2, Stats.WatchSpeed(j));
            }

            for (int k = 0; k < 40; k++)
            {
                int           i2                     = Mathf.RoundToInt((39 - k) * 99     / 39f);
                float         num3                   = Mathf.Clamp01(Stats.WatchSpeed(i2) / num2);
                RectTransform capturedPanelTransform = GetRectTransform(imageArray2[k]);
                float         num4                   = Mathf.Max(3f, 156f * num3);
                SetSizeDelta(capturedPanelTransform, new Vector2(GetSizeDelta(capturedPanelTransform).x,               num4));
                SetAnchoredPosition(capturedPanelTransform, new Vector2(GetAnchoredPosition(capturedPanelTransform).x, 0f - (460f - num4)));
                Color val = Color.Lerp(field, Color.white, 0.4f * num3);
                SetColor(imageArray2[k], new Color(val.r, val.g, val.b, 0.45f + 0.5f * num3));
            }

            UpdateWristState5(labelText10, BuildWristText2("Top today ", SpeedText(Stats.TodayTop)));
        }
        else if (Page == 2)
        {
            UpdateWristState5(labelText11, Stats.Duration(Stats.TodaySeconds));
            int num5 = Packs                    != null ? Packs.Streak : 0;
            UpdateWristState5(labelText12, num5 > 0 ? BuildWristText3("Streak ", num5.ToString(), num5 == 1 ? " day" : " days") : "No streak yet");
            SetColor(labelText12, num5          > 0 ? Packs.GoldColour : themeColor2);
            int todayBests = Stats.TodayBests;
            UpdateWristState5(labelText13, todayBests == 0 ? "No bests yet today" : BuildWristText2(todayBests.ToString(), todayBests == 1 ? " best today" : " bests today"));
            SetColor(labelText13, todayBests          > 0 ? PracticeTheme.themeColor3 : themeColor2);
            int      num6   = Packs                   != null ? Packs.TodayMedal : -1;
            TMP_Text field2 = labelText14;
            string   capturedDisplayText;
            if (num6 >= 1 && num6 <= 3)
            {
                capturedDisplayText = BuildWristText2("Daily: ", Packs.MedalName(num6));
            }
            else
            {
                capturedDisplayText = num6 == 0 ? "Daily: no medal yet" : "Daily: not played";
            }

            UpdateWristState5(field2, capturedDisplayText);
            SetColor(labelText14, num6 < 1 || num6 > 3 ? themeColor2 : Packs.MedalColour(num6));
            UpdateWristState5(labelText15, BuildWristText2("Top ", SpeedText(Stats.TodayTop)));
            SetColor(labelText15, themeColor2);
        }
    }

    public void Show(Transform handTransform, Transform head, float scale, string what, string howFast, string clockText, string message, Color messageColor)
    {
        if (AreEqual(hostObject, null))
        {
            GetComponentState();
        }

        if (AreEqual(head, null) || !CheckWristState(handTransform, scale))
        {
            Hide();

            return;
        }

        if (!GetActiveSelf(hostObject))
        {
            SetActive(hostObject, true);
        }

        Clamp01State2();
        Vector3 val  = GetUp(GetTransform2(hostObject));
        Vector3 val2 = GetPosition(head) - GetPosition(panelTransform);
        float   num  = Vector3.Dot(val, val2.normalized);
        elapsedTime21 = Mathf.Lerp(elapsedTime21, num > 0.3f ? 1f : 0.6f, 1f - Mathf.Exp(-10f * GetDeltaTime()));
        SetAlpha(canvasGroup, elapsedTime21);
        DateTime now = DateTime.Now;
        UpdateWristState5(labelText,  now.ToString("ddd d MMM", GetInvariantCulture()));
        UpdateWristState5(labelText2, now.ToString(displayText, GetInvariantCulture()));
        UpdateWristState5(labelText3, message);
        bool flag = Mathf.Abs(messageColor.r - Trainer.TextLo.r) < 0.02f && Mathf.Abs(messageColor.g - Trainer.TextLo.g) < 0.02f && Mathf.Abs(messageColor.b - Trainer.TextLo.b) < 0.02f;
        SetColor(labelText3, flag ? themeColor2 : themeColor);
        string text = howFast ?? "";
        int    num2 = GetIndexOf(text, ' ');
        UpdateWristState5(labelText4, num2 > 0 ? GetSubstring(text, 0, num2) : text);
        UpdateWristState5(labelText5, num2 > 0 ? GetSubstring2(text, num2 + 1) : "");
        UpdateWristState5(labelText6, what);
        UpdateWristState5(labelText7, clockText);
        SetColor(labelText6, PracticeTheme.themeColor);
        Clamp01State();
    }

    private bool CheckWristState(Transform inputTransform, float inputValue)
    {
        UpdateWristState2();
        UpdateWristState3();
        Transform capturedTargetTransform = GetTransform2(hostObject);
        if (AreDifferent(targetTransform5, null) && AreDifferent(targetTransform6, null) && (isEnabled4 || CheckWristState2(inputValue)))
        {
            Transform val = AtRest ? targetTransform5 : targetTransform6;
            if (AreDifferent(GetParent(capturedTargetTransform), val))
            {
                SetParent(capturedTargetTransform, val, false);
            }

            SetLocalPosition(capturedTargetTransform, AtRest ? worldPosition : worldPosition6);
            Vector3 val2 = GetLossyScale(val);
            SetLocalScale(capturedTargetTransform, new Vector3(1f / Mathf.Max(0.0001f, Mathf.Abs(val2.x)), 1f / Mathf.Max(0.0001f, Mathf.Abs(val2.y)), 1f / Mathf.Max(0.0001f, Mathf.Abs(val2.z))));
            elapsedTime17 = elapsedTime18 * Mathf.Abs(GetLossyScale(targetTransform5).x);
        }
        else
        {
            if (!AreDifferent(inputTransform, null))
            {
                return false;
            }

            if (AreDifferent(GetParent(capturedTargetTransform), null))
            {
                SetParent(capturedTargetTransform, null, false);
            }

            elapsedTime17 = 0.05f * inputValue;
            SetPositionAndRotation(capturedTargetTransform, GetPosition(inputTransform) - GetForward(inputTransform) * 0.08f * inputValue, GetRotation(inputTransform));
            SetLocalScale(capturedTargetTransform, Vector3.one);
        }

        RunEncoder(inputValue);

        return true;
    }

    private void RunEncoder(float inputValue)
    {
        SetLocalScale(targetTransform, Vector3.one * inputValue);
        if (isEnabled4 && items.Count >= 8 && AreDifferent(GetParent(GetTransform2(hostObject)), null))
        {
            if (isEnabled && !(Mathf.Abs(elapsedTime13 - Tilt) >= 0.01f))
            {
                return;
            }

            isEnabled     = true;
            elapsedTime13 = Tilt;
            elapsedTime20 = -1f;
            float         num  = Tilt * (MathF.PI / 180f);
            float         num2 = Mathf.Cos(num);
            float         num3 = Mathf.Sin(num);
            List<Vector2> list = new(items.Count);
            foreach (Vector2 item in items)
            {
                list.Add(new Vector2(item.x * num2 - item.y * num3, item.x * num3 + item.y * num2));
            }

            SetValue5f2(GetSharedMesh(meshFilter), list, 0.0025f, 0.03f);
            float num4 = Lerp2(list, 0f) + 0.0025f;
            float num5 = Mathf.Min(Lerp2(list, -0.024f), Lerp2(list, 0.024f));
            float num6 = num4 - 0.003f;
            SetLocalPosition(targetTransform3, Vector3.up * num6);
            float num7 = Mathf.Min(num6 - (num5 - 0.002f), 0.008f);
            bool  flag = num7 > 0.0005f;
            SetActive(GetGameObject(targetTransform4), flag);
            if (flag)
            {
                SetLocalPosition(targetTransform4, Vector3.down * num7);
                SetLocalScale(targetTransform4, new Vector3(1f, num7, 1f));
            }
        }
        else
        {
            isEnabled = false;
            SetActive(GetGameObject(targetTransform4), false);
            float num8 = elapsedTime17 / Mathf.Max(0.01f, inputValue);
            if (Mathf.Abs(num8 - elapsedTime20) > 0.0001f)
            {
                elapsedTime20 = num8;
                SetValue5f(GetSharedMesh(meshFilter), num8, 0.0025f, 0.03f, 64);
            }

            SetLocalPosition(targetTransform3, Vector3.up * (num8 + 0.0025f - 0.003f));
        }
    }

    private void Clamp01State2()
    {
        if (AreEqual(hostObject, null) || !GetActiveSelf(hostObject) || !isEnabled4 || AreEqual(targetTransform5, null) || AreEqual(targetTransform6, null))
        {
            return;
        }

        Transform capturedTargetTransform = AtRest ? targetTransform5 : targetTransform6;
        if (!AreDifferent(GetParent(GetTransform2(hostObject)), capturedTargetTransform))
        {
            Quaternion val = Quaternion.LookRotation(GetTransformDirection(targetTransform5, worldPosition2), GetTransformDirection(targetTransform5, worldPosition3));
            if (!AtRest)
            {
                float      num  = Mathf.Clamp01(elapsedTime16);
                Quaternion val2 = Quaternion.LookRotation(GetTransformDirection(targetTransform6, worldPosition7), GetTransformDirection(targetTransform6, worldPosition4));
                val = Quaternion.Slerp(val, val2, num);
                SetPosition(GetTransform2(hostObject), Vector3.Lerp(GetTransformPoint(targetTransform5, worldPosition), GetTransformPoint(targetTransform6, worldPosition6), num));
            }

            SetRotation(GetTransform2(hostObject), val * Quaternion.AngleAxis(0f - Tilt, Vector3.forward));
        }
    }

    private bool CheckWristState2(float inputValue)
    {
        isEnabled4 = false;
        Mesh val = AreDifferent(skinnedMeshRenderer, null) ? GetSharedMesh2(skinnedMeshRenderer) : null;
        if (!AreEqual(val, null) && GetIsReadable(val))
        {
            Matrix4x4[] array = GetBindposes(val);
            if (selectedIndex3 >= 0 && selectedIndex4 >= 0 && selectedIndex3 < array.Length && selectedIndex4 < array.Length)
            {
                Matrix4x4 capturedMatrix4x4 = array[selectedIndex3];
                Matrix4x4 inverse           = array[selectedIndex4].inverse;
                Vector3   val2              = capturedMatrix4x4.MultiplyPoint3x4(inverse.MultiplyPoint3x4(Vector3.zero));
                if (val2.sqrMagnitude < 1E-08f)
                {
                    return false;
                }

                Vector3 normalized = val2.normalized;
                float   num        = Mathf.Max(1E-06f, Mathf.Abs(GetLossyScale(targetTransform5).x)) / Mathf.Max(0.01f, inputValue);
                Vector3 val3;
                if (selectedIndex6 >= 0 && selectedIndex6 < array.Length)
                {
                    inverse = array[selectedIndex6].inverse;
                    val3    = capturedMatrix4x4.MultiplyPoint3x4(inverse.MultiplyPoint3x4(Vector3.zero)) - val2;
                }
                else
                {
                    val3 = Vector3.right;
                }

                Vector3 val4 = val3;
                val4 = Vector3.ProjectOnPlane(val4, normalized);
                if (val4.sqrMagnitude < 1E-08f)
                {
                    val4 = Vector3.ProjectOnPlane(Vector3.right, normalized);
                }

                Vector3 val5        = Vector3.Cross(normalized, val4.normalized);
                Vector3 normalized2 = val5.normalized;
                Vector3 val6        = Vector3.Cross(normalized2, normalized);
                elapsedTime15 = ClearResult(val, capturedMatrix4x4, val2, normalized, normalized2, val6, num, out Vector2 capturedVector2, out elapsedTime16, items);
                Vector3 val7 = val2 + normalized * (elapsedTime15 / num);
                worldPosition5 = val6 * capturedVector2.x + normalized2 * capturedVector2.y;
                worldPosition  = val7                     + worldPosition5;
                float num2 = 0f;
                foreach (Vector2 item in items)
                {
                    Vector2 current = item;
                    num2 = Mathf.Max(num2, current.magnitude);
                }

                elapsedTime18  = (num2 > 0f ? num2 : 0.07f) / num;
                isEnabled      = false;
                worldPosition2 = normalized;
                worldPosition3 = normalized2;
                Matrix4x4 val8 = array[selectedIndex4] * array[selectedIndex3].inverse;
                worldPosition6 = val8.MultiplyPoint3x4(worldPosition);
                val5           = val8.MultiplyVector(normalized);
                worldPosition7 = val5.normalized;
                val5           = val8.MultiplyVector(normalized2);
                worldPosition4 = val5.normalized;
                elapsedTime19  = inputValue;
                isEnabled4     = true;

                return true;
            }

            return false;
        }

        return false;
    }

    private void UpdateWristState2()
    {
        if (AreDifferent(targetTransform6, null) && AreDifferent(targetTransform5, null))
        {
            return;
        }

        VRRig val = AreDifferent(GetInstance(), null) ? GetInstance().offlineVRRig : null;
        skinnedMeshRenderer = AreDifferent(val, null) ? val.mainSkin : null;
        if (AreEqual(skinnedMeshRenderer, null) || GetBones(skinnedMeshRenderer) == null)
        {
            return;
        }

        Transform[] array = GetBones(skinnedMeshRenderer);
        for (int i = 0; i < array.Length; i++)
        {
            Transform val2 = array[i];
            if (!AreEqual(val2, null))
            {
                string capturedDisplayText = GetName(val2);
                if (StartsWith(capturedDisplayText, "forearm.L"))
                {
                    targetTransform5 = val2;
                    selectedIndex3   = i;
                }
                else if (StartsWith(capturedDisplayText, "hand.L"))
                {
                    targetTransform6 = val2;
                    selectedIndex4   = i;
                }
                else if (StartsWith(capturedDisplayText, "upper_arm.L"))
                {
                    selectedIndex5 = i;
                }
                else if (StartsWith(capturedDisplayText, "thumb.01.L"))
                {
                    targetTransform7 = val2;
                    selectedIndex6   = i;
                }
            }
        }

        isEnabled4 = false;
    }

    private float ClearResult(Mesh inputMesh, Matrix4x4 inputMatrix4x4, Vector3 inputPosition, Vector3 inputPosition2, Vector3 inputPosition3, Vector3 inputPosition4, float inputValue, out Vector2 inputPosition5, out float inputValue2, List<Vector2> inputListVector2)
    {
        WristData capturedWristData = default;
        capturedWristData.items       = inputListVector2;
        capturedWristData.elapsedTime = inputValue;
        capturedWristData.wrist       = this;
        inputPosition5                = Vector2.zero;
        inputValue2                   = 0f;
        capturedWristData.items.Clear();
        selectedIndex7 = 0;
        Vector3[]    array  = GetVertices(inputMesh);
        BoneWeight[] array2 = GetBoneWeights(inputMesh);
        bool         flag   = array2 != null && array2.Length == array.Length;
        capturedWristData.vector3Array = new Vector3[array.Length];
        capturedWristData.floatArray   = new float[array.Length];
        capturedWristData.floatArray2  = new float[array.Length];
        for (int i = 0; i < array.Length; i++)
        {
            Vector3 val = inputMatrix4x4.MultiplyPoint3x4(array[i]) - inputPosition;
            capturedWristData.vector3Array[i] = new Vector3(Vector3.Dot(val, inputPosition4), Vector3.Dot(val, inputPosition3), Vector3.Dot(val, inputPosition2));
            if (flag)
            {
                BoneWeight val2 = array2[i];
                capturedWristData.floatArray[i] = (val2.boneIndex0 == selectedIndex4 ? val2.weight0 : 0f) + (val2.boneIndex1 == selectedIndex4 ? val2.weight1 : 0f) + (val2.boneIndex2 == selectedIndex4 ? val2.weight2 : 0f) + (val2.boneIndex3 == selectedIndex4 ? val2.weight3 : 0f);
                float num = (val2.boneIndex0 == selectedIndex3 ? val2.weight0 : 0f) + (val2.boneIndex1 == selectedIndex3 ? val2.weight1 : 0f) + (val2.boneIndex2 == selectedIndex3 ? val2.weight2 : 0f) + (val2.boneIndex3 == selectedIndex3 ? val2.weight3 : 0f);
                capturedWristData.floatArray2[i] = Mathf.Clamp01(1f - capturedWristData.floatArray[i] - num);
            }
        }

        int[] array3 = GetTriangles(inputMesh);
        capturedWristData.items2 = new List<int>();
        for (int j = 0; j + 2 < array3.Length; j += 3)
        {
            if (!flag || CheckWristState3(array2[array3[j]].boneIndex0) && CheckWristState3(array2[array3[j + 1]].boneIndex0) && CheckWristState3(array2[array3[j + 2]].boneIndex0))
            {
                capturedWristData.items2.Add(array3[j]);
                capturedWristData.items2.Add(array3[j + 1]);
                capturedWristData.items2.Add(array3[j + 2]);
            }
        }

        capturedWristData.elapsedTime2 = 0.15f / capturedWristData.elapsedTime;
        capturedWristData.items3       = new List<Vector2>();
        List<float> list  = new();
        List<float> list2 = new();
        List<float> list3 = new();
        for (float num2 = 0.05f; num2 >= -0.0901f; num2 -= 0.005f)
        {
            float num3 = Clear(capturedWristData.vector3Array, capturedWristData.floatArray, capturedWristData.floatArray2, capturedWristData.items2, num2 / capturedWristData.elapsedTime, capturedWristData.elapsedTime2, capturedWristData.items3);
            if (capturedWristData.items3.Count >= 6)
            {
                Vector2 val3 = capturedWristData.items3[0];
                Vector2 val4 = capturedWristData.items3[0];
                foreach (Vector2 item in capturedWristData.items3)
                {
                    val3 = Vector2.Min(val3, item);
                    val4 = Vector2.Max(val4, item);
                }

                list.Add(num2);
                list2.Add(Mathf.Max(val4.x - val3.x, val4.y - val3.y));
                list3.Add(flag ? num3 : 1f);
            }
        }

        if (list.Count == 0)
        {
            return -0.08f;
        }

        int num4 = 0;
        for (int k = 1; k < list.Count; k++)
        {
            if (list2[k] < list2[num4] - 0.002f / capturedWristData.elapsedTime)
            {
                num4 = k;
            }
        }

        int index = num4;
        if (list3[num4] < 0.75f)
        {
            int num5 = num4 - 1;
            while (num5 >= 0 && !(list[num5] > list[num4] + 0.0201f))
            {
                if (list3[num5] > list3[index])
                {
                    index = num5;
                }

                if (list3[num5] >= 0.75f)
                {
                    break;
                }

                num5--;
            }
        }

        float   num6            = list[index];
        float   num7            = num6;
        Vector2 capturedVector2 = Vector2.zero;
        float   num8            = 0f;
        int     num9            = 0;
        while (ClearResult2(num6, out capturedVector2, ref capturedWristData))
        {
            float num10 = Lerp2(capturedWristData.items, 0f) + 0.0025f - 0.003f + 0.01f;
            float num11 = float.NegativeInfinity;
            for (float num12 = num6 - 0.025500001f; num12 <= num6 + 0.025500001f + 0.0001f; num12 += 0.004f)
            {
                Clear(capturedWristData.vector3Array, capturedWristData.floatArray, capturedWristData.floatArray2, capturedWristData.items2, num12 / capturedWristData.elapsedTime, capturedWristData.elapsedTime2, capturedWristData.items3);
                foreach (Vector2 item2 in capturedWristData.items3)
                {
                    if (Mathf.Abs(item2.x - capturedVector2.x) * capturedWristData.elapsedTime < 0.03f)
                    {
                        num11 = Mathf.Max(num11, (item2.y - capturedVector2.y) * capturedWristData.elapsedTime);
                    }
                }
            }

            num8 = num11 - (num10 - 0.001f);
            if (num8 <= 0f || num6 >= num7 + 0.0299f)
            {
                break;
            }

            num6 += 0.005f;
            num9++;
        }

        inputPosition5 = capturedVector2;
        inputValue2    = flag ? Clear(capturedWristData.vector3Array, capturedWristData.floatArray, capturedWristData.floatArray2, capturedWristData.items2, num6 / capturedWristData.elapsedTime, capturedWristData.elapsedTime2, capturedWristData.items3) : 1f;
        displayText3 = Concat(new string[12]
        {
                "narrowest ",
                (list[num4] * 100f).ToString("0.0"),
                " cm (",
                (list2[num4] * capturedWristData.elapsedTime * 100f).ToString("0.0"),
                " cm, hand ",
                (list3[num4] * 100f).ToString("0"),
                "%), strap first at ",
                (num7 * 100f).ToString("0.0"),
                " cm, then at ",
                (num6 * 100f).ToString("0.0"),
                " cm, ",
                num8 <= 0f ? "screen clear of the arm" : BuildWristText3("arm still ", (num8 * 100f).ToString("0.0"), " cm above the screen"),
        });

        return num6;
    }

    private static float Clear(Vector3[] inputVector3Array, float[] inputFloatArray, float[] inputFloatArray2, List<int> inputListInt, float inputValue, float inputValue2, List<Vector2> inputListVector2)
    {
        inputListVector2.Clear();
        float capturedElapsedTime   = 0f;
        int   capturedSelectedIndex = 0;
        for (int i = 0; i + 2 < inputListInt.Count; i += 3)
        {
            Lerp(inputVector3Array, inputFloatArray, inputFloatArray2, inputListInt[i], inputListInt[i + 1], inputValue,          inputValue2, inputListVector2, ref capturedElapsedTime, ref capturedSelectedIndex);
            Lerp(inputVector3Array, inputFloatArray, inputFloatArray2, inputListInt[i                  + 1], inputListInt[i + 2], inputValue,  inputValue2,      inputListVector2,        ref capturedElapsedTime, ref capturedSelectedIndex);
            Lerp(inputVector3Array, inputFloatArray, inputFloatArray2, inputListInt[i                  + 2], inputListInt[i],     inputValue,  inputValue2,      inputListVector2,        ref capturedElapsedTime, ref capturedSelectedIndex);
        }

        if (capturedSelectedIndex <= 0)
        {
            return 0f;
        }

        return capturedElapsedTime / capturedSelectedIndex;
    }

    private static void Lerp(Vector3[] inputVector3Array, float[] inputFloatArray, float[] inputFloatArray2, int inputIndex, int inputIndex2, float inputValue, float inputValue2, List<Vector2> inputListVector2, ref float inputValue3, ref int inputIndex3)
    {
        Vector3 val  = inputVector3Array[inputIndex];
        Vector3 val2 = inputVector3Array[inputIndex2];
        float   num  = val.z  - inputValue;
        float   num2 = val2.z - inputValue;
        if (num > 0f != num2 > 0f)
        {
            float   num3 = num / (num - num2);
            Vector3 val3 = val + (val2 - val) * num3;
            if (!(val3.x * val3.x + val3.y * val3.y > inputValue2 * inputValue2) && !(Mathf.Lerp(inputFloatArray2[inputIndex], inputFloatArray2[inputIndex2], num3) > 0.25f))
            {
                inputListVector2.Add(new Vector2(val3.x, val3.y));
                inputValue3 += Mathf.Lerp(inputFloatArray[inputIndex], inputFloatArray[inputIndex2], num3);
                inputIndex3++;
            }
        }
    }

    private static List<Vector2> RemoveAt(List<Vector2> inputListVector2)
    {
        List<Vector2> list = new(inputListVector2);
        list.Sort((val, val2) =>
                  {
                      return val.x == val2.x ? val.y.CompareTo(val2.y) : val.x.CompareTo(val2.x);
                  });

        List<Vector2> list2 = new();
        foreach (Vector2 item in list)
        {
            while (list2.Count >= 2 && !(GetX(list2[list2.Count - 2], list2[list2.Count - 1], item) > 0f))
            {
                list2.RemoveAt(list2.Count - 1);
            }

            list2.Add(item);
        }

        int num = list2.Count + 1;
        for (int num2 = list.Count - 2; num2 >= 0; num2--)
        {
            while (list2.Count >= num && !(GetX(list2[list2.Count - 2], list2[list2.Count - 1], list[num2]) > 0f))
            {
                list2.RemoveAt(list2.Count - 1);
            }

            list2.Add(list[num2]);
        }

        if (list2.Count > 1)
        {
            list2.RemoveAt(list2.Count - 1);
        }

        return list2;
    }

    private static float GetCount(List<Vector2> inputListVector2, Vector2 inputPosition)
    {
        float num   = 0f;
        int   count = inputListVector2.Count;
        for (int i = 0; i < count; i++)
        {
            Vector2 val  = inputListVector2[i];
            Vector2 val2 = inputListVector2[(i + 1) % count] - val;
            float   num2 = inputPosition.x * val2.y          - inputPosition.y * val2.x;
            if (!(Mathf.Abs(num2) < 1E-09f))
            {
                float num3 = (val.x * val2.y          - val.y * val2.x)          / num2;
                float num4 = (val.x * inputPosition.y - val.y * inputPosition.x) / num2;
                if (num3 > 0f && num4 >= -0.0001f && num4 <= 1.0001f)
                {
                    num = Mathf.Max(num, num3);
                }
            }
        }

        return num;
    }

    private static float Lerp2(List<Vector2> inputListVector2, float inputValue)
    {
        float num   = float.NegativeInfinity;
        int   count = inputListVector2.Count;
        for (int i = 0; i < count; i++)
        {
            Vector2 val  = inputListVector2[i];
            Vector2 val2 = inputListVector2[(i + 1) % count];
            if (!((val.x - inputValue) * (val2.x - inputValue) > 0f) && !(Mathf.Abs(val2.x - val.x) < 1E-07f))
            {
                num = Mathf.Max(num, Mathf.Lerp(val.y, val2.y, (inputValue - val.x) / (val2.x - val.x)));
            }
        }

        if (!float.IsNegativeInfinity(num))
        {
            return num;
        }

        return 0f;
    }

    private bool CheckWristState3(int inputIndex)
    {
        if (inputIndex != selectedIndex3 && inputIndex != selectedIndex4)
        {
            return inputIndex == selectedIndex5;
        }

        return true;
    }

    private void UpdateWristState3()
    {
        if (isEnabled3)
        {
            return;
        }

        Material val = AreDifferent(skinnedMeshRenderer, null) ? GetSharedMaterial(skinnedMeshRenderer) : null;
        if (AreEqual(val, null) && AreEqual(GetInstance(), null))
        {
            return;
        }

        isEnabled3 = true;
        Material val2             = ComputeWristValue(val, themeColor4);
        Material val3             = ComputeWristValue(val, themeColor5);
        Material val4             = ComputeWristValue(val, themeColor6);
        Material capturedMaterial = ComputeWristValue(val, themeColor7);
        Material val5             = ComputeWristValue(val, themeColor8);
        SetSharedMaterial(meshRenderer, capturedMaterial);
        SetSharedMaterials(meshRenderer2, new Material[3] { val2, val3, val4, });
        SetSharedMaterials(meshRenderer3, new Material[3] { val5, val3, val5, });
        SetSharedMaterials(meshRenderer4, new Material[3] { val2, val3, val2, });
        SetSharedMaterials(meshRenderer5, new Material[3] { val2, val2, val2, });
        if (AreDifferent(val, null))
        {
            displayText2 = AreDifferent(GetShader(val), null) ? GetName(GetShader(val)) : "no shader";
            try
            {
                displayText2 = BuildWristText4(displayText2, " [", GetJoin(", ", GetTexturePropertyNames(val)), "]");

                return;
            }
            catch (Exception)
            {
                return;
            }
        }

        displayText2 = "flat colours";
    }

    private Material ComputeWristValue(Material inputMaterial, Color inputColor)
    {
        if (AreEqual(inputMaterial, null))
        {
            return PracticeUiResources.Add2(inputColor, 2000);
        }

        Material val = CreateMaterial(inputMaterial);
        SetName(val, "Training watch");
        Material val2 = AddResult(val);
        if (GetHasProperty(val2, "_BaseColor"))
        {
            SetColor2(val2, "_BaseColor", inputColor);
        }

        if (GetHasProperty(val2, "_Color"))
        {
            SetColor2(val2, "_Color", inputColor);
        }

        if (GetHasProperty(val2, "_BaseMap"))
        {
            SetTexture(val2, "_BaseMap", GetWhiteTexture());
        }

        if (GetHasProperty(val2, "_MainTex"))
        {
            SetTexture(val2, "_MainTex", GetWhiteTexture());
        }

        return val2;
    }

    public void Hide()
    {
        if (AreDifferent(hostObject, null) && GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    private string BuildWristText()
    {
        if (items.Count == 0)
        {
            return "none (round strap)";
        }

        Vector2 val  = items[0];
        Vector2 val2 = items[0];
        foreach (Vector2 item in items)
        {
            val  = Vector2.Min(val, item);
            val2 = Vector2.Max(val2, item);
        }

        return BuildWristText4(((val2.x - val.x) * 100f).ToString("0.0"), " x ", ((val2.y - val.y) * 100f).ToString("0.0"), " cm");
    }

    private static Mesh Add(string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, int inputIndex)
    {
        List<Vector2> list   = Add2(inputValue,               inputValue2,               inputValue3,                                   inputIndex);
        List<Vector2> list2  = Add2(inputValue - inputValue5, inputValue2 - inputValue5, Mathf.Max(0.0003f, inputValue3 - inputValue5), inputIndex);
        int           count  = list.Count;
        List<Vector3> list3  = new();
        List<Vector3> list4  = new();
        List<int>     list5  = new();
        List<int>     list6  = new();
        List<int>     list7  = new();
        float         num    = inputValue4 - inputValue5;
        int           count2 = list3.Count;
        for (int i = 0; i < count; i++)
        {
            Vector2 val  = list[i];
            Vector2 val2 = GetCount2(list, i);
            Vector3 item = new(val2.x, 0f, val2.y);
            list3.Add(new Vector3(val.x, 0f, val.y));
            list4.Add(item);
            list3.Add(new Vector3(val.x, num, val.y));
            list4.Add(item);
        }

        for (int j = 0; j < count; j++)
        {
            int num2 = count2                   + j               * 2;
            int num3 = count2                   + (j + 1) % count * 2;
            UpdateWristState4(list5, num2, num2 + 1, num3 + 1, num3);
        }

        count2 = list3.Count;
        for (int k = 0; k < count; k++)
        {
            Vector2 val3       = list[k];
            Vector2 val4       = list2[k];
            Vector2 val5       = GetCount2(list, k);
            Vector3 val6       = new(val5.x * 0.6f, 0.8f, val5.y * 0.6f);
            Vector3 normalized = val6.normalized;
            list3.Add(new Vector3(val3.x, num, val3.y));
            list4.Add(normalized);
            list3.Add(new Vector3(val4.x, inputValue4, val4.y));
            list4.Add(normalized);
        }

        for (int l = 0; l < count; l++)
        {
            int num4 = count2                   + l               * 2;
            int num5 = count2                   + (l + 1) % count * 2;
            UpdateWristState4(list6, num4, num4 + 1, num5 + 1, num5);
        }

        int count3 = list3.Count;
        list3.Add(new Vector3(0f, inputValue4, 0f));
        list4.Add(Vector3.up);
        count2 = list3.Count;
        for (int m = 0; m < count; m++)
        {
            list3.Add(new Vector3(list2[m].x, inputValue4, list2[m].y));
            list4.Add(Vector3.up);
        }

        for (int n = 0; n < count; n++)
        {
            Add3(list7, count3, count2 + n, count2 + (n + 1) % count);
        }

        int count4 = list3.Count;
        list3.Add(Vector3.zero);
        list4.Add(Vector3.down);
        count2 = list3.Count;
        for (int num6 = 0; num6 < count; num6++)
        {
            list3.Add(new Vector3(list[num6].x, 0f, list[num6].y));
            list4.Add(Vector3.down);
        }

        for (int num7 = 0; num7 < count; num7++)
        {
            Add3(list5, count4, count2 + num7, count2 + (num7 + 1) % count);
        }

        Mesh val7 = CreateMesh();
        SetName(val7, inputText);
        SetVertices(val7, list3);
        SetNormals(val7, list4);
        SetColors32(val7, GetMaxValue(list3.Count));
        SetSubMeshCount(val7, 3);
        SetTriangles(val7, list5, 0);
        SetTriangles(val7, list6, 1);
        SetTriangles(val7, list7, 2);
        SetRecalculateBounds(val7);

        return val7;
    }

    private static void SetValue5f(Mesh inputMesh, float inputValue, float inputValue2, float inputValue3, int inputIndex)
    {
        List<Vector2> list   = Add2(inputValue2 * 0.5f, inputValue3 * 0.5f, inputValue2 * 0.45f, 3);
        int           count  = list.Count;
        Vector3[]     array  = new Vector3[(inputIndex + 1) * count];
        Vector3[]     array2 = new Vector3[array.Length];
        float         num    = inputValue + inputValue2 * 0.5f;
        for (int i = 0; i <= inputIndex; i++)
        {
            float num2 = i * MathF.PI * 2f / inputIndex;
            float num3 = Mathf.Cos(num2);
            float num4 = Mathf.Sin(num2);
            for (int j = 0; j < count; j++)
            {
                Vector2 val  = list[j];
                Vector2 val2 = GetCount2(list, j);
                array[i  * count + j] = new Vector3((num + val.x) * num3, (num + val.x) * num4, val.y);
                array2[i * count + j] = new Vector3(val2.x        * num3, val2.x        * num4, val2.y);
            }
        }

        List<int> list2 = new();
        for (int k = 0; k < inputIndex; k++)
        {
            for (int l = 0; l < count; l++)
            {
                UpdateWristState4(list2, k * count + l, k * count + (l + 1) % count, (k + 1) * count + (l + 1) % count, (k + 1) * count + l);
            }
        }

        Clear2(inputMesh);
        SetVertices2(inputMesh, array);
        SetNormals2(inputMesh, array2);
        SetColors32(inputMesh, GetMaxValue(array.Length));
        SetTriangles(inputMesh, list2, 0);
        SetRecalculateBounds(inputMesh);
    }

    private static void SetValue5f2(Mesh inputMesh, List<Vector2> inputListVector2, float inputValue, float inputValue2)
    {
        List<Vector2> list   = Add2(inputValue * 0.5f, inputValue2 * 0.5f, inputValue * 0.45f, 3);
        int           count  = list.Count;
        int           count2 = inputListVector2.Count;
        Vector3[]     array  = new Vector3[(count2 + 1) * count];
        Vector3[]     array2 = new Vector3[array.Length];
        for (int i = 0; i <= count2; i++)
        {
            int     num  = i % count2;
            Vector2 val  = inputListVector2[num];
            Vector2 val2 = inputListVector2[(num + 1) % count2] - inputListVector2[(num + count2 - 1) % count2];
            Vector2 val3 = new(val2.y, 0f - val2.x);
            val3 = val3.sqrMagnitude > 0f ? val3.normalized : val.normalized;
            if (Vector2.Dot(val3, val) < 0f)
            {
                val3 = -val3;
            }

            Vector2 val4 = val + val3 * (inputValue * 0.5f);
            for (int j = 0; j < count; j++)
            {
                Vector2 val5 = list[j];
                Vector2 val6 = GetCount2(list, j);
                array[i  * count + j] = new Vector3(val4.x + val3.x * val5.x, val4.y + val3.y * val5.x, val5.y);
                array2[i * count + j] = new Vector3(val3.x * val6.x,          val3.y * val6.x,          val6.y);
            }
        }

        List<int> list2 = new();
        for (int k = 0; k < count2; k++)
        {
            for (int l = 0; l < count; l++)
            {
                UpdateWristState4(list2, k * count + l, k * count + (l + 1) % count, (k + 1) * count + (l + 1) % count, (k + 1) * count + l);
            }
        }

        Clear2(inputMesh);
        SetVertices2(inputMesh, array);
        SetNormals2(inputMesh, array2);
        SetColors32(inputMesh, GetMaxValue(array.Length));
        SetTriangles(inputMesh, list2, 0);
        SetRecalculateBounds(inputMesh);
    }

    private static List<Vector2> Add2(float inputValue, float inputValue2, float inputValue3, int inputIndex)
    {
        inputValue3 = Mathf.Min(inputValue3, Mathf.Min(inputValue, inputValue2));
        Vector2[] array = new Vector2[4]
        {
                new(inputValue      - inputValue3, inputValue2      - inputValue3),
                new(0f - inputValue + inputValue3, inputValue2      - inputValue3),
                new(0f - inputValue + inputValue3, 0f - inputValue2 + inputValue3),
                new(inputValue      - inputValue3, 0f - inputValue2 + inputValue3),
        };

        List<Vector2> list = new();
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j <= inputIndex; j++)
            {
                float num = (i * 90f + j * 90f / inputIndex) * (MathF.PI / 180f);
                list.Add(array[i] + new Vector2(Mathf.Cos(num), Mathf.Sin(num)) * inputValue3);
            }
        }

        return list;
    }

    private static Vector2 GetCount2(List<Vector2> inputListVector2, int inputIndex)
    {
        int     count = inputListVector2.Count;
        Vector2 val   = inputListVector2[(inputIndex + 1) % count] - inputListVector2[(inputIndex + count - 1) % count];
        Vector2 val2  = new(val.y, 0f - val.x);
        if (!(val2.sqrMagnitude > 0f))
        {
            return Vector2.right;
        }

        return val2.normalized;
    }

    private static void UpdateWristState4(List<int> inputListInt, int inputIndex, int inputIndex2, int inputIndex3, int inputIndex4)
    {
        Add3(inputListInt, inputIndex, inputIndex2, inputIndex3);
        Add3(inputListInt, inputIndex, inputIndex3, inputIndex4);
    }

    private static void Add3(List<int> inputListInt, int inputIndex, int inputIndex2, int inputIndex3)
    {
        inputListInt.Add(inputIndex);
        inputListInt.Add(inputIndex2);
        inputListInt.Add(inputIndex3);
        inputListInt.Add(inputIndex);
        inputListInt.Add(inputIndex3);
        inputListInt.Add(inputIndex2);
    }

    private static Color32[] GetMaxValue(int inputIndex)
    {
        Color32[] array = new Color32[inputIndex];
        for (int i = 0; i < inputIndex; i++)
        {
            array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
        }

        return array;
    }

    private T AddResult<T>(T inputT) where T : Object
    {
        items2.Add(inputT);

        return inputT;
    }

    private static MeshFilter AddComponent(Transform inputTransform, string inputText, Mesh inputMesh, out MeshRenderer inputMeshRenderer)
    {
        GameObject val = CreateGameObject(inputText);
        SetParent(GetTransform2(val), inputTransform, false);
        MeshFilter val2 = val.AddComponent<MeshFilter>();
        SetSharedMesh(val2, inputMesh);
        inputMeshRenderer = val.AddComponent<MeshRenderer>();
        SetShadowCastingMode(inputMeshRenderer, 0);
        SetReceiveShadows(inputMeshRenderer, false);

        return val2;
    }

    private static void UpdateWristState5(TMP_Text inputTMP_Text, string inputText)
    {
        inputText = GetToUpperInvariant(inputText ?? "");
        if (AreDifferent2(GetText(inputTMP_Text), inputText))
        {
            SetText(inputTMP_Text, inputText);
        }
    }

    private static Image AddComponent2(RectTransform inputRectTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, Sprite inputSprite)
    {
        Image val = GetGameObject(ComputeWristValue2(inputRectTransform, "Dial", inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<Image>();
        SetSprite(val, inputSprite);
        SetRaycastTarget(val, false);

        return val;
    }

    private static RectTransform ComputeWristValue2(RectTransform inputRectTransform, string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        GameObject capturedHostObject = CreateGameObject2(inputText, new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform2(capturedHostObject), inputRectTransform, false);
        RectTransform val  = (RectTransform)GetTransform2(capturedHostObject);
        Vector2       val2 = new(0f, 1f);
        SetPivot(val, val2);
        Vector2 capturedVector2;
        SetAnchorMax(val, capturedVector2 = val2);
        SetAnchorMin(val, capturedVector2);
        SetAnchoredPosition(val, new Vector2(inputValue, 0f - inputValue2));
        SetSizeDelta(val, new Vector2(inputValue3,       inputValue4));

        return val;
    }

    private static TMP_Text AddComponent3(RectTransform inputRectTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, TextAlignmentOptions inputTextAlignmentOptions)
    {
        TextMeshProUGUI val = GetGameObject(ComputeWristValue2(inputRectTransform, "Text", inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<TextMeshProUGUI>();
        PracticeUiResources.UpdatePracticeUiResourcesState(val, true);
        SetFontSize(val, inputValue5);
        SetAlignment(val, inputTextAlignmentOptions);
        SetRichText(val, false);
        SetTextWrappingMode(val, 0);
        SetOverflowMode(val, 0);
        SetRaycastTarget(val, false);

        return val;
    }

    public void Dispose()
    {
        SetOnBeforeRender2(Clamp01State2);
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }

        foreach (Object item in items2)
        {
            if (AreDifferent(item, null))
            {
                Destroy(item);
            }
        }

        items2.Clear();
    }

    private bool ClearResult2(float inputValue, out Vector2 inputPosition, ref WristData inputWristData)
    {
        inputPosition = Vector2.zero;
        inputWristData.items.Clear();
        List<Vector2> list  = new();
        float[]       array = new float[3] { -0.15f, 0f, 0.15f, };
        foreach (float num in array)
        {
            Clear(inputWristData.vector3Array, inputWristData.floatArray, inputWristData.floatArray2, inputWristData.items2, (inputValue + num * 0.03f) / inputWristData.elapsedTime, inputWristData.elapsedTime2, inputWristData.items3);
            list.AddRange(inputWristData.items3);
        }

        selectedIndex7 = list.Count;
        if (list.Count >= 6)
        {
            Vector2 val  = list[0];
            Vector2 val2 = list[0];
            foreach (Vector2 item in list)
            {
                val  = Vector2.Min(val, item);
                val2 = Vector2.Max(val2, item);
            }

            inputPosition = (val + val2) * 0.5f;
            for (int j = 0; j < list.Count; j++)
            {
                List<Vector2> list2 = list;
                int           i     = j;
                list2[i] -= inputPosition;
            }

            List<Vector2> list3 = RemoveAt(list);
            if (list3.Count < 3)
            {
                return false;
            }

            int num2 = 0;
            while (true)
            {
                if (num2 < 48)
                {
                    float   num3 = num2 * MathF.PI * 2f / 48f;
                    Vector2 val3 = new(Mathf.Cos(num3), Mathf.Sin(num3));
                    float   num4 = GetCount(list3, val3);
                    if (!(num4 > 0f))
                    {
                        break;
                    }

                    inputWristData.items.Add(val3 * (num4 * inputWristData.elapsedTime + 0.0015f));
                    num2++;

                    continue;
                }

                return true;
            }

            inputWristData.items.Clear();

            return false;
        }

        return false;
    }

    internal static float GetX(Vector2 inputPosition, Vector2 inputPosition2, Vector2 inputPosition3) => (inputPosition2.x - inputPosition.x) * (inputPosition3.y - inputPosition.y) - (inputPosition2.y - inputPosition.y) * (inputPosition3.x - inputPosition.x);

    private static void SetOnBeforeRender(UnityAction inputUnityAction) => Application.onBeforeRender += inputUnityAction;

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static Transform GetTransform2(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static Mesh CreateMesh() => new();

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static Transform GetTransform3(Component inputComponent) => inputComponent.transform;

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetSortingOrder(Canvas inputCanvas, int inputIndex) => inputCanvas.sortingOrder = inputIndex;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetPivot(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.pivot = inputPosition;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetCharacterSpacing(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.characterSpacing = inputValue;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static void SetEnableAutoSizing(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.enableAutoSizing = inputEnabled;

    private static void SetFontSizeMin(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMin = inputValue;

    private static void SetFontSizeMax(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMax = inputValue;

    private static void SetType(Image inputImage, Image.Type inputType) => inputImage.type = inputType;

    private static void SetPixelsPerUnitMultiplier(Image inputImage, float inputValue) => inputImage.pixelsPerUnitMultiplier = inputValue;

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static float GetFontSize(TMP_Text inputTMP_Text) => inputTMP_Text.fontSize;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static Vector3 GetInverseTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.InverseTransformPoint(inputPosition);

    private static Vector3 GetLossyScale(Transform inputTransform) => inputTransform.lossyScale;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private static int GetIndexOf(string inputText, char inputChar) => inputText.IndexOf(inputChar);

    private static string GetSubstring(string inputText, int inputIndex, int inputIndex2) => inputText.Substring(inputIndex, inputIndex2);

    private static string GetSubstring2(string inputText, int inputIndex) => inputText.Substring(inputIndex);

    private static RectTransform GetRectTransform(Graphic inputGraphic) => inputGraphic.rectTransform;

    private static Vector2 GetSizeDelta(RectTransform inputRectTransform) => inputRectTransform.sizeDelta;

    private static Vector2 GetAnchoredPosition(RectTransform inputRectTransform) => inputRectTransform.anchoredPosition;

    private static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;

    private static string BuildWristText2(string inputText, string inputText2) => inputText + inputText2;

    private static string BuildWristText3(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static Vector3 GetUp(Transform inputTransform) => inputTransform.up;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static float GetDeltaTime() => Time.deltaTime;

    private static void SetAlpha(CanvasGroup inputCanvasGroup, float inputValue) => inputCanvasGroup.alpha = inputValue;

    private static CultureInfo GetInvariantCulture() => CultureInfo.InvariantCulture;

    private static Transform GetParent(Transform inputTransform) => inputTransform.parent;

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static Quaternion GetRotation(Transform inputTransform) => inputTransform.rotation;

    private static void SetPositionAndRotation(Transform inputTransform, Vector3 inputPosition, Quaternion inputRotation) => inputTransform.SetPositionAndRotation(inputPosition, inputRotation);

    private static Mesh GetSharedMesh(MeshFilter inputMeshFilter) => inputMeshFilter.sharedMesh;

    private static Vector3 GetTransformDirection(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformDirection(inputPosition);

    private static Vector3 GetTransformPoint(Transform inputTransform, Vector3 inputPosition) => inputTransform.TransformPoint(inputPosition);

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static Mesh GetSharedMesh2(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.sharedMesh;

    private static bool GetIsReadable(Mesh inputMesh) => inputMesh.isReadable;

    private static Matrix4x4[] GetBindposes(Mesh inputMesh) => inputMesh.bindposes;

    private static Transform[] GetBones(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.bones;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static bool StartsWith(string inputText, string inputText2) => inputText.StartsWith(inputText2);

    private static Vector3[] GetVertices(Mesh inputMesh) => inputMesh.vertices;

    private static BoneWeight[] GetBoneWeights(Mesh inputMesh) => inputMesh.boneWeights;

    private static int[] GetTriangles(Mesh inputMesh) => inputMesh.triangles;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static Material GetSharedMaterial(Renderer inputRenderer) => inputRenderer.sharedMaterial;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static void SetSharedMaterials(Renderer inputRenderer, Material[] inputMaterialArray) => inputRenderer.sharedMaterials = inputMaterialArray;

    private static Shader GetShader(Material inputMaterial) => inputMaterial.shader;

    private static string[] GetTexturePropertyNames(Material inputMaterial) => inputMaterial.GetTexturePropertyNames();

    private static string GetJoin(string inputText, string[] inputStringArray) => string.Join(inputText, inputStringArray);

    private static string BuildWristText4(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static Material CreateMaterial(Material inputMaterial) => new(inputMaterial);

    private static bool GetHasProperty(Material inputMaterial, string inputText) => inputMaterial.HasProperty(inputText);

    private static void SetColor2(Material inputMaterial, string inputText, Color inputColor) => inputMaterial.SetColor(inputText, inputColor);

    private static Texture2D GetWhiteTexture() => Texture2D.whiteTexture;

    private static void SetTexture(Material inputMaterial, string inputText, Texture inputTexture) => inputMaterial.SetTexture(inputText, inputTexture);

    private static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

    private static Vector3 GetLocalScale(Transform inputTransform) => inputTransform.localScale;

    private static void SetVertices(Mesh inputMesh, List<Vector3> inputListVector3) => inputMesh.SetVertices(inputListVector3);

    private static void SetNormals(Mesh inputMesh, List<Vector3> inputListVector3) => inputMesh.SetNormals(inputListVector3);

    private static void SetColors32(Mesh inputMesh, Color32[] inputColor32Array) => inputMesh.colors32 = inputColor32Array;

    private static void SetSubMeshCount(Mesh inputMesh, int inputIndex) => inputMesh.subMeshCount = inputIndex;

    private static void SetTriangles(Mesh inputMesh, List<int> inputListInt, int inputIndex) => inputMesh.SetTriangles(inputListInt, inputIndex);

    private static void SetRecalculateBounds(Mesh inputMesh) => inputMesh.RecalculateBounds();

    private static void Clear2(Mesh inputMesh) => inputMesh.Clear();

    private static void SetVertices2(Mesh inputMesh, Vector3[] inputVector3Array) => inputMesh.vertices = inputVector3Array;

    private static void SetNormals2(Mesh inputMesh, Vector3[] inputVector3Array) => inputMesh.normals = inputVector3Array;

    private static void SetSharedMesh(MeshFilter inputMeshFilter, Mesh inputMesh) => inputMeshFilter.sharedMesh = inputMesh;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static void SetReceiveShadows(Renderer inputRenderer, bool inputEnabled) => inputRenderer.receiveShadows = inputEnabled;

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static bool AreDifferent2(string inputText, string inputText2) => inputText != inputText2;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetOverflowMode(TMP_Text inputTMP_Text, TextOverflowModes inputTextOverflowModes) => inputTMP_Text.overflowMode = inputTextOverflowModes;

    private static void SetOnBeforeRender2(UnityAction inputUnityAction) => Application.onBeforeRender -= inputUnityAction;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static CultureInfo GetCurrentCulture() => CultureInfo.CurrentCulture;

    private static DateTimeFormatInfo GetDateTimeFormat(CultureInfo inputCultureInfo) => inputCultureInfo.DateTimeFormat;

    private static string GetShortTimePattern(DateTimeFormatInfo inputDateTimeFormatInfo) => inputDateTimeFormatInfo.ShortTimePattern;

    private static bool GetContains(string inputText, string inputText2) => inputText.Contains(inputText2);

    [Serializable]
    private sealed class WristCallbackState
    {
        public static readonly WristCallbackState instance = new();

        public static Func<float, string> valueProvider;

        public static Comparison<Vector2> comparisonVector2;

        internal string BuildWristText(float inputValue) => BuildWristText2(inputValue.ToString("0.0"), " m/s");

        internal int ComputeWristValue(Vector2 inputPosition, Vector2 inputPosition2)
        {
            if (inputPosition.x == inputPosition2.x)
            {
                return inputPosition.y.CompareTo(inputPosition2.y);
            }

            return inputPosition.x.CompareTo(inputPosition2.x);
        }

        internal static string BuildWristText2(string inputText, string inputText2) => inputText + inputText2;
    }

    [StructLayout(LayoutKind.Auto)]
    private struct WristData
    {
        public List<Vector2> items;

        public Vector3[] vector3Array;

        public float[] floatArray;

        public float[] floatArray2;

        public List<int> items2;

        public float elapsedTime;

        public float elapsedTime2;

        public List<Vector2> items3;

        public Wrist wrist;
    }
}