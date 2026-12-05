using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Training;

public sealed class Markers
{

    public const int Waiting = 0;

    public const int Next = 1;

    public const int Done = 2;

    private readonly GameObject hostObject;

    private readonly List<MarkersHelper> items = new();

    private int selectedIndex;

    public Markers()
    {
        hostObject = CreateGameObject("Training rings");
        SetDontDestroyOnLoad(hostObject);
    }

    public void Begin() => selectedIndex = 0;

    public void Add(Vector3 at, float radius, string label, int state, Vector3 head, float? upright = null)
    {
        if (selectedIndex >= items.Count)
        {
            items.Add(GetComponentResult());
        }

        MarkersHelper @class = items[selectedIndex++];
        if (!GetActiveSelf(@class.hostObject))
        {
            SetActive(@class.hostObject, true);
        }

        Color field = PracticeTheme.themeColor;
        int   num;
        if (!upright.HasValue)
        {
            Vector3 val = head - at;
            num = val.sqrMagnitude <= radius * radius ? 1 : 0;
        }
        else
        {
            num = 0;
        }

        bool  flag = (byte)num != 0;
        float num2 = state != 1 || flag ? 1f : 1f + 0.06f * Mathf.Sin(GetTime() * 5f);
        Color capturedThemeColor = state switch
                                   {
                                           2     => new Color(1f,      1f,      1f,      0.18f),
                                           1     => new Color(field.r, field.g, field.b, 0.95f),
                                           var _ => new Color(1f,      1f,      1f,      0.6f),
                                   };

        if (flag)
        {
            capturedThemeColor.a *= 0.3f;
        }

        SetColor(@class.material, capturedThemeColor);
        SetPosition(GetTransform(@class.hostObject), at);
        if (upright.HasValue)
        {
            SetLocalPosition(@class.targetTransform, Vector3.zero);
            SetLocalRotation(@class.targetTransform, Quaternion.Euler(0f, upright.Value, 0f) * Quaternion.Euler(90f, 0f, 0f));
            SetLocalPosition(@class.targetTransform2, Vector3.up                             * (radius + 0.3f));
        }
        else
        {
            SetLocalPosition(@class.targetTransform, Vector3.down * 0.3f);
            SetLocalRotation(@class.targetTransform, Quaternion.identity);
            SetLocalPosition(@class.targetTransform2, Vector3.up * 0.9f);
        }

        SetLocalScale(@class.targetTransform, new Vector3(radius * num2, 1f, radius * num2));
        Vector3 val2 = GetPosition(@class.targetTransform2) - head;
        if (val2.sqrMagnitude > 0.0001f)
        {
            SetRotation(@class.targetTransform2, Quaternion.LookRotation(val2, Vector3.up));
        }

        label = GetToUpperInvariant(label ?? "");
        if (AreDifferent(GetText(@class.labelText), label))
        {
            SetText(@class.labelText, label);
        }

        SetColor2(@class.labelText, state switch
                                    {
                                            1     => field,
                                            2     => new Color(1f, 1f, 1f, 0.35f),
                                            var _ => Color.white,
                                    });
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

    private MarkersHelper GetComponentResult()
    {
        MarkersHelper @class = new()
        {
                hostObject = CreateGameObject("Ring"),
        };

        SetParent(GetTransform(@class.hostObject), GetTransform(hostObject), false);
        @class.material        = PracticeUiResources.Add2(Color.white);
        @class.targetTransform = AddComponent(GetTransform(@class.hostObject), "Ring", PracticeUiResources.mesh, @class.material);
        GameObject val = CreateGameObject2("Name", new Type[3]
        {
                GetTypeFromHandle(typeof(RectTransform).TypeHandle),
                GetTypeFromHandle(typeof(Canvas).TypeHandle),
                GetTypeFromHandle(typeof(CanvasScaler).TypeHandle),
        });

        SetParent(GetTransform(val), GetTransform(@class.hostObject), false);
        SetRenderMode(val.GetComponent<Canvas>(), (RenderMode)2);
        SetDynamicPixelsPerUnit(val.GetComponent<CanvasScaler>(), 4f);
        RectTransform val2 = (RectTransform)GetTransform(val);
        SetSizeDelta(val2, new Vector2(600f, 120f));
        SetLocalScale(val2, Vector3.one * 0.0028f);
        @class.targetTransform2 = val2;
        GameObject val3 = CreateGameObject2("Text", new Type[1] { GetTypeFromHandle(typeof(RectTransform).TypeHandle), });
        SetParent(GetTransform(val3), val2, false);
        RectTransform val4 = (RectTransform)GetTransform(val3);
        SetAnchorMin(val4, Vector2.zero);
        SetAnchorMax(val4, Vector2.one);
        Vector2 zero;
        SetOffsetMax(val4, zero = Vector2.zero);
        SetOffsetMin(val4, zero);
        TextMeshProUGUI val5 = val3.AddComponent<TextMeshProUGUI>();
        PracticeUiResources.UpdatePracticeUiResourcesState(val5, true);
        SetFontSize(val5, 72f);
        SetAlignment(val5, (TextAlignmentOptions)514);
        SetTextWrappingMode(val5, 0);
        SetOverflowMode(val5, 0);
        SetRaycastTarget(val5, false);
        SetRichText(val5, false);
        @class.labelText = val5;

        return @class;
    }

    private static Transform AddComponent(Transform inputTransform, string inputText, Mesh inputMesh, Material inputMaterial)
    {
        GameObject val = CreateGameObject(inputText);
        SetParent(GetTransform(val), inputTransform, false);
        SetSharedMesh(val.AddComponent<MeshFilter>(), inputMesh);
        MeshRenderer capturedMeshRenderer = val.AddComponent<MeshRenderer>();
        SetSharedMaterial(capturedMeshRenderer, inputMaterial);
        SetShadowCastingMode(capturedMeshRenderer, 0);
        SetReceiveShadows(capturedMeshRenderer, false);

        return GetTransform(val);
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

    private static float GetTime() => Time.time;

    private static void SetColor(Material inputMaterial, Color inputColor) => inputMaterial.color = inputColor;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static void SetRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.rotation = inputRotation;

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static string GetText(TMP_Text inputTMP_Text) => inputTMP_Text.text;

    private static bool AreDifferent(string inputText, string inputText2) => inputText != inputText2;

    private static void SetText(TMP_Text inputTMP_Text, string inputText) => inputTMP_Text.text = inputText;

    private static void SetColor2(Graphic inputGraphic, Color inputColor) => inputGraphic.color = inputColor;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static GameObject CreateGameObject2(string inputText, Type[] inputTypeArray) => new(inputText, inputTypeArray);

    private static void SetRenderMode(Canvas inputCanvas, RenderMode inputRenderMode) => inputCanvas.renderMode = inputRenderMode;

    private static void SetDynamicPixelsPerUnit(CanvasScaler inputCanvasScaler, float inputValue) => inputCanvasScaler.dynamicPixelsPerUnit = inputValue;

    private static void SetSizeDelta(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.sizeDelta = inputPosition;

    private static void SetAnchorMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMin = inputPosition;

    private static void SetAnchorMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.anchorMax = inputPosition;

    private static void SetOffsetMax(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.offsetMax = inputPosition;

    private static void SetOffsetMin(RectTransform inputRectTransform, Vector2 inputPosition) => inputRectTransform.offsetMin = inputPosition;

    private static void SetFontSize(TMP_Text inputTMP_Text, float inputValue) => inputTMP_Text.fontSize = inputValue;

    private static void SetAlignment(TMP_Text inputTMP_Text, TextAlignmentOptions inputTextAlignmentOptions) => inputTMP_Text.alignment = inputTextAlignmentOptions;

    private static void SetTextWrappingMode(TMP_Text inputTMP_Text, TextWrappingModes inputTextWrappingModes) => inputTMP_Text.textWrappingMode = inputTextWrappingModes;

    private static void SetOverflowMode(TMP_Text inputTMP_Text, TextOverflowModes inputTextOverflowModes) => inputTMP_Text.overflowMode = inputTextOverflowModes;

    private static void SetRaycastTarget(Graphic inputGraphic, bool inputEnabled) => inputGraphic.raycastTarget = inputEnabled;

    private static void SetRichText(TMP_Text inputTMP_Text, bool inputEnabled) => inputTMP_Text.richText = inputEnabled;

    private static void SetSharedMesh(MeshFilter inputMeshFilter, Mesh inputMesh) => inputMeshFilter.sharedMesh = inputMesh;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static void SetReceiveShadows(Renderer inputRenderer, bool inputEnabled) => inputRenderer.receiveShadows = inputEnabled;

    private static bool AreDifferent2(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private sealed class MarkersHelper
    {
        public GameObject hostObject;

        public TMP_Text labelText;

        public Material material;

        public Transform targetTransform;

        public Transform targetTransform2;
    }
}