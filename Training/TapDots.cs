using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class TapDots
{

    private const float elapsedTime = 4f;

    private const float elapsedTime2 = 0.06f;

    private const int selectedIndex = 40;

    private readonly GameObject hostObject;

    private readonly List<TapDotsHelper> items = new();

    private int selectedIndex2;

    public TapDots()
    {
        hostObject = CreateGameObject("Training hand taps");
        SetDontDestroyOnLoad(hostObject);
    }

    public int Count
    {
        get
        {
            int num = 0;
            foreach (TapDotsHelper item in items)
            {
                if (GetActiveSelf(item.hostObject))
                {
                    num++;
                }
            }

            return num;
        }
    }

    public void Add(Vector3 at, bool left)
    {
        TapDotsHelper @class;
        if (items.Count < 40)
        {
            @class = GetComponentResult();
            items.Add(@class);
        }
        else
        {
            @class         = items[selectedIndex2];
            selectedIndex2 = (selectedIndex2 + 1) % 40;
        }

        @class.worldPosition = at;
        @class.elapsedTime   = GetTime();
        @class.isEnabled     = left;
        SetActive(@class.hostObject, true);
    }

    public void Draw(float now, Vector3 head, float scale)
    {
        Color field = PracticeTheme.themeColor;
        foreach (TapDotsHelper item in items)
        {
            if (GetActiveSelf(item.hostObject))
            {
                float num = now - item.elapsedTime;
                if (num < 4f)
                {
                    Transform capturedTargetTransform = GetTransform(item.hostObject);
                    Vector3   val                     = head - item.worldPosition;
                    Vector3   normalized              = val.normalized;
                    SetPosition(capturedTargetTransform, item.worldPosition + normalized * 0.03f * scale);
                    SetRotation(capturedTargetTransform, Quaternion.LookRotation(-normalized, Vector3.up));
                    SetLocalScale(capturedTargetTransform, Vector3.one * (0.06f * scale / 100f));
                    float num2               = 1f - num / 4f;
                    Color capturedThemeColor = item.isEnabled ? Color.white : field;
                    capturedThemeColor.a = 0.9f * num2;
                    SetColor(item.panelImage, capturedThemeColor);
                }
                else
                {
                    SetActive(item.hostObject, false);
                }
            }
        }
    }

    public void Clear()
    {
        foreach (TapDotsHelper item in items)
        {
            SetActive(item.hostObject, false);
        }
    }

    private TapDotsHelper GetComponentResult()
    {
        GameObject val = CreateGameObject2("Tap", new Type[3]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
        });

        SetParent(GetTransform(val), GetTransform(hostObject), false);
        Canvas component = val.GetComponent<Canvas>();
        SetRenderMode(component, (RenderMode)2);
        SetSortingOrder(component, 4);
        SetSizeDelta((RectTransform)GetTransform(val), new Vector2(100f, 100f));
        Image val2 = CreateGameObject2("Dot", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), }).AddComponent<Image>();
        SetParent(GetTransform2(val2), GetTransform(val), false);
        SetSizeDelta((RectTransform)GetTransform2(val2), new Vector2(100f, 100f));
        SetSprite(val2, PracticeUiResources.sprite4);
        SetRaycastTarget(val2, false);

        return new TapDotsHelper
        {
                hostObject = val,
                panelImage = val2,
        };
    }

    public void Dispose()
    {
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }
    }

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static float GetTime() => Time.time;

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static void SetColor(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetSortingOrder(Canvas inputCanvas, int inputIndex) => inputCanvas.sortingOrder = inputIndex;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static void SetSprite(Image inputImage, Sprite inputSprite) => inputImage.sprite = inputSprite;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private sealed class TapDotsHelper
    {

        public float      elapsedTime;
        public GameObject hostObject;

        public bool isEnabled;

        public Image panelImage;

        public Vector3 worldPosition;
    }
}