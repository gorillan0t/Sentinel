using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class Banner
{
    private const float elapsedTime = 1400f;

    private const float elapsedTime2 = 300f;

    private const float elapsedTime3 = 0.00075f;

    private const float elapsedTime4 = 54f;

    private readonly GameObject hostObject;

    private readonly TMP_Text labelText;

    private readonly Image panelImage;

    private readonly Image panelImage2;

    private readonly Image panelImage3;

    private readonly Image panelImage4;

    private float elapsedTime5;

    private float elapsedTime6;

    private Color themeColor = new(0.92f, 0.97f, 1f);

    public Banner()
    {
        hostObject = CreateGameObject("Training banner", new Type[3]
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
        RectTransform val = (RectTransform)GetTransform(hostObject);
        SetSizeDelta(val, new Vector2(1400f, 300f));
        panelImage = AddComponent(val, "Back", Vector2.zero, new Vector2(1400f, 300f), PracticeUiResources.sprite6, 54f);
        SetShowMaskGraphic(GetGameObject(panelImage).AddComponent<Mask>(), true);
        panelImage4 = AddComponent((RectTransform)GetTransform2(panelImage), "Sweep", Vector2.zero, new Vector2(220f, 300f), PracticeUiResources.sprite12, 0f);
        SetLocalRotation(GetRectTransform(panelImage4), Quaternion.Euler(0f, 0f, 90f));
        SetSizeDelta(GetRectTransform(panelImage4), new Vector2(300f, 220f));
        panelImage2 = AddComponent(val, "Edge",       Vector2.zero, new Vector2(1400f, 300f), PracticeUiResources.sprite7, 54f);
        panelImage3 = AddComponent(val, "Inner edge", Vector2.zero, new Vector2(1376f, 276f), PracticeUiResources.sprite8, 44f);
        GameObject val2 = CreateGameObject("Text", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val2), val, false);
        SetSizeDelta((RectTransform)GetTransform(val2), new Vector2(1300f, 300f));
        labelText = val2.AddComponent<TextMeshProUGUI>();
        PracticeUiResources.UpdatePracticeUiResourcesState(labelText, true);
        SetFontSize(labelText, 120f);
        SetEnableAutoSizing(labelText, true);
        SetFontSizeMin(labelText, 50f);
        SetFontSizeMax(labelText, 230f);
        SetCharacterSpacing(labelText, 6f);
        SetAlignment(labelText, (TextAlignmentOptions)514);
        SetTextWrappingMode(labelText, 0);
        SetRaycastTarget(labelText, false);
        SetRichText(labelText, false);
        SetActive(hostObject, false);
    }

    public string Text
    {
        get
        {
            if (!GetActiveSelf(hostObject))
            {
                return "";
            }

            return GetText(labelText);
        }
    }

    private static Image AddComponent(RectTransform inputRectTransform, string inputText, Vector2 inputPosition, Vector2 inputPosition2, Sprite inputSprite, float inputValue)
    {
        GameObject val = CreateGameObject(inputText, new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val), inputRectTransform, false);
        RectTransform val2 = (RectTransform)GetTransform(val);
        SetAnchoredPosition(val2, inputPosition);
        SetSizeDelta(val2, inputPosition2);
        Image val3 = val.AddComponent<Image>();
        SetSprite(val3, inputSprite);
        if (AreDifferent(inputSprite, null))
        {
            Vector4 val4 = GetBorder(inputSprite);
            if (val4.sqrMagnitude > 0f)
            {
                SetType(val3, (Image.Type)1);
                SetPixelsPerUnitMultiplier(val3, PracticeUiResources.GetMax(inputSprite, inputValue));
            }
        }

        SetRaycastTarget(val3, false);

        return val3;
    }

    public void Show(string message, float seconds, Color? colour = null)
    {
        SetText(labelText, GetToUpperInvariant(message ?? ""));
        themeColor   = colour ?? new Color(0.92f, 0.97f, 1f);
        elapsedTime6 = seconds;
        elapsedTime5 = GetTime() + seconds;
        SetActive(hostObject, true);
    }

    public void Hide()
    {
        elapsedTime5 = 0f;
        if (GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    public void Tick(Transform head, float scale)
    {
        if (GetActiveSelf(hostObject))
        {
            float num = elapsedTime5 - GetTime();
            if (num <= 0f || AreEqual(head, null))
            {
                SetActive(hostObject, false);

                return;
            }

            Vector3 val = GetForward(head);
            val.y = 0f;
            val   = val.sqrMagnitude > 0.0001f ? val.normalized : Vector3.forward;
            Vector3   val2                    = GetPosition(head) + (val * 1.1f + Vector3.up * 0.05f) * scale;
            Transform capturedTargetTransform = GetTransform(hostObject);
            SetPosition(capturedTargetTransform, val2);
            SetRotation(capturedTargetTransform, Quaternion.LookRotation(val2 - GetPosition(head), Vector3.up));
            SetLocalScale(capturedTargetTransform, Vector3.one * (0.00075f * scale));
            float num2  = Mathf.Clamp01(num / Mathf.Min(0.3f, elapsedTime6));
            Color field = PracticeTheme.themeColor;
            SetColor(panelImage,  new Color(0.012f,  0.04f,   0.07f,   0.86f * num2));
            SetColor(panelImage2, new Color(field.r, field.g, field.b, 0.9f  * num2));
            SetColor(panelImage3, new Color(field.r, field.g, field.b, 0.3f  * num2));
            SetColor(panelImage4, new Color(field.r, field.g, field.b, 0.12f * num2));
            SetAnchoredPosition(GetRectTransform(panelImage4), new Vector2(Mathf.Repeat(GetTime() * 900f, 1800f) - 700f - 200f, 0f));
            SetColor(labelText, new Color(themeColor.r, themeColor.g, themeColor.b, num2));
        }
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

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void SetShowMaskGraphic(Mask inputMask, bool inputEnabled) => inputMask.showMaskGraphic = inputEnabled;

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static RectTransform GetRectTransform(Graphic inputGraphic) => inputGraphic.rectTransform;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetEnableAutoSizing(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.enableAutoSizing = inputEnabled;

    private static void SetFontSizeMin(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMin = inputValue;

    private static void SetFontSizeMax(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSizeMax = inputValue;

    private static void SetCharacterSpacing(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.characterSpacing = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static void SetAnchoredPosition(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchoredPosition = inputPosition;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Vector4 GetBorder(Sprite inputSprite) => inputSprite.border;

    private static void SetType(Image inputImage, Image.Type inputType) => inputImage.type = inputType;

    private static void SetPixelsPerUnitMultiplier(Image inputImage, float inputValue) => inputImage.pixelsPerUnitMultiplier = inputValue;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static float GetTime() => Time.time;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);
}