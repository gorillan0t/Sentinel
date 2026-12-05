using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using Object = UnityEngine.Object;

internal static class CameraUiResources
{

    public const float elapsedTime = 48f;

    public const float elapsedTime2 = 56f;

    public static Sprite sprite;

    public static Sprite sprite2;

    public static Sprite sprite3;

    public static Sprite sprite4;

    public static Sprite sprite5;

    public static Sprite sprite6;

    public static Sprite sprite7;

    public static Sprite sprite8;

    public static Sprite sprite9;

    public static TMP_FontAsset tMP_FontAsset;

    public static TMP_FontAsset tMP_FontAsset2;

    public static TMP_FontAsset tMP_FontAsset3;

    public static Material material;

    private static readonly List<Object> items = new();

    private static bool isEnabled;

    public static void Clamp01()
    {
        if (!isEnabled)
        {
            isEnabled = true;
            sprite    = Add(Clamp014(128, 128, (inputValue, inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f)),     "fill"),    56f);
            sprite2   = Add(Clamp014(128, 128, (inputValue, inputValue2) => Clamp013(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 5f), "line"),    56f);
            sprite3   = Add(Clamp014(128, 128, (inputValue, inputValue2) => Clamp013(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 7f), "outline"), 56f);
            sprite4 = Add(Clamp014(176, 176, (inputValue, inputValue2) =>
                                             {
                                                 float num = GetAbs(inputValue, inputValue2, 88f, 88f, 32f, 32f, 24f);

                                                 return !(num <= 0f) ? Mathf.Exp((0f - num) * num / 501.75998f) : 1f;
                                             }, "glow"), 80f);

            sprite5 = Add2(Clamp014(128, 128, (inputValue, inputValue2) =>
                                              {
                                                  return Clamp012(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 60f);
                                              }, "dot"));

            sprite6 = Add2(Clamp014(128, 128, (inputValue, inputValue2) =>
                                              {
                                                  float num = Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) / 64f;

                                                  return Mathf.Max(0f, Mathf.Exp((0f - num) * num * 4.5f) - 0.012f);
                                              }, "blob"));

            sprite7 = Add2(Clamp014(128, 128, (inputValue, inputValue2) =>
                                              {
                                                  return Clamp013(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 61f, 6f);
                                              }, "circle"));

            sprite8 = Add(Clamp014(128, 128, (inputValue, inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f)) * Mathf.Clamp01(1f - (128f - inputValue2) / 40f), "toplight"), 56f);
            sprite9 = Add2(Clamp014(8,  64,  (inputValue, inputValue2) => inputValue2                                                        / 64f,                                            "grad"));
            TMP_FontAsset val = GetDefaultFontAsset();
            if (AreDifferent(val, null) && AreDifferent(GetMaterial(val), null))
            {
                tMP_FontAsset = tMP_FontAsset2 = val;
                Material val2                  = CreateMaterial(GetMaterial(val));
                SetName(val2, "Sentinel camera text");
                material = val2;
                SetValue14f(material);
                items.Add(material);
            }
            else
            {
                tMP_FontAsset  = Add3(new string[2] { "segoeui.ttf", "bahnschrift.ttf", }, "Segoe UI", true);
                tMP_FontAsset2 = Add3(new string[3] { "seguisb.ttf", "segoeuib.ttf", "bahnschrift.ttf", }, "Segoe UI Semibold", true) ?? tMP_FontAsset;
            }

            tMP_FontAsset3 = Add3(new string[2] { "SegoeIcons.ttf", "segmdl2.ttf", }, "Segoe Fluent Icons", false);
        }
    }

    public static void Clear()
    {
        foreach (Object item in items)
        {
            TMP_FontAsset val = (TMP_FontAsset)(item is TMP_FontAsset ? item : null);
            if (val != null)
            {
                if (GetAtlasTextures(val) != null)
                {
                    Texture2D[] array = GetAtlasTextures(val);
                    foreach (Texture2D capturedTexture in array)
                    {
                        if (AreDifferent(capturedTexture, null))
                        {
                            Destroy(capturedTexture);
                        }
                    }
                }

                if (AreDifferent(GetMaterial(val), null))
                {
                    Destroy(GetMaterial(val));
                }
            }

            if (AreDifferent(item, null))
            {
                Destroy(item);
            }
        }

        items.Clear();
        isEnabled     = false;
        sprite        = sprite2        = sprite3        = sprite4 = sprite5 = sprite6 = sprite7 = sprite8 = sprite9 = null;
        tMP_FontAsset = tMP_FontAsset2 = tMP_FontAsset3 = null;
        material      = null;
    }

    private static void SetValue14f(Material inputMaterial)
    {
        if (GetHasProperty(inputMaterial, "_FaceDilate"))
        {
            SetFloat(inputMaterial, "_FaceDilate", 0.14f);
        }

        if (GetHasProperty(inputMaterial, "_Sharpness"))
        {
            SetFloat(inputMaterial, "_Sharpness", 0.35f);
        }

        if (GetHasProperty(inputMaterial, "_OutlineWidth"))
        {
            SetFloat(inputMaterial, "_OutlineWidth",    0.12f);
            SetFloat(inputMaterial, "_OutlineSoftness", 0f);
            SetColor(inputMaterial, "_OutlineColor", new Color(0f, 0.02f, 0.05f, 0.9f));
            SetEnableKeyword(inputMaterial, "OUTLINE_ON");
        }

        UpdateShaderRatios(inputMaterial);
    }

    private static float Clamp012(float inputValue) => Mathf.Clamp01(0.5f - inputValue);

    private static float Clamp013(float inputValue, float inputValue2) => Mathf.Clamp01(0.5f - inputValue) * Mathf.Clamp01(inputValue + inputValue2 + 0.5f);

    private static float GetAbs(float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, float inputValue6, float inputValue7)
    {
        float num  = Mathf.Abs(inputValue  - inputValue3) - (inputValue5 - inputValue7);
        float num2 = Mathf.Abs(inputValue2 - inputValue4) - (inputValue6 - inputValue7);
        float num3 = Mathf.Max(num,  0f);
        float num4 = Mathf.Max(num2, 0f);

        return Mathf.Sqrt(num3 * num3 + num4 * num4) + Mathf.Min(Mathf.Max(num, num2), 0f) - inputValue7;
    }

    private static Texture2D Clamp014(int inputIndex, int inputIndex2, Func<float, float, float> inputFuncFloatFloatFloat, string inputText)
    {
        Texture2D val = CreateTexture2D(inputIndex, inputIndex2, (TextureFormat)4, true);
        SetName(val, BuildCameraUiResourcesText("Sentinel camera ", inputText));
        SetWrapMode(val, (TextureWrapMode)1);
        SetFilterMode(val, (FilterMode)2);
        Texture2D val2  = val;
        Color32[] array = new Color32[inputIndex * inputIndex2];
        for (int i = 0; i < inputIndex2; i++)
        {
            for (int j = 0; j < inputIndex; j++)
            {
                array[i * inputIndex + j] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)Mathf.RoundToInt(Mathf.Clamp01(inputFuncFloatFloatFloat(j + 0.5f, i + 0.5f)) * 255f));
            }
        }

        SetPixels32(val2, array);
        Apply(val2, true, true);
        items.Add(val2);

        return val2;
    }

    private static Sprite Add(Texture2D inputTexture2D, float inputValue)
    {
        Sprite val = Create(inputTexture2D, new Rect(0f, 0f, GetWidth(inputTexture2D), GetHeight(inputTexture2D)), new Vector2(0.5f, 0.5f), 100f, 0u, 0, new Vector4(inputValue, inputValue, inputValue, inputValue));
        items.Add(val);

        return val;
    }

    private static Sprite Add2(Texture2D inputTexture2D)
    {
        Sprite val = Create2(inputTexture2D, new Rect(0f, 0f, GetWidth(inputTexture2D), GetHeight(inputTexture2D)), new Vector2(0.5f, 0.5f), 100f, 0u, 0);
        items.Add(val);

        return val;
    }

    private static TMP_FontAsset Add3(string[] inputStringArray, string inputText, bool inputEnabled)
    {
        TMP_FontAsset val                 = null;
        string        capturedDisplayText = GetFolderPath(Environment.SpecialFolder.Fonts);
        foreach (string capturedDisplayText2 in inputStringArray)
        {
            string capturedDisplayText3 = Combine(capturedDisplayText, capturedDisplayText2);
            if (GetExists(capturedDisplayText3))
            {
                try
                {
                    val = CreateFontAsset(capturedDisplayText3, 0, 90, 9, (GlyphRenderMode)4165, 1024, 1024);
                }
                catch (Exception exception4)
                {
                    LogWarning(BuildCameraUiResourcesText2("Sentinel camera: font ", capturedDisplayText2, " could not load: ", GetMessage(exception4)));
                }

                if (AreDifferent(val, null))
                {
                    break;
                }
            }
        }

        if (AreEqual(val, null))
        {
            try
            {
                val = CreateFontAsset2(inputText, "Regular", 90);
            }
            catch (Exception exception5)
            {
                LogWarning(BuildCameraUiResourcesText2("Sentinel camera: font ", inputText, " could not load: ", GetMessage(exception5)));
            }
        }

        if (AreEqual(val, null))
        {
            return null;
        }

        SetName(val, BuildCameraUiResourcesText("Sentinel camera ", inputText));
        if (inputEnabled && AreDifferent(GetDefaultFontAsset(), null))
        {
            SetFallbackFontAssetTable(val, new List<TMP_FontAsset> { GetDefaultFontAsset(), });
        }

        items.Add(val);

        return val;
    }

    private static TMP_FontAsset GetDefaultFontAsset() => TMP_Settings.defaultFontAsset;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Material GetMaterial(TMP_Asset inputTMP_Asset) => inputTMP_Asset.material;

    private static Material CreateMaterial(Material inputMaterial) => new(inputMaterial);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static Texture2D[] GetAtlasTextures(TMP_FontAsset inputTMP_FontAsset) => inputTMP_FontAsset.atlasTextures;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static bool GetHasProperty(Material inputMaterial, string inputText) => inputMaterial.HasProperty(inputText);

    private static void SetFloat(Material inputMaterial, string inputText, float inputValue) => inputMaterial.SetFloat(inputText, inputValue);

    private static void SetColor(Material inputMaterial, string inputText, Color inputColor) => inputMaterial.SetColor(inputText, inputColor);

    private static void SetEnableKeyword(Material inputMaterial, string inputText) => inputMaterial.EnableKeyword(inputText);

    private static void UpdateShaderRatios(Material inputMaterial) => ShaderUtilities.UpdateShaderRatios(inputMaterial);

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static string BuildCameraUiResourcesText(string inputText, string inputText2) => inputText + inputText2;

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static void SetFilterMode(Texture inputTexture, FilterMode inputFilterMode) => inputTexture.filterMode = inputFilterMode;

    private static void SetPixels32(Texture2D inputTexture2D, Color32[] inputColor32Array) => inputTexture2D.SetPixels32(inputColor32Array);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled, bool inputEnabled2) => inputTexture2D.Apply(inputEnabled, inputEnabled2);

    private static int GetWidth(Texture inputTexture) => inputTexture.width;

    private static int GetHeight(Texture inputTexture) => inputTexture.height;

    private static Sprite Create(Texture2D inputTexture2D, Rect inputRect, Vector2 inputPosition, float inputValue, uint inputUint, SpriteMeshType inputSpriteMeshType, Vector4 inputVector4) => Sprite.Create(inputTexture2D, inputRect, inputPosition, inputValue, inputUint, inputSpriteMeshType, inputVector4);

    private static Sprite Create2(Texture2D inputTexture2D, Rect inputRect, Vector2 inputPosition, float inputValue, uint inputUint, SpriteMeshType inputSpriteMeshType) => Sprite.Create(inputTexture2D, inputRect, inputPosition, inputValue, inputUint, inputSpriteMeshType);

    private static string GetFolderPath(Environment.SpecialFolder inputSpecialFolder) => Environment.GetFolderPath(inputSpecialFolder);

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static TMP_FontAsset CreateFontAsset(string inputText, int inputIndex, int inputIndex2, int inputIndex3, GlyphRenderMode inputGlyphRenderMode, int inputIndex4, int inputIndex5) => TMP_FontAsset.CreateFontAsset(inputText, inputIndex, inputIndex2, inputIndex3, inputGlyphRenderMode, inputIndex4, inputIndex5);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildCameraUiResourcesText2(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static TMP_FontAsset CreateFontAsset2(string inputText, string inputText2, int inputIndex) => TMP_FontAsset.CreateFontAsset(inputText, inputText2, inputIndex);

    private static void SetFallbackFontAssetTable(TMP_FontAsset inputTMP_FontAsset, List<TMP_FontAsset> inputListTMP_FontAsset) => inputTMP_FontAsset.fallbackFontAssetTable = inputListTMP_FontAsset;

    public static class CameraUiResourcesHelper
    {
        public const string displayText = "\ue713";

        public const string displayText2 = "\ue7c8";

        public const string displayText3 = "\ue71a";

        public const string displayText4 = "\ue916";

        public const string displayText5 = "\ue765";

        public const string displayText6 = "\ue7fc";

        public const string displayText7 = "\ue7c9";

        public const string displayText8 = "\ue76b";

        public const string displayText9 = "\ue76c";

        public const string displayText10 = "\ue8b7";

        public const string displayText11 = "\ue738";

        public const string displayText12 = "\ue710";

        public const string displayText13 = "\ue805";

        public const string displayText14 = "\ue722";

        public const string displayText15 = "\ue714";

        public const string displayText16 = "\ue890";

        public const string displayText17 = "\ue9a6";

        public const string displayText18 = "\ue8d4";

        public const string displayText19 = "\ue77b";

        public const string displayText20 = "\ue72e";

        public const string displayText21 = "\ue895";

        public const string displayText22 = "\ue777";

        public const string displayText23 = "\ue8bb";

        public const string displayText24 = "\ue740";

        public const string displayText25 = "\ue8b9";

        public const string displayText26 = "\ue7e8";

        public const string displayText27 = "\ue9e9";

        public const string displayText28 = "\ue8ab";

        public const string displayText29 = "\ue790";

        public const string displayText30 = "\ue73f";

        public const string displayText31 = "\ue921";
    }

    [Serializable]
    private sealed class CameraUiResourcesCallbackState
    {
        public static readonly CameraUiResourcesCallbackState instance = new();

        public static Func<float, float, float> valueProvider;

        public static Func<float, float, float> valueProvider2;

        public static Func<float, float, float> valueProvider3;

        public static Func<float, float, float> valueProvider4;

        public static Func<float, float, float> valueProvider5;

        public static Func<float, float, float> valueProvider6;

        public static Func<float, float, float> valueProvider7;

        public static Func<float, float, float> valueProvider8;

        public static Func<float, float, float> valueProvider9;

        internal float ComputeCameraUiResourcesValue(float inputValue, float inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f));

        internal float ComputeCameraUiResourcesValue2(float inputValue, float inputValue2) => Clamp013(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 5f);

        internal float ComputeCameraUiResourcesValue3(float inputValue, float inputValue2) => Clamp013(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 7f);

        internal float ComputeCameraUiResourcesValue4(float inputValue, float inputValue2)
        {
            float num = GetAbs(inputValue, inputValue2, 88f, 88f, 32f, 32f, 24f);
            if (!(num <= 0f))
            {
                return Mathf.Exp((0f - num) * num / 501.75998f);
            }

            return 1f;
        }

        internal float ComputeCameraUiResourcesValue5(float inputValue, float inputValue2) => Clamp012(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 60f);

        internal float ComputeCameraUiResourcesValue6(float inputValue, float inputValue2)
        {
            float num = Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) / 64f;

            return Mathf.Max(0f, Mathf.Exp((0f - num) * num * 4.5f) - 0.012f);
        }

        internal float ComputeCameraUiResourcesValue7(float inputValue, float inputValue2) => Clamp013(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 61f, 6f);

        internal float Clamp01Result(float inputValue, float inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f)) * Mathf.Clamp01(1f - (128f - inputValue2) / 40f);

        internal float ComputeCameraUiResourcesValue8(float inputValue, float inputValue2) => inputValue2 / 64f;
    }
}