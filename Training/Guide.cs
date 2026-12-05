using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Training;

public sealed class Guide
{
    private const float elapsedTime = 1.4f;

    private const int selectedIndex = 8;

    private readonly GradientAlphaKey[] gradientAlphaKeyArray = new GradientAlphaKey[5];

    private readonly GradientColorKey[] gradientColorKeyArray = new GradientColorKey[2];

    private readonly GameObject hostObject;

    private readonly List<LineRenderer> items = new();

    private readonly List<LineRenderer> items2 = new();

    private readonly List<Gradient> items3 = new();

    private readonly List<Gradient> items4 = new();

    private readonly Material material;

    private readonly Material material2;

    private readonly Texture2D texture;

    private readonly Texture2D texture2;

    private readonly Vector3[] vector3Array = new Vector3[2];

    private int selectedIndex2;

    public Guide()
    {
        hostObject = CreateGameObject("Training guide line");
        SetDontDestroyOnLoad(hostObject);
        texture  = Clamp01();
        material = PracticeUiResources.Add2(Color.white);
        SetName(material, "Training guide arrows");
        SetMainTexture(material, texture);
        texture2  = GetAbs();
        material2 = PracticeUiResources.Add2(Color.white, 2999);
        SetName(material2, "Training guide glow");
        SetMainTexture(material2, texture2);
    }

    public void Begin() => selectedIndex2 = 0;

    public void FromYou(Vector3 head, Vector3 to, float radius, float scale, float bright = 1f)
    {
        Vector3 val = to - head;
        val.y = 0f;
        Vector3 val2 = to - head;
        if (!(val2.magnitude < radius + 1.2f * scale))
        {
            Vector3 val3 = head - Vector3.up * 0.45f * scale + (val.sqrMagnitude > 0.0001f ? val.normalized : Vector3.zero) * 0.5f * scale;
            val2 = to - val3;
            Vector3 normalized = val2.normalized;
            LerpState(val3, to - normalized * (radius + 0.08f * scale), bright, 0.14f * scale);
        }
    }

    public void Onwards(Vector3 from, Vector3 to, float radius, float scale, float bright = 0.35f)
    {
        Vector3 val = to - from;
        if (val.magnitude >= 2f * radius + 0.4f * scale)
        {
            Vector3 normalized = val.normalized;
            LerpState(from + normalized * (radius + 0.1f * scale), to - normalized * (radius + 0.1f * scale), bright, 0.09f * scale);
        }
    }

    private void LerpState(Vector3 inputPosition, Vector3 inputPosition2, float inputValue, float inputValue2)
    {
        float num = Vector3.Distance(inputPosition, inputPosition2);
        if (!(num < 0.3f) && selectedIndex2 < 8)
        {
            Vector3      val                   = (inputPosition2 - inputPosition) / num;
            LineRenderer capturedLineRenderer  = AddResult(selectedIndex2);
            Gradient     val2                  = items4[selectedIndex2];
            LineRenderer capturedLineRenderer2 = items2[selectedIndex2];
            Gradient     val3                  = items3[selectedIndex2];
            selectedIndex2++;
            float num2 = 1f - Mathf.Repeat(GetTime() * 1.4f, 1f);
            vector3Array[0] = inputPosition - val * num2;
            vector3Array[1] = inputPosition2;
            SetPositionCount(capturedLineRenderer, 2);
            SetPositions(capturedLineRenderer, vector3Array);
            SetWidthMultiplier(capturedLineRenderer, inputValue2);
            float num3                 = num2 + num;
            float capturedElapsedTime  = num2 / num3;
            float num4                 = Mathf.Min(0.98f, (num2 + Mathf.Min(0.8f, num * 0.3f)) / num3);
            float capturedElapsedTime2 = Mathf.Max(num4 + 0.01f, 1f - Mathf.Min(0.6f, num * 0.15f) / num3);
            Color field                = PracticeTheme.themeColor;
            gradientColorKeyArray[0] = new GradientColorKey(Color.Lerp(field, Color.white, 0.55f), 0f);
            gradientColorKeyArray[1] = new GradientColorKey(Color.Lerp(field, Color.white, 0.3f),  1f);
            UpdateGuideState(capturedElapsedTime, num4, capturedElapsedTime2, inputValue);
            SetKeys(val2, gradientColorKeyArray, gradientAlphaKeyArray);
            SetColorGradient(capturedLineRenderer, val2);
            if (!GetEnabled(capturedLineRenderer))
            {
                SetEnabled(capturedLineRenderer, true);
            }

            SetPositionCount(capturedLineRenderer2, 2);
            SetPositions(capturedLineRenderer2, vector3Array);
            SetWidthMultiplier(capturedLineRenderer2, inputValue2 * 3f);
            gradientColorKeyArray[0] = new GradientColorKey(field, 0f);
            gradientColorKeyArray[1] = new GradientColorKey(field, 1f);
            UpdateGuideState(capturedElapsedTime, num4, capturedElapsedTime2, inputValue * 0.3f);
            SetKeys(val3, gradientColorKeyArray, gradientAlphaKeyArray);
            SetColorGradient(capturedLineRenderer2, val3);
            if (!GetEnabled(capturedLineRenderer2))
            {
                SetEnabled(capturedLineRenderer2, true);
            }
        }
    }

    private void UpdateGuideState(float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        gradientAlphaKeyArray[0] = new GradientAlphaKey(0f,                  0f);
        gradientAlphaKeyArray[1] = new GradientAlphaKey(0f,                  inputValue);
        gradientAlphaKeyArray[2] = new GradientAlphaKey(inputValue4,         inputValue2);
        gradientAlphaKeyArray[3] = new GradientAlphaKey(inputValue4,         Mathf.Min(0.995f, inputValue3));
        gradientAlphaKeyArray[4] = new GradientAlphaKey(inputValue4 * 0.25f, 1f);
    }

    public void End()
    {
        for (int i = selectedIndex2; i < items.Count; i++)
        {
            if (GetEnabled(items[i]))
            {
                SetEnabled(items[i], false);
            }

            if (GetEnabled(items2[i]))
            {
                SetEnabled(items2[i], false);
            }
        }
    }

    public void HideAll()
    {
        selectedIndex2 = 0;
        End();
    }

    private LineRenderer AddResult(int inputIndex)
    {
        while (items.Count <= inputIndex)
        {
            items2.Add(AddComponentResult("Guide glow", material2, 0));
            items3.Add(CreateGradient());
            items.Add(AddComponentResult("Guide line", material, (LineTextureMode)1));
            items4.Add(CreateGradient());
        }

        return items[inputIndex];
    }

    private LineRenderer AddComponentResult(string inputText, Material inputMaterial, LineTextureMode inputLineTextureMode)
    {
        GameObject val = CreateGameObject(inputText);
        SetParent(GetTransform(val), GetTransform(hostObject), false);
        LineRenderer val2 = val.AddComponent<LineRenderer>();
        SetUseWorldSpace(val2, true);
        SetTextureMode(val2, inputLineTextureMode);
        SetNumCapVertices(val2, 0);
        SetShadowCastingMode(val2, 0);
        SetReceiveShadows(val2, false);
        SetSharedMaterial(val2, inputMaterial);
        SetEnabled(val2, false);

        return val2;
    }

    private static Texture2D GetAbs()
    {
        Texture2D val = CreateTexture2D(4, 32, (TextureFormat)4, false);
        SetName(val, "Training guide glow");
        SetWrapMode(val, (TextureWrapMode)1);
        Texture2D val2  = val;
        Color32[] array = new Color32[128];
        for (int i = 0; i < 32; i++)
        {
            float num = Mathf.Abs((i + 0.5f) / 32f - 0.5f) * 2f;
            byte  b   = (byte)Mathf.RoundToInt(Mathf.Exp((0f - num) * num * 4.5f) * (1f - num) * 255f);
            for (int j = 0; j < 4; j++)
            {
                array[i * 4 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, b);
            }
        }

        SetPixels32(val2, array);
        Apply(val2, false);

        return val2;
    }

    private static Texture2D Clamp01()
    {
        Texture2D val = CreateTexture2D(64, 32, (TextureFormat)4, true);
        SetName(val, "Training guide arrows");
        SetWrapModeU(val, 0);
        SetWrapModeV(val, (TextureWrapMode)1);
        Texture2D val2  = val;
        Color32[] array = new Color32[2048];
        for (int i = 0; i < 32; i++)
        {
            for (int j = 0; j < 64; j++)
            {
                float num  = (j + 0.5f)                         / 64f;
                float num2 = Mathf.Abs((i + 0.5f) / 32f - 0.5f) * 2f;
                float num3 = 0.64f - 0.3f * num2;
                float num4 = Mathf.Clamp01((0.11f - Mathf.Abs(num - num3)) / 0.035f) * Mathf.Clamp01((0.96f - num2) / 0.1f);
                num4              = Mathf.Max(num4, 0.7f * Mathf.Clamp01((0.14f - num2)                                  / 0.06f));
                array[i * 64 + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)Mathf.RoundToInt(num4 * 255f));
            }
        }

        SetPixels32(val2, array);
        Apply(val2, true);

        return val2;
    }

    public void Dispose()
    {
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }

        if (AreDifferent(texture, null))
        {
            Destroy(texture);
        }

        if (AreDifferent(texture2, null))
        {
            Destroy(texture2);
        }
    }

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static void SetMainTexture(Material inputMaterial, Texture inputTexture) => inputMaterial.mainTexture = inputTexture;

    private static float GetTime() => Time.time;

    private static void SetPositionCount(LineRenderer inputLineRenderer, int inputIndex) => inputLineRenderer.positionCount = inputIndex;

    private static void SetPositions(LineRenderer inputLineRenderer, Vector3[] inputVector3Array) => inputLineRenderer.SetPositions(inputVector3Array);

    private static void SetWidthMultiplier(LineRenderer inputLineRenderer, float inputValue) => inputLineRenderer.widthMultiplier = inputValue;

    private static void SetKeys(Gradient inputGradient, GradientColorKey[] inputGradientColorKeyArray, GradientAlphaKey[] inputGradientAlphaKeyArray) => inputGradient.SetKeys(inputGradientColorKeyArray, inputGradientAlphaKeyArray);

    private static void SetColorGradient(LineRenderer inputLineRenderer, Gradient inputGradient) => inputLineRenderer.colorGradient = inputGradient;

    private static bool GetEnabled(Renderer inputRenderer) => inputRenderer.enabled;

    private static void SetEnabled(Renderer inputRenderer, bool inputEnabled) => inputRenderer.enabled = inputEnabled;

    private static Gradient CreateGradient() => new();

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static void SetParent(Transform inputTransform, Transform inputTransform2, bool inputEnabled) => inputTransform.SetParent(inputTransform2, inputEnabled);

    private static void SetUseWorldSpace(LineRenderer inputLineRenderer, bool inputEnabled) => inputLineRenderer.useWorldSpace = inputEnabled;

    private static void SetTextureMode(LineRenderer inputLineRenderer, LineTextureMode inputLineTextureMode) => inputLineRenderer.textureMode = inputLineTextureMode;

    private static void SetNumCapVertices(LineRenderer inputLineRenderer, int inputIndex) => inputLineRenderer.numCapVertices = inputIndex;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static void SetReceiveShadows(Renderer inputRenderer, bool inputEnabled) => inputRenderer.receiveShadows = inputEnabled;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static void SetPixels32(Texture2D inputTexture2D, Color32[] inputColor32Array) => inputTexture2D.SetPixels32(inputColor32Array);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled) => inputTexture2D.Apply(inputEnabled);

    private static void SetWrapModeU(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapModeU = inputTextureWrapMode;

    private static void SetWrapModeV(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapModeV = inputTextureWrapMode;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);
}