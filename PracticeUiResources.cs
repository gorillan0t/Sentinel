using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using Object = UnityEngine.Object;

internal static class PracticeUiResources
{

    public const float elapsedTime = 48f;

    public const float elapsedTime2 = 30f;

    public const float elapsedTime3 = 24f;

    public static Sprite sprite;

    public static Sprite sprite2;

    public static Sprite sprite3;

    public static Sprite sprite4;

    public static Sprite sprite5;

    public static Sprite sprite6;

    public static Sprite sprite7;

    public static Sprite sprite8;

    public static Sprite sprite9;

    public static Sprite sprite10;

    public static Sprite sprite11;

    public static Sprite sprite12;

    public static Sprite sprite13;

    public static TMP_FontAsset tMP_FontAsset;

    public static TMP_FontAsset tMP_FontAsset2;

    public static TMP_FontAsset tMP_FontAsset3;

    public static Material material;

    public static Mesh mesh;

    public static Mesh mesh2;

    private static Shader shader;

    private static Texture2D texture;

    private static bool isEnabled;

    private static readonly List<Object> items = new();

    private static bool isEnabled2;

    public static Texture2D CurrentTexture2D
    {
        get
        {
            if (isEnabled)
            {
                return texture;
            }

            isEnabled = true;
            try
            {
                Stream stream = GetManifestResourceStream(GetExecutingAssembly(), "Training.logo.png");
                try
                {
                    if (stream == null)
                    {
                        return null;
                    }

                    byte[] array = new byte[GetLength(stream)];
                    int    num;
                    for (int i = 0; i < array.Length; i += num)
                    {
                        num = Read(stream, array, i, array.Length - i);
                        if (num <= 0)
                        {
                            break;
                        }
                    }

                    Texture2D val = CreateTexture2D(2, 2, (TextureFormat)4, false);
                    SetName(val, "Training logo");
                    texture = val;
                    LoadImage(texture, array);
                    items.Add(texture);
                }
                finally
                {
                    if (stream != null)
                    {
                        Dispose(stream);
                    }
                }
            }
            catch (Exception exception)
            {
                LogWarning(BuildPracticeUiResourcesText("Training: logo could not load: ", GetMessage(exception)));
            }

            return texture;
        }
    }

    public static void Add()
    {
        if (!isEnabled2)
        {
            isEnabled2 = true;
            sprite     = Add3(Clamp013(128, 128, (inputValue, inputValue2) => Clamp01(GetAbs(inputValue,  inputValue2, 64f, 64f, 63f, 63f, 48f)),     "fill"),    56f);
            sprite2    = Add3(Clamp013(128, 128, (inputValue, inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 5f), "line"),    56f);
            sprite3    = Add3(Clamp013(128, 128, (inputValue, inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 7f), "outline"), 56f);
            sprite4 = Add4(Clamp013(128, 128, (inputValue, inputValue2) =>
                                              {
                                                  return Clamp01(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 60f);
                                              }, "dot"));

            sprite5 = Add4(Clamp013(128, 128, (inputValue, inputValue2) =>
                                              {
                                                  return Clamp012(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 61f, 6f);
                                              }, "circle"));

            sprite6  = Add3(Clamp013(128,                          128, (inputValue, inputValue2) => Clamp01(GetAbs2(inputValue,  inputValue2, 30f, true)),                     "facet"),      44f);
            sprite7  = Add3(Clamp013(128,                          128, (inputValue, inputValue2) => Clamp012(GetAbs2(inputValue, inputValue2, 30f, true), 5f),                 "facet line"), 44f);
            sprite8  = Add3(Clamp013(128,                          128, (inputValue, inputValue2) => Clamp012(GetAbs2(inputValue, inputValue2, 30f, true), 2.5f),               "facet thin"), 44f);
            sprite9  = Add3(Clamp013(128,                          128, (inputValue, inputValue2) => Clamp01(GetAbs2(inputValue,  inputValue2, 24f, false)),                    "notch"),      40f);
            sprite10 = Add3(Clamp013(128,                          128, (inputValue, inputValue2) => Clamp012(GetAbs2(inputValue, inputValue2, 24f, false), 5f),                "notch line"), 40f);
            sprite11 = ComputePracticeUiResourcesValue(Clamp013(8, 12,  (inputValue, inputValue2) => !(inputValue2 < 2f) ? 0f : 1f,                                             "scan"));
            sprite12 = Add4(Clamp013(8,                            64,  (inputValue, inputValue2) => Mathf.Exp((0f - (inputValue2 - 32f) / 11f) * ((inputValue2 - 32f) / 11f)), "sweep"));
            sprite13 = Add4(Clamp013(128, 128, (inputValue, inputValue2) =>
                                               {
                                                   float num = Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) / 64f;

                                                   return Mathf.Max(0f, Mathf.Exp((0f - num) * num * 4.5f) - 0.012f);
                                               }, "soft"));

            TMP_FontAsset val = GetDefaultFontAsset();
            if (AreDifferent(val, null) && AreDifferent(GetMaterial(val), null))
            {
                tMP_FontAsset = tMP_FontAsset2 = val;
                Material val2                  = CreateMaterial(GetMaterial(val));
                SetName(val2, "Training text");
                material = val2;
                SetValue14f(material);
                items.Add(material);
            }
            else
            {
                tMP_FontAsset  = Add7(new string[2] { "segoeui.ttf", "bahnschrift.ttf", }, "Segoe UI", true);
                tMP_FontAsset2 = Add7(new string[3] { "seguisb.ttf", "segoeuib.ttf", "bahnschrift.ttf", }, "Segoe UI Semibold", true) ?? tMP_FontAsset;
            }

            tMP_FontAsset3 = Add7(new string[2] { "SegoeIcons.ttf", "segmdl2.ttf", }, "Segoe Fluent Icons", false);
            mesh           = Add5(1f, 0.035f, 64, 10);
            mesh2          = ComputePracticeUiResourcesValue2();
        }
    }

    public static void UpdatePracticeUiResourcesState(TMP_Text inputTMP_Text, bool inputEnabled)
    {
        TMP_FontAsset val = inputEnabled ? tMP_FontAsset2 : tMP_FontAsset;
        if (AreDifferent(val, null))
        {
            SetFont(inputTMP_Text, val);
        }

        if (AreDifferent(val, null) && AreEqual(val, tMP_FontAsset) && AreDifferent(material, null))
        {
            SetFontSharedMaterial(inputTMP_Text, material);
        }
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

    public static Material Add2(Color inputColor, int inputIndex = 3000)
    {
        if (AreEqual(shader, null))
        {
            shader = GetShader(GetDefaultCanvasMaterial());
        }

        Material val = CreateMaterial2(shader);
        SetName(val, "Training flat");
        SetColor2(val, inputColor);
        SetRenderQueue(val, inputIndex);
        Material val2 = val;
        items.Add(val2);

        return val2;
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
        isEnabled2    = false;
        sprite        = sprite2        = sprite3        = sprite4 = sprite5 = sprite6 = sprite7 = sprite8 = sprite9 = sprite10 = sprite11 = sprite12 = sprite13 = null;
        tMP_FontAsset = tMP_FontAsset2 = tMP_FontAsset3 = null;
        material      = null;
        mesh          = mesh2 = null;
        texture       = null;
        isEnabled     = false;
    }

    private static float Clamp01(float inputValue) => Mathf.Clamp01(0.5f - inputValue);

    private static float Clamp012(float inputValue, float inputValue2) => Mathf.Clamp01(0.5f - inputValue) * Mathf.Clamp01(inputValue + inputValue2 + 0.5f);

    private static float GetAbs(float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, float inputValue6, float inputValue7)
    {
        float num  = Mathf.Abs(inputValue  - inputValue3) - (inputValue5 - inputValue7);
        float num2 = Mathf.Abs(inputValue2 - inputValue4) - (inputValue6 - inputValue7);
        float num3 = Mathf.Max(num,  0f);
        float num4 = Mathf.Max(num2, 0f);

        return Mathf.Sqrt(num3 * num3 + num4 * num4) + Mathf.Min(Mathf.Max(num, num2), 0f) - inputValue7;
    }

    private static float GetAbs2(float inputValue, float inputValue2, float inputValue3, bool inputEnabled)
    {
        float num  = Mathf.Abs(inputValue  - 64f);
        float num2 = Mathf.Abs(inputValue2 - 64f);
        float num3 = Mathf.Max(num         - 63f, num2 - 63f);
        if (inputEnabled || inputValue < 64f && inputValue2 > 64f || inputValue > 64f && inputValue2 < 64f)
        {
            num3 = Mathf.Max(num3, (num + num2 - (126f - inputValue3)) * 0.7071f);
        }

        return num3;
    }

    public static float GetMax(Sprite inputSprite, float inputValue) => (AreEqual(inputSprite, sprite9) || AreEqual(inputSprite, sprite10) ? 24f : 30f) / Mathf.Max(1f, inputValue);

    private static Texture2D Clamp013(int inputIndex, int inputIndex2, Func<float, float, float> inputFuncFloatFloatFloat, string inputText)
    {
        Texture2D val = CreateTexture2D(inputIndex, inputIndex2, (TextureFormat)4, true);
        SetName(val, BuildPracticeUiResourcesText("Training ", inputText));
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

    private static Sprite ComputePracticeUiResourcesValue(Texture2D inputTexture2D)
    {
        SetWrapMode(inputTexture2D, 0);

        return Add4(inputTexture2D);
    }

    private static Sprite Add3(Texture2D inputTexture2D, float inputValue)
    {
        Sprite val = Create(inputTexture2D, new Rect(0f, 0f, GetWidth(inputTexture2D), GetHeight(inputTexture2D)), new Vector2(0.5f, 0.5f), 100f, 0u, 0, new Vector4(inputValue, inputValue, inputValue, inputValue));
        items.Add(val);

        return val;
    }

    private static Sprite Add4(Texture2D inputTexture2D)
    {
        Sprite val = Create2(inputTexture2D, new Rect(0f, 0f, GetWidth(inputTexture2D), GetHeight(inputTexture2D)), new Vector2(0.5f, 0.5f), 100f, 0u, 0);
        items.Add(val);

        return val;
    }

    private static Mesh Add5(float inputValue, float inputValue2, int inputIndex, int inputIndex2)
    {
        List<Vector3> list  = new();
        List<int>     list2 = new();
        for (int i = 0; i <= inputIndex; i++)
        {
            float   num = i * MathF.PI * 2f                               / inputIndex;
            Vector3 val = new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num)) * inputValue;
            for (int j = 0; j <= inputIndex2; j++)
            {
                float num2 = j                                                                   * MathF.PI * 2f / inputIndex2;
                list.Add(val + (val.normalized * Mathf.Cos(num2) + Vector3.up * Mathf.Sin(num2)) * inputValue2);
            }
        }

        for (int k = 0; k < inputIndex; k++)
        {
            for (int l = 0; l < inputIndex2; l++)
            {
                int num3 = k * (inputIndex2 + 1) + l;
                int num4 = num3                  + inputIndex2 + 1;
                list2.AddRange(new int[6]
                {
                        num3,
                        num4,
                        num3 + 1,
                        num3 + 1,
                        num4,
                        num4 + 1,
                });
            }
        }

        return Add6(list, list2, "Training ring");
    }

    private static Mesh ComputePracticeUiResourcesValue2()
    {
        List<Vector3> capturedItems = new()
        {
                new Vector3(-1f, 0f, -1f),
                new Vector3(1f,  0f, -1f),
                new Vector3(1f,  0f, 1f),
                new Vector3(-1f, 0f, 1f),
        };

        List<int> capturedItems2 = new()
        {
                0, 2, 1, 0, 3, 2, 0, 1, 2, 0,
                2, 3,
        };

        return Add6(capturedItems, capturedItems2, "Training plane");
    }

    private static Mesh Add6(List<Vector3> inputListVector3, List<int> inputListInt, string inputText)
    {
        Mesh val = CreateMesh();
        SetName(val, inputText);
        Mesh val2 = val;
        SetVertices(val2, inputListVector3);
        Color32[] array = new Color32[inputListVector3.Count];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
        }

        SetColors32(val2, array);
        SetTriangles(val2, inputListInt, 0);
        SetRecalculateNormals(val2);
        SetRecalculateBounds(val2);
        items.Add(val2);

        return val2;
    }

    private static TMP_FontAsset Add7(string[] inputStringArray, string inputText, bool inputEnabled)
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
                    LogWarning(BuildPracticeUiResourcesText2("Training: font ", capturedDisplayText2, " could not load: ", GetMessage(exception4)));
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
                LogWarning(BuildPracticeUiResourcesText2("Training: font ", inputText, " could not load: ", GetMessage(exception5)));
            }
        }

        if (AreEqual(val, null))
        {
            return null;
        }

        SetName(val, BuildPracticeUiResourcesText("Training ", inputText));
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

    private static void SetFont(TMP_Text inputTMP_Text, TMP_FontAsset inputTMP_FontAsset) => inputTMP_Text.font = inputTMP_FontAsset;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static void SetFontSharedMaterial(TMP_Text inputTMP_Text, Material inputMaterial) => inputTMP_Text.fontSharedMaterial = inputMaterial;

    private static bool GetHasProperty(Material inputMaterial, string inputText) => inputMaterial.HasProperty(inputText);

    private static void SetFloat(Material inputMaterial, string inputText, float inputValue) => inputMaterial.SetFloat(inputText, inputValue);

    private static void SetColor(Material inputMaterial, string inputText, Color inputColor) => inputMaterial.SetColor(inputText, inputColor);

    private static void SetEnableKeyword(Material inputMaterial, string inputText) => inputMaterial.EnableKeyword(inputText);

    private static void UpdateShaderRatios(Material inputMaterial) => ShaderUtilities.UpdateShaderRatios(inputMaterial);

    private static Assembly GetExecutingAssembly() => Assembly.GetExecutingAssembly();

    private static Stream GetManifestResourceStream(Assembly inputAssembly, string inputText) => inputAssembly.GetManifestResourceStream(inputText);

    private static long GetLength(Stream inputStream) => inputStream.Length;

    private static int Read(Stream inputStream, byte[] inputByteArray, int inputIndex, int inputIndex2) => inputStream.Read(inputByteArray, inputIndex, inputIndex2);

    private static Texture2D CreateTexture2D(int inputIndex, int inputIndex2, TextureFormat inputTextureFormat, bool inputEnabled) => new(inputIndex, inputIndex2, inputTextureFormat, inputEnabled);

    private static bool LoadImage(Texture2D inputTexture2D, byte[] inputByteArray) => inputTexture2D.LoadImage(inputByteArray);

    private static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildPracticeUiResourcesText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static Material GetDefaultCanvasMaterial() => Canvas.GetDefaultCanvasMaterial();

    private static Shader GetShader(Material inputMaterial) => inputMaterial.shader;

    private static Material CreateMaterial2(Shader inputShader) => new(inputShader);

    private static void SetColor2(Material inputMaterial, Color inputColor) => inputMaterial.color = inputColor;

    private static void SetRenderQueue(Material inputMaterial, int inputIndex) => inputMaterial.renderQueue = inputIndex;

    private static Texture2D[] GetAtlasTextures(TMP_FontAsset inputTMP_FontAsset) => inputTMP_FontAsset.atlasTextures;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static void SetWrapMode(Texture inputTexture, TextureWrapMode inputTextureWrapMode) => inputTexture.wrapMode = inputTextureWrapMode;

    private static void SetFilterMode(Texture inputTexture, FilterMode inputFilterMode) => inputTexture.filterMode = inputFilterMode;

    private static void SetPixels32(Texture2D inputTexture2D, Color32[] inputColor32Array) => inputTexture2D.SetPixels32(inputColor32Array);

    private static void Apply(Texture2D inputTexture2D, bool inputEnabled, bool inputEnabled2) => inputTexture2D.Apply(inputEnabled, inputEnabled2);

    private static int GetWidth(Texture inputTexture) => inputTexture.width;

    private static int GetHeight(Texture inputTexture) => inputTexture.height;

    private static Sprite Create(Texture2D inputTexture2D, Rect inputRect, Vector2 inputPosition, float inputValue, uint inputUint, SpriteMeshType inputSpriteMeshType, Vector4 inputVector4) => Sprite.Create(inputTexture2D, inputRect, inputPosition, inputValue, inputUint, inputSpriteMeshType, inputVector4);

    private static Sprite Create2(Texture2D inputTexture2D, Rect inputRect, Vector2 inputPosition, float inputValue, uint inputUint, SpriteMeshType inputSpriteMeshType) => Sprite.Create(inputTexture2D, inputRect, inputPosition, inputValue, inputUint, inputSpriteMeshType);

    private static Mesh CreateMesh() => new();

    private static void SetVertices(Mesh inputMesh, List<Vector3> inputListVector3) => inputMesh.SetVertices(inputListVector3);

    private static void SetColors32(Mesh inputMesh, Color32[] inputColor32Array) => inputMesh.colors32 = inputColor32Array;

    private static void SetTriangles(Mesh inputMesh, List<int> inputListInt, int inputIndex) => inputMesh.SetTriangles(inputListInt, inputIndex);

    private static void SetRecalculateNormals(Mesh inputMesh) => inputMesh.RecalculateNormals();

    private static void SetRecalculateBounds(Mesh inputMesh) => inputMesh.RecalculateBounds();

    private static string GetFolderPath(Environment.SpecialFolder inputSpecialFolder) => Environment.GetFolderPath(inputSpecialFolder);

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static TMP_FontAsset CreateFontAsset(string inputText, int inputIndex, int inputIndex2, int inputIndex3, GlyphRenderMode inputGlyphRenderMode, int inputIndex4, int inputIndex5) => TMP_FontAsset.CreateFontAsset(inputText, inputIndex, inputIndex2, inputIndex3, inputGlyphRenderMode, inputIndex4, inputIndex5);

    private static string BuildPracticeUiResourcesText2(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static TMP_FontAsset CreateFontAsset2(string inputText, string inputText2, int inputIndex) => TMP_FontAsset.CreateFontAsset(inputText, inputText2, inputIndex);

    private static void SetFallbackFontAssetTable(TMP_FontAsset inputTMP_FontAsset, List<TMP_FontAsset> inputListTMP_FontAsset) => inputTMP_FontAsset.fallbackFontAssetTable = inputListTMP_FontAsset;

    public static class PracticeUiResourcesHelper
    {
        public const string displayText = "\ue945";

        public const string displayText2 = "\ue734";

        public const string displayText3 = "\ue80f";

        public const string displayText4 = "\ue916";

        public const string displayText5 = "\ue77b";

        public const string displayText6 = "\ue713";

        public const string displayText7 = "\ue73f";

        public const string displayText8 = "\ue8bb";

        public const string displayText9 = "\ue707";

        public const string displayText10 = "\ue7c1";

        public const string displayText11 = "\ue768";

        public const string displayText12 = "\ue71a";

        public const string displayText13 = "\ue777";

        public const string displayText14 = "\ue890";

        public const string displayText15 = "\ue710";

        public const string displayText16 = "\ue7c8";

        public const string displayText17 = "\ue716";

        public const string displayText18 = "\ue8ee";

        public const string displayText19 = "\ue8b7";

        public const string displayText20 = "\ue8b1";
    }

    [Serializable]
    private sealed class PracticeUiResourcesCallbackState
    {
        public static readonly PracticeUiResourcesCallbackState instance = new();

        public static Func<float, float, float> valueProvider;

        public static Func<float, float, float> valueProvider2;

        public static Func<float, float, float> valueProvider3;

        public static Func<float, float, float> valueProvider4;

        public static Func<float, float, float> valueProvider5;

        public static Func<float, float, float> valueProvider6;

        public static Func<float, float, float> valueProvider7;

        public static Func<float, float, float> valueProvider8;

        public static Func<float, float, float> valueProvider9;

        public static Func<float, float, float> valueProvider10;

        public static Func<float, float, float> valueProvider11;

        public static Func<float, float, float> valueProvider12;

        public static Func<float, float, float> valueProvider13;

        internal float ComputePracticeUiResourcesValue(float inputValue, float inputValue2) => Clamp01(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f));

        internal float ComputePracticeUiResourcesValue2(float inputValue, float inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 5f);

        internal float ComputePracticeUiResourcesValue3(float inputValue, float inputValue2) => Clamp012(GetAbs(inputValue, inputValue2, 64f, 64f, 63f, 63f, 48f), 7f);

        internal float ComputePracticeUiResourcesValue4(float inputValue, float inputValue2) => Clamp01(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 60f);

        internal float ComputePracticeUiResourcesValue5(float inputValue, float inputValue2) => Clamp012(Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) - 61f, 6f);

        internal float ComputePracticeUiResourcesValue6(float inputValue, float inputValue2) => Clamp01(GetAbs2(inputValue, inputValue2, 30f, true));

        internal float ComputePracticeUiResourcesValue7(float inputValue, float inputValue2) => Clamp012(GetAbs2(inputValue, inputValue2, 30f, true), 5f);

        internal float ComputePracticeUiResourcesValue8(float inputValue, float inputValue2) => Clamp012(GetAbs2(inputValue, inputValue2, 30f, true), 2.5f);

        internal float ComputePracticeUiResourcesValue9(float inputValue, float inputValue2) => Clamp01(GetAbs2(inputValue, inputValue2, 24f, false));

        internal float ComputePracticeUiResourcesValue10(float inputValue, float inputValue2) => Clamp012(GetAbs2(inputValue, inputValue2, 24f, false), 5f);

        internal float ComputePracticeUiResourcesValue11(float inputValue, float inputValue2)
        {
            if (!(inputValue2 < 2f))
            {
                return 0f;
            }

            return 1f;
        }

        internal float ComputePracticeUiResourcesValue12(float inputValue, float inputValue2) => Mathf.Exp((0f - (inputValue2 - 32f) / 11f) * ((inputValue2 - 32f) / 11f));

        internal float ComputePracticeUiResourcesValue13(float inputValue, float inputValue2)
        {
            float num = Vector2.Distance(new Vector2(inputValue, inputValue2), new Vector2(64f, 64f)) / 64f;

            return Mathf.Max(0f, Mathf.Exp((0f - num) * num * 4.5f) - 0.012f);
        }
    }
}