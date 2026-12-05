using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using BepInEx.Logging;
using GorillaTag.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Sky;

public sealed class Changer : MonoBehaviour
{
    private const float elapsedTime = 0.65f;

    private static readonly string[] stringArray = ["_GlobalDayNightSkyTex1", "_GlobalDayNightSkyTex2",];

    private static readonly string[] stringArray2 = ["_GlobalDayNightSky2Tex1", "_GlobalDayNightSky2Tex2",];

    private static readonly string[] stringArray3 = ["_GlobalDayNightSky3Tex1", "_GlobalDayNightSky3Tex2",];

    private static readonly int selectedIndex4 = GetPropertyToID("_GlobalDayNightLerpValue");

    private readonly Dictionary<int, Texture> entriesByKey = new();

    private string displayText2;

    private int[] intArray;

    private int[] intArray2;

    private int[] intArray3;

    private bool isEnabled;

    private bool isEnabled2;

    private bool isEnabled3;

    private bool isEnabled4;

    private ManualLogSource manualLogSource;

    private Material material;

    private Material material2;

    private float? optionalFloat;

    private int selectedIndex = -1;

    private int selectedIndex2;

    private int selectedIndex3;

    private Settings settings;

    private Color themeColor;

    private Color themeColor2;

    private Color themeColor3;

    private Color themeColor4;

    public Skies Skies { get; private set; }

    public string PicturesFolder { get; private set; }

    public Skies.Choice Current { get; private set; }

    public string Report { get; private set; } = "";

    public float? DemoLerp { get; set; }

    private void OnDestroy()
    {
        SetBeginCameraRendering2((Action<ScriptableRenderContext, Camera>)UpdateChangerState);
        Camera.onPreCull = (Camera.CameraCallback)Remove(Camera.onPreCull, new Camera.CameraCallback(UpdateChangerState2));
        UpdateChangerState6();
    }

    public void Init(Settings settings, string pictures, ManualLogSource logger)
    {
        manualLogSource = logger;
        PicturesFolder  = pictures;
        Skies           = new Skies();
        Skies.Rescan(PicturesFolder);
        intArray  = GetLength(stringArray);
        intArray2 = GetLength(stringArray2);
        intArray3 = GetLength(stringArray3);
        Current   = Skies.Find(settings.Choice.Value) ?? Skies.Find("Game sky");
        SetBeginCameraRendering((Action<ScriptableRenderContext, Camera>)UpdateChangerState);
        Camera.onPreCull = (Camera.CameraCallback)Combine(Camera.onPreCull, new Camera.CameraCallback(UpdateChangerState2));
    }

    private static int[] GetLength(string[] inputStringArray)
    {
        int[] array = new int[inputStringArray.Length];
        for (int i = 0; i < inputStringArray.Length; i++)
        {
            array[i] = GetPropertyToID(inputStringArray[i]);
            try
            {
                FieldInfo capturedFieldInfo = GetField(GetTypeFromHandle(typeof(BetterDayNightManager).TypeHandle), inputStringArray[i], BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                object    obj;
                if (AreEqual(capturedFieldInfo, null))
                {
                    obj = null;
                }
                else if (GetIsStatic(capturedFieldInfo))
                {
                    obj = GetValue(capturedFieldInfo, null);
                }
                else
                {
                    obj = AreDifferent(BetterDayNightManager.instance, null) ? GetValue(capturedFieldInfo, BetterDayNightManager.instance) : null;
                }

                if (!(obj is int num))
                {
                    if (obj is ShaderHashId val)
                    {
                        array[i] = val.hash;
                    }
                    else if (obj is string capturedString)
                    {
                        array[i] = GetPropertyToID(capturedString);
                    }
                }
                else
                {
                    array[i] = num;
                }
            }
            catch (Exception) { }
        }

        return array;
    }

    public void Pick(string name)
    {
        Skies.Choice choice = Current = Skies.Find(name) ?? Skies.Find("Game sky");
        settings.Choice.Value = choice.Name;
        if (choice.Game)
        {
            UpdateChangerState6();
        }
    }

    public void Pick(Skies.Choice c)
    {
        if (c != null)
        {
            Pick(c.Name);
        }
    }

    public void Rescan() => Skies.Rescan(PicturesFolder);

    private void UpdateChangerState(ScriptableRenderContext inputScriptableRenderContext, Camera inputCamera) => GetValueOrDefaultState();

    private void UpdateChangerState2(Camera inputCamera) => GetValueOrDefaultState();

    private void GetValueOrDefaultState()
    {
        if (GetFrameCount() == selectedIndex)
        {
            return;
        }

        selectedIndex = GetFrameCount();
        if (Current == null || Current.Game || !Skies.Make(Current, settings))
        {
            UpdateChangerState6();

            return;
        }

        isEnabled = true;
        bool    flag  = settings.Clouds.Value && !Current.Picture;
        int[][] array = new int[3][] { intArray, intArray2, intArray3, };
        foreach (int[] array2 in array)
        {
            foreach (int num in array2)
            {
                Texture val = GetGlobalTexture(num);
                if (AreDifferent(val, null) && !Skies.IsOurs(val))
                {
                    entriesByKey[num] = val;
                }

                entriesByKey.TryGetValue(num, out Texture value);
                Texture val2 = flag ? Skies.Recoloured(value, Current, settings) : null;
                if (AreEqual2(val2, null))
                {
                    val2 = Skies.For(Current, value);
                }

                if (AreDifferent(val2, null) && AreDifferent(val, val2))
                {
                    SetGlobalTexture(num, val2);
                }
            }
        }

        UpdateChangerState3(Current.Wide);
        UpdateChangerState4(Current.Haze);
        float num2 = GetGlobalFloat(selectedIndex4);
        if (num2 != 0f && num2 != DemoLerp)
        {
            optionalFloat = num2;
        }

        SetGlobalFloat(selectedIndex4, DemoLerp.GetValueOrDefault());
    }

    private void UpdateChangerState3(Texture inputTexture)
    {
        Material val = GetSkybox();
        if (AreDifferent(val, null) && AreDifferent(val, material2))
        {
            material = val;
            if (AreDifferent(material2, null))
            {
                Destroy(material2);
            }

            material2    = null;
            displayText2 = GetLength2(GetShader(val));
            if (displayText2 != null)
            {
                Material val2 = CreateMaterial(val);
                SetName(val2, "Sky Mod skybox");
                material2 = val2;
            }
            else
            {
                Shader capturedShader = Find("Skybox/Panoramic");
                if (AreDifferent(capturedShader, null))
                {
                    Material val3 = CreateMaterial2(capturedShader);
                    SetName(val3, "Sky Mod skybox");
                    material2    = val3;
                    displayText2 = "_MainTex";
                }
            }
        }

        if (!AreEqual2(material2, null) && !AreEqual2(material, null))
        {
            if (AreDifferent(GetTexture(material2, displayText2), inputTexture))
            {
                SetTexture(material2, displayText2, inputTexture);
            }

            if (AreDifferent(GetSkybox(), material2))
            {
                SetSkybox(material2);
            }
        }
    }

    private static string GetLength2(Shader inputShader)
    {
        if (AreEqual2(inputShader, null))
        {
            return null;
        }

        string[] array = new string[4] { "_MainTex", "_BaseMap", "_Tex", "_SkyTex", };
        int      num   = 0;
        string   text;
        while (true)
        {
            if (num < array.Length)
            {
                text = array[num];
                int num2 = FindPropertyIndex(inputShader, text);
                if (num2 >= 0 && (int)GetPropertyType(inputShader, num2) == 4 && (int)GetPropertyTextureDimension(inputShader, num2) == 2)
                {
                    break;
                }

                num++;

                continue;
            }

            return null;
        }

        return text;
    }

    private void UpdateChangerState4(Color inputColor)
    {
        if (!settings.TintFog.Value)
        {
            UpdateChangerState5();

            return;
        }

        if (!isEnabled2 && GetFrameCount() >= selectedIndex3)
        {
            selectedIndex3 = GetFrameCount() + 120;
            isEnabled2     = GetInstance(out selectedIndex2);
        }

        if (isEnabled2)
        {
            Color val = GetGlobalColor(selectedIndex2);
            if (!isEnabled3 || val != themeColor2)
            {
                themeColor = val;
            }

            themeColor2 = Lerp(themeColor, inputColor);
            SetGlobalColor(selectedIndex2, themeColor2);
            isEnabled3 = true;
        }

        if (GetFog())
        {
            Color val2 = GetFogColor();
            if (!isEnabled4 || val2 != themeColor4)
            {
                themeColor3 = val2;
            }

            themeColor4 = Lerp(themeColor3, inputColor);
            SetFogColor(themeColor4);
            isEnabled4 = true;
        }
    }

    private static Color Lerp(Color inputColor, Color inputColor2)
    {
        Color result = Color.Lerp(inputColor, inputColor2, 0.65f);
        result.a = inputColor.a;

        return result;
    }

    private static bool GetInstance(out int inputIndex)
    {
        inputIndex = 0;
        try
        {
            ZoneShaderSettings val = GetActiveInstance();
            if (!AreEqual2(val, null))
            {
                FieldInfo capturedFieldInfo = GetField(GetTypeFromHandle(typeof(ZoneShaderSettings).TypeHandle), "groundFogColor_shaderProp", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                object    obj;
                if (AreEqual(capturedFieldInfo, null))
                {
                    obj = null;
                }
                else
                {
                    obj = GetIsStatic(capturedFieldInfo) ? GetValue(capturedFieldInfo, null) : GetValue(capturedFieldInfo, val);
                }

                if (!(obj is ShaderHashId val2))
                {
                    if (!(obj is int num))
                    {
                        if (!(obj is string capturedString))
                        {
                            return false;
                        }

                        inputIndex = GetPropertyToID(capturedString);
                    }
                    else
                    {
                        inputIndex = num;
                    }
                }
                else
                {
                    inputIndex = val2.hash;
                }

                return true;
            }

            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void UpdateChangerState5()
    {
        if (isEnabled3 && isEnabled2 && GetGlobalColor(selectedIndex2) == themeColor2)
        {
            SetGlobalColor(selectedIndex2, themeColor);
        }

        isEnabled3 = false;
        if (isEnabled4 && GetFogColor() == themeColor4)
        {
            SetFogColor(themeColor3);
        }

        isEnabled4 = false;
    }

    private void UpdateChangerState6()
    {
        if (!isEnabled)
        {
            return;
        }

        isEnabled = false;
        foreach (KeyValuePair<int, Texture> item in entriesByKey)
        {
            if (AreDifferent(item.Value, null))
            {
                SetGlobalTexture(item.Key, item.Value);
            }
        }

        if (optionalFloat.HasValue)
        {
            SetGlobalFloat(selectedIndex4, optionalFloat.Value);
        }

        if (AreDifferent(material2, null) && AreEqual2(GetSkybox(), material2) && AreDifferent(material, null))
        {
            SetSkybox(material);
        }

        UpdateChangerState5();
    }

    public string Describe()
    {
        ChangerData capturedChangerData = default;
        capturedChangerData.changer       = this;
        capturedChangerData.stringBuilder = CreateStringBuilder();
        GetAppendLine(capturedChangerData.stringBuilder, "global sky textures:");
        for (int i = 0; i < 2; i++)
        {
            UpdateChangerState7(BuildChangerText(stringArray[i], " (", intArray[i].ToString(), ")"), intArray[i], ref capturedChangerData);
        }

        for (int j = 0; j < 2; j++)
        {
            UpdateChangerState7(BuildChangerText(stringArray2[j], " (", intArray2[j].ToString(), ")"), intArray2[j], ref capturedChangerData);
        }

        for (int k = 0; k < 2; k++)
        {
            UpdateChangerState7(BuildChangerText(stringArray3[k], " (", intArray3[k].ToString(), ")"), intArray3[k], ref capturedChangerData);
        }

        GetAppendLine(capturedChangerData.stringBuilder, BuildChangerText2("  _GlobalDayNightLerpValue ", GetGlobalFloat2("_GlobalDayNightLerpValue").ToString()));
        Material capturedMaterial = GetSkybox();
        GetAppendLine(capturedChangerData.stringBuilder, BuildChangerText2("unity skybox: ", AreEqual2(capturedMaterial, null) ? "none" : Concat(new string[5]
        {
                GetName(capturedMaterial),
                " (",
                GetName(GetShader(capturedMaterial)),
                "), flat slot ",
                GetLength2(GetShader(capturedMaterial)) ?? "none",
        })));

        GetAppendLine(capturedChangerData.stringBuilder, Concat(new string[12]
        {
                "unity fog: ",
                GetFog().ToString(),
                " ",
                GetFogMode().ToString(),
                " colour ",
                GetFogColor().ToString(),
                " density ",
                GetFogDensity().ToString(),
                " from ",
                GetFogStartDistance().ToString(),
                " to ",
                GetFogEndDistance().ToString(),
        }));

        bool flag = GetInstance(out int capturedInt32);
        GetAppendLine(capturedChangerData.stringBuilder, BuildChangerText2("ground fog: ",              flag ? BuildChangerText("property ", capturedInt32.ToString(), " colour ", GetGlobalColor(capturedInt32).ToString()) : "no zone settings yet"));
        GetAppendLine(capturedChangerData.stringBuilder, BuildChangerText2("panoramic skybox shader: ", AreDifferent(Find("Skybox/Panoramic"), null).ToString()));

        return GetToString(capturedChangerData.stringBuilder);
    }

    private void UpdateChangerState7(string inputText, int inputIndex, ref ChangerData inputChangerData)
    {
        Texture       val           = GetGlobalTexture(inputIndex);
        StringBuilder stringBuilder = inputChangerData.stringBuilder;
        string        text          = "  ";
        string        text2         = ": ";
        string        capturedDisplayText;
        if (!AreEqual2(val, null))
        {
            string[] array = new string[10];
            array[0]            = GetName(val);
            array[1]            = " ";
            array[2]            = GetWidth(val).ToString();
            array[3]            = "x";
            array[4]            = GetHeight(val).ToString();
            array[5]            = " ";
            array[6]            = GetDimension(val).ToString();
            array[7]            = " wrap ";
            array[8]            = GetWrapMode(val).ToString();
            array[9]            = Skies.IsOurs(val) ? " (ours)" : "";
            capturedDisplayText = Concat(array);
        }
        else
        {
            capturedDisplayText = "none";
        }

        GetAppendLine(stringBuilder, BuildChangerText(text, inputText, text2, capturedDisplayText));
    }

    private static void SetBeginCameraRendering(Action<ScriptableRenderContext, Camera> inputActionScriptableRenderContextCamera) => RenderPipelineManager.beginCameraRendering += inputActionScriptableRenderContextCamera;

    private static Delegate Combine(Delegate inputDelegate, Delegate inputDelegate2) => Delegate.Combine(inputDelegate, inputDelegate2);

    private static void SetBeginCameraRendering2(Action<ScriptableRenderContext, Camera> inputActionScriptableRenderContextCamera) => RenderPipelineManager.beginCameraRendering -= inputActionScriptableRenderContextCamera;

    private static Delegate Remove(Delegate inputDelegate, Delegate inputDelegate2) => Delegate.Remove(inputDelegate, inputDelegate2);

    private static int GetPropertyToID(string inputText) => Shader.PropertyToID(inputText);

    private static Type GetTypeFromHandle(RuntimeTypeHandle inputRuntimeTypeHandle) => Type.GetTypeFromHandle(inputRuntimeTypeHandle);

    private static FieldInfo GetField(Type inputType, string inputText, BindingFlags inputBindingFlags) => inputType.GetField(inputText, inputBindingFlags);

    private static bool AreEqual(FieldInfo inputFieldInfo, FieldInfo inputFieldInfo2) => inputFieldInfo == inputFieldInfo2;

    private static bool GetIsStatic(FieldInfo inputFieldInfo) => inputFieldInfo.IsStatic;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static object GetValue(FieldInfo inputFieldInfo, object inputInput) => inputFieldInfo.GetValue(inputInput);

    private static int GetFrameCount() => Time.frameCount;

    private static Texture GetGlobalTexture(int inputIndex) => Shader.GetGlobalTexture(inputIndex);

    private static bool AreEqual2(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static void SetGlobalTexture(int inputIndex, Texture inputTexture) => Shader.SetGlobalTexture(inputIndex, inputTexture);

    private static float GetGlobalFloat(int inputIndex) => Shader.GetGlobalFloat(inputIndex);

    private static void SetGlobalFloat(int inputIndex, float inputValue) => Shader.SetGlobalFloat(inputIndex, inputValue);

    private static Material GetSkybox() => RenderSettings.skybox;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static Shader GetShader(Material inputMaterial) => inputMaterial.shader;

    private static Material CreateMaterial(Material inputMaterial) => new(inputMaterial);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static Shader Find(string inputText) => Shader.Find(inputText);

    private static Material CreateMaterial2(Shader inputShader) => new(inputShader);

    private static Texture GetTexture(Material inputMaterial, string inputText) => inputMaterial.GetTexture(inputText);

    private static void SetTexture(Material inputMaterial, string inputText, Texture inputTexture) => inputMaterial.SetTexture(inputText, inputTexture);

    private static void SetSkybox(Material inputMaterial) => RenderSettings.skybox = inputMaterial;

    private static int FindPropertyIndex(Shader inputShader, string inputText) => inputShader.FindPropertyIndex(inputText);

    private static ShaderPropertyType GetPropertyType(Shader inputShader, int inputIndex) => inputShader.GetPropertyType(inputIndex);

    private static TextureDimension GetPropertyTextureDimension(Shader inputShader, int inputIndex) => inputShader.GetPropertyTextureDimension(inputIndex);

    private static Color GetGlobalColor(int inputIndex) => Shader.GetGlobalColor(inputIndex);

    private static void SetGlobalColor(int inputIndex, Color inputColor) => Shader.SetGlobalColor(inputIndex, inputColor);

    private static bool GetFog() => RenderSettings.fog;

    private static Color GetFogColor() => RenderSettings.fogColor;

    private static void SetFogColor(Color inputColor) => RenderSettings.fogColor = inputColor;

    private static ZoneShaderSettings GetActiveInstance() => ZoneShaderSettings.activeInstance;

    private static StringBuilder CreateStringBuilder() => new();

    private static StringBuilder GetAppendLine(StringBuilder inputStringBuilder, string inputText) => inputStringBuilder.AppendLine(inputText);

    private static string BuildChangerText(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static float GetGlobalFloat2(string inputText) => Shader.GetGlobalFloat(inputText);

    private static string BuildChangerText2(string inputText, string inputText2) => inputText + inputText2;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static FogMode GetFogMode() => RenderSettings.fogMode;

    private static float GetFogDensity() => RenderSettings.fogDensity;

    private static float GetFogStartDistance() => RenderSettings.fogStartDistance;

    private static float GetFogEndDistance() => RenderSettings.fogEndDistance;

    private static string GetToString(object inputInput) => inputInput.ToString();

    private static int GetWidth(Texture inputTexture) => inputTexture.width;

    private static int GetHeight(Texture inputTexture) => inputTexture.height;

    private static TextureDimension GetDimension(Texture inputTexture) => inputTexture.dimension;

    private static TextureWrapMode GetWrapMode(Texture inputTexture) => inputTexture.wrapMode;

    [StructLayout(LayoutKind.Auto)]
    private struct ChangerData
    {
        public StringBuilder stringBuilder;

        public Changer changer;
    }
}