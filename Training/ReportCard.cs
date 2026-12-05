using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class ReportCard
{

    private const float elapsedTime = 1400f;

    private const float elapsedTime2 = 640f;

    private const float elapsedTime3 = 0.0006f;

    private const float elapsedTime4 = 54f;

    private const float elapsedTime5 = 7.5f;

    private readonly GameObject hostObject;

    private readonly Image[] imageArray = new Image[48];

    private readonly TMP_Text labelText;

    private readonly TMP_Text labelText2;

    private readonly TMP_Text labelText3;

    private readonly TMP_Text labelText4;

    private readonly TMP_Text labelText5;

    private readonly TMP_Text labelText6;

    private readonly TMP_Text labelText7;

    private readonly Image panelImage;

    private readonly Image panelImage2;

    private readonly Image panelImage3;

    private readonly Image panelImage4;

    private float elapsedTime6;

    private float elapsedTime7;

    private bool isEnabled;

    private Func<float, string> valueProvider = inputValue =>
                                                {
                                                    return ReportCardCallbackState.BuildReportCardText2(inputValue.ToString("0.0"), " m/s");
                                                };

    public ReportCard()
    {
        hostObject = CreateGameObject("Training report", new Type[3]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
        });

        SetDontDestroyOnLoad(hostObject);
        Canvas component = hostObject.GetComponent<Canvas>();
        SetRenderMode(component, (RenderMode)2);
        SetSortingOrder(component, 2);
        SetDynamicPixelsPerUnit(hostObject.GetComponent<CanvasScaler>(), 4f);
        RectTransform capturedPanelTransform = (RectTransform)GetTransform(hostObject);
        SetSizeDelta(capturedPanelTransform, new Vector2(1400f, 640f));
        panelImage  = AddComponent(capturedPanelTransform, "Back",       PracticeUiResources.sprite6, 1400f, 640f, 54f);
        panelImage2 = AddComponent(capturedPanelTransform, "Edge",       PracticeUiResources.sprite7, 1400f, 640f, 54f);
        panelImage3 = AddComponent(capturedPanelTransform, "Inner edge", PracticeUiResources.sprite8, 1376f, 616f, 44f);
        labelText   = AddComponent3(capturedPanelTransform, 70f, 40f, 900f, 60f, 40f, (TextAlignmentOptions)513);
        SetCharacterSpacing(labelText, 4f);
        UpdateReportCardState(labelText, 24f);
        labelText2 = AddComponent3(capturedPanelTransform, 930f, 40f, 400f, 60f,  40f,  (TextAlignmentOptions)516);
        labelText3 = AddComponent3(capturedPanelTransform, 66f,  96f, 760f, 130f, 112f, (TextAlignmentOptions)513);
        UpdateReportCardState(labelText3, 56f);
        labelText4 = AddComponent3(capturedPanelTransform, 780f, 110f, 550f, 100f, 72f, (TextAlignmentOptions)516);
        float num = 1260f / imageArray.Length;
        for (int num2 = 0; num2 < imageArray.Length; num2++)
        {
            imageArray[num2] = AddComponent2(capturedPanelTransform, 70f + num2 * num + 2f, 416f, num - 4f, 4f);
        }

        panelImage4 = AddComponent2(capturedPanelTransform, 70f, 420f, 1260f, 2f);
        labelText5  = AddComponent3(capturedPanelTransform, 70f, 446f, 1260f, 50f, 32f, (TextAlignmentOptions)513);
        SetCharacterSpacing(labelText5, 3f);
        labelText6 = AddComponent3(capturedPanelTransform, 70f, 520f, 200f, 70f, 30f, (TextAlignmentOptions)513);
        SetCharacterSpacing(labelText6, 6f);
        SetText(labelText6, "COACH");
        labelText7 = AddComponent3(capturedPanelTransform, 250f, 512f, 1080f, 86f, 34f, (TextAlignmentOptions)513);
        SetEnableAutoSizing(labelText7, true);
        SetFontSizeMin(labelText7, 22f);
        SetFontSizeMax(labelText7, 34f);
        SetTextWrappingMode(labelText7, (TextWrappingModes)1);
        SetActive(hostObject, false);
    }

    public bool Showing => GetActiveSelf(hostObject);

    public Transform Root => GetTransform(hostObject);

    public Stats.Report Report { get; private set; }

    public void Show(Stats.Report r, Func<float, string> speed)
    {
        if (r != null)
        {
            Report = r;
            if (speed != null)
            {
                valueProvider = speed;
            }

            elapsedTime6 = GetTime() + 7.5f;
            isEnabled    = false;
            bool flag = r.time > 0f && r.score < 0;
            SetText(labelText, GetToUpperInvariant(r.name ?? ""));
            TMP_Text field = labelText2;
            string   capturedDisplayText;
            if (r.newBest)
            {
                capturedDisplayText = "NEW BEST";
            }
            else if (r.medal >= 1 && r.medal <= 3)
            {
                capturedDisplayText = GetToUpperInvariant(Packs.MedalName(r.medal));
            }
            else
            {
                capturedDisplayText = !flag || r.best > 0f ? "" : "FIRST RUN";
            }

            SetText(field,      capturedDisplayText);
            SetText(labelText3, GetToUpperInvariant(flag ? Trainer.Clock(r.time) : r.result));
            if (flag && r.best > 0f)
            {
                SetText(labelText4, Trainer.Delta(r.time - r.best));
            }
            else
            {
                SetText(labelText4, "");
            }

            float num = Mathf.Max(1f, r.top);
            for (int i = 0; i < imageArray.Length; i++)
            {
                float         num2                   = r.speeds != null && i < r.speeds.Length ? r.speeds[i] : 0f;
                RectTransform capturedPanelTransform = GetRectTransform(imageArray[i]);
                float         num3                   = Mathf.Max(4f, 166f * Mathf.Clamp01(num2 / num));
                SetSizeDelta(capturedPanelTransform, new Vector2(GetSizeDelta(capturedPanelTransform).x,               num3));
                SetAnchoredPosition(capturedPanelTransform, new Vector2(GetAnchoredPosition(capturedPanelTransform).x, 0f - (420f - num3)));
            }

            SetText(labelText5, GetToUpperInvariant(Concat(new string[7]
            {
                    "Top ",
                    valueProvider(r.top),
                    "   ·   average ",
                    valueProvider(r.average),
                    "   ·   in the air ",
                    Mathf.RoundToInt(r.air * 100f).ToString(),
                    "%",
            })));

            SetText(labelText7, r.tip ?? "");
            SetActive(hostObject, true);
        }
    }

    public void Hide()
    {
        elapsedTime6 = 0f;
        if (GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    public void Tick(Transform head, float scale)
    {
        if (!GetActiveSelf(hostObject))
        {
            return;
        }

        float num = elapsedTime6 - GetTime();
        if (num <= 0f || AreEqual(head, null))
        {
            SetActive(hostObject, false);

            return;
        }

        Vector3 val = GetForward(head);
        val.y = 0f;
        float num2 = val.sqrMagnitude > 0.0001f ? Mathf.Atan2(val.x, val.z) * 57.29578f : elapsedTime7;
        elapsedTime7 = isEnabled ? Mathf.LerpAngle(elapsedTime7, num2, 1f - Mathf.Exp(-3f * GetDeltaTime())) : num2;
        isEnabled    = true;
        Vector3   val2                    = Quaternion.Euler(0f, elapsedTime7, 0f) * Vector3.forward;
        Vector3   val3                    = GetPosition(head) + (val2 * 1.15f - Vector3.up * 0.36f) * scale;
        Transform capturedTargetTransform = GetTransform(hostObject);
        SetPosition(capturedTargetTransform, val3);
        SetRotation(capturedTargetTransform, Quaternion.LookRotation(val3 - GetPosition(head), Vector3.up));
        SetLocalScale(capturedTargetTransform, Vector3.one * (0.0006f * scale));
        float num3  = Mathf.Clamp01(num / 0.4f)            * Mathf.Clamp01((7.5f - num) / 0.2f);
        Color field = PracticeTheme.themeColor;
        Color val4  = new(0.92f, 0.97f, 1f);
        Color val5  = new(0.55f, 0.72f, 0.82f);
        SetColor(panelImage,  new Color(0.012f,  0.04f,   0.07f,   0.88f * num3));
        SetColor(panelImage2, new Color(field.r, field.g, field.b, 0.9f  * num3));
        SetColor(panelImage3, new Color(field.r, field.g, field.b, 0.3f  * num3));
        SetColor(labelText,   new Color(val5.r,  val5.g,  val5.b,  num3));
        Color val6;
        if (Report != null && Report.newBest)
        {
            val6 = PracticeTheme.themeColor3;
        }
        else
        {
            val6 = Report == null || Report.medal < 1 || Report.medal > 3 ? field : Packs.MedalColour(Report.medal);
        }

        SetColor(labelText2, new Color(val6.r, val6.g, val6.b, num3));
        SetColor(labelText3, new Color(val4.r, val4.g, val4.b, num3));
        Color val7 = Report == null || !(Report.best > 0f) || Report.time <= 0f ? val4 : PracticeTheme.GetAbs(Report.time - Report.best);
        SetColor(labelText4,  new Color(val7.r,  val7.g,  val7.b,  num3));
        SetColor(labelText5,  new Color(val4.r,  val4.g,  val4.b,  0.9f * num3));
        SetColor(labelText6,  new Color(field.r, field.g, field.b, num3));
        SetColor(labelText7,  new Color(val4.r,  val4.g,  val4.b,  num3));
        SetColor(panelImage4, new Color(field.r, field.g, field.b, 0.5f * num3));
        float num4 = Mathf.Clamp01((7.5f - num)                         / 0.6f);
        for (int i = 0; i < imageArray.Length; i++)
        {
            bool  flag = i < num4 * imageArray.Length;
            float num5 = Report != null && Report.speeds != null && i < Report.speeds.Length ? Report.speeds[i] : 0f;
            float num6 = Report == null || Report.top    <= 0f ? 0f : Mathf.Clamp01(num5 / Report.top);
            Color val8 = Color.Lerp(field, Color.white, 0.45f                                           * num6);
            SetColor(imageArray[i], new Color(val8.r, val8.g, val8.b, (flag ? 0.4f + 0.55f * num6 : 0f) * num3));
        }
    }

    private static Image AddComponent(RectTransform inputRectTransform, string inputText, Sprite inputSprite, float inputValue, float inputValue2, float inputValue3)
    {
        GameObject val = CreateGameObject(inputText, new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val), inputRectTransform, false);
        SetSizeDelta((RectTransform)GetTransform(val), new Vector2(inputValue, inputValue2));
        Image val2 = val.AddComponent<Image>();
        SetSprite(val2, inputSprite);
        SetType(val2, (Image.Type)1);
        SetPixelsPerUnitMultiplier(val2, PracticeUiResources.GetMax(inputSprite, inputValue3));
        SetRaycastTarget(val2, false);

        return val2;
    }

    private static RectTransform ComputeReportCardValue(RectTransform inputRectTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        GameObject capturedHostObject = CreateGameObject("Part", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(capturedHostObject), inputRectTransform, false);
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

    private static Image AddComponent2(RectTransform inputRectTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        Image val = GetGameObject(ComputeReportCardValue(inputRectTransform, inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<Image>();
        SetRaycastTarget(val, false);

        return val;
    }

    private static TMP_Text AddComponent3(RectTransform inputRectTransform, float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, TextAlignmentOptions inputTextAlignmentOptions)
    {
        TextMeshProUGUI val = GetGameObject(ComputeReportCardValue(inputRectTransform, inputValue, inputValue2, inputValue3, inputValue4)).AddComponent<TextMeshProUGUI>();
        PracticeUiResources.UpdatePracticeUiResourcesState(val, true);
        SetFontSize(val, inputValue5);
        SetAlignment(val, inputTextAlignmentOptions);
        SetRichText(val, false);
        SetTextWrappingMode(val, 0);
        SetOverflowMode(val, 0);
        SetRaycastTarget(val, false);

        return val;
    }

    private static void UpdateReportCardState(TMP_Text inputTMP_Text, float inputValue)
    {
        SetEnableAutoSizing(inputTMP_Text, true);
        SetFontSizeMin(inputTMP_Text, inputValue);
        SetFontSizeMax(inputTMP_Text, GetFontSize(inputTMP_Text));
        SetOverflowMode(inputTMP_Text, (TextOverflowModes)1);
    }

    public void Dispose()
    {
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }
    }

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetSortingOrder(Canvas inputCanvas, int inputIndex) => inputCanvas.sortingOrder = inputIndex;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetCharacterSpacing(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.characterSpacing = inputValue;

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static void SetEnableAutoSizing(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.enableAutoSizing = inputEnabled;

    private static void SetFontSizeMin(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMin = inputValue;

    private static void SetFontSizeMax(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMax = inputValue;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static float GetTime() => Time.time;

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static RectTransform GetRectTransform(Graphic inputGraphic) => inputGraphic.rectTransform;

    private static Vector2 GetSizeDelta(RectTransform inputRectTransform) => inputRectTransform.sizeDelta;

    private static Vector2 GetAnchoredPosition(RectTransform inputRectTransform) => inputRectTransform.anchoredPosition;

    private static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static float GetDeltaTime() => Time.deltaTime;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static void SetType(Image inputImage, Image.Type inputType) => inputImage.type = inputType;

    private static void SetPixelsPerUnitMultiplier(Image inputImage, float inputValue) => inputImage.pixelsPerUnitMultiplier = inputValue;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetPivot(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.pivot = inputPosition;

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetOverflowMode(TMP_Text inputTMP_Text, TextOverflowModes inputTextOverflowModes) => inputTMP_Text.overflowMode = inputTextOverflowModes;

    private static float GetFontSize(TMP_Text inputTMP_Text) => inputTMP_Text.fontSize;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    [Serializable]
    private sealed class ReportCardCallbackState
    {
        public static readonly ReportCardCallbackState instance = new();

        public static Func<float, string> valueProvider;

        internal string BuildReportCardText(float inputValue) => BuildReportCardText2(inputValue.ToString("0.0"), " m/s");

        internal static string BuildReportCardText2(string inputText, string inputText2) => inputText + inputText2;
    }
}