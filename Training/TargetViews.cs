using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class TargetViews
{

    private const float elapsedTime = 200f;

    private readonly GameObject hostObject;

    private readonly List<TargetViewsHelper> items = new();

    private int selectedIndex;

    public TargetViews()
    {
        hostObject = CreateGameObject("Training targets");
        SetDontDestroyOnLoad(hostObject);
    }

    public void Begin() => selectedIndex = 0;

    public void Add(Vector3 at, float radius, Vector3 head, float alpha, float grow, string label)
    {
        if (selectedIndex >= items.Count)
        {
            items.Add(GetComponentResult());
        }

        TargetViewsHelper @class = items[selectedIndex++];
        if (!GetActiveSelf(@class.hostObject))
        {
            SetActive(@class.hostObject, true);
        }

        Transform capturedTargetTransform = GetTransform(@class.hostObject);
        SetPosition(capturedTargetTransform, at);
        Vector3 val = at - head;
        if (val.sqrMagnitude > 0.0001f)
        {
            SetRotation(capturedTargetTransform, Quaternion.LookRotation(val, Vector3.up));
        }

        SetLocalScale(capturedTargetTransform, Vector3.one * (radius * 2f * grow / 200f));
        Color field = PracticeTheme.themeColor;
        SetColor(@class.panelImage,  new Color(field.r, field.g, field.b, 0.92f * alpha));
        SetColor(@class.panelImage2, new Color(1f,      1f,      1f,      0.95f * alpha));
        SetColor(@class.panelImage3, new Color(field.r, field.g, field.b, 0.95f * alpha));
        SetColor(@class.panelImage4, new Color(1f,      1f,      1f,      alpha));
        SetColor(@class.panelImage5, new Color(1f,      1f,      1f,      0.5f * alpha));
        string capturedDisplayText = label ?? "";
        if (AreDifferent(GetText(@class.labelText), capturedDisplayText))
        {
            SetText(@class.labelText, capturedDisplayText);
        }

        SetColor(@class.labelText, new Color(0.08f, 0.08f, 0.1f, alpha));
    }

    public void End()
    {
        for (int i = selectedIndex; i < items.Count; i++)
        {
            if (GetActiveSelf(items[i].hostObject))
            {
                SetActive(items[i].hostObject, false);
            }
        }
    }

    public void HideAll()
    {
        Begin();
        End();
    }

    private TargetViewsHelper GetComponentResult()
    {
        TargetViewsHelper @class = new();
        @class.hostObject = CreateGameObject2("Target", new Type[3]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
        });

        TargetViewsHelper targetViewsHelper = @class;
        SetParent(GetTransform(targetViewsHelper.hostObject), GetTransform(hostObject), false);
        Canvas component = targetViewsHelper.hostObject.GetComponent<Canvas>();
        SetRenderMode(component, (RenderMode)2);
        SetSortingOrder(component, 5);
        SetDynamicPixelsPerUnit(targetViewsHelper.hostObject.GetComponent<CanvasScaler>(), 4f);
        RectTransform val = (RectTransform)GetTransform(targetViewsHelper.hostObject);
        SetSizeDelta(val, new Vector2(200f, 200f));
        targetViewsHelper.panelImage  = AddComponent(val, 1f,    PracticeUiResources.sprite4);
        targetViewsHelper.panelImage2 = AddComponent(val, 0.72f, PracticeUiResources.sprite4);
        targetViewsHelper.panelImage3 = AddComponent(val, 0.46f, PracticeUiResources.sprite4);
        targetViewsHelper.panelImage4 = AddComponent(val, 0.2f,  PracticeUiResources.sprite4);
        targetViewsHelper.panelImage5 = AddComponent(val, 1.04f, PracticeUiResources.sprite5);
        GameObject val2 = CreateGameObject2("Number", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val2), val, false);
        SetSizeDelta((RectTransform)GetTransform(val2), new Vector2(200f, 200f));
        TextMeshProUGUI val3 = val2.AddComponent<TextMeshProUGUI>();
        PracticeUiResources.UpdatePracticeUiResourcesState(val3, true);
        SetFontSize(val3, 46f);
        SetAlignment(val3, (TextAlignmentOptions)514);
        SetTextWrappingMode(val3, 0);
        SetRaycastTarget(val3, false);
        SetRichText(val3, false);
        targetViewsHelper.labelText = val3;

        return targetViewsHelper;
    }

    private static Image AddComponent(RectTransform inputRectTransform, float inputValue, Sprite inputSprite)
    {
        GameObject val = CreateGameObject2("Disc", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val), inputRectTransform, false);
        SetSizeDelta((RectTransform)GetTransform(val), new Vector2(200f * inputValue, 200f * inputValue));
        Image val2 = val.AddComponent<Image>();
        SetSprite(val2, inputSprite);
        SetRaycastTarget(val2, false);

        return val2;
    }

    public void Dispose()
    {
        if (AreDifferent2(hostObject, null))
        {
            Destroy(hostObject);
        }
    }

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

    private static bool AreDifferent(string inputText, string inputText2) => inputText != inputText2;

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetSortingOrder(Canvas inputCanvas, int inputIndex) => inputCanvas.sortingOrder = inputIndex;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static bool AreDifferent2(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private sealed class TargetViewsHelper
    {
        public GameObject hostObject;

        public TMP_Text labelText;

        public Image panelImage;

        public Image panelImage2;

        public Image panelImage3;

        public Image panelImage4;

        public Image panelImage5;
    }
}