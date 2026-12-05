using System;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

internal static class PracticeTheme
{
    public enum Sfx
    {
        Click,
        Hover,
        Open,
        Close,
        Armed,
        Go,
        Split,
        Finish,
        Best,
        Nope,
        Pop,
        Tick,
        TickHigh,
    }

    public static Color themeColor = new(0.25f, 0.78f, 1f);

    public static Color themeColor2 = new(0.55f, 0.87f, 1f);

    public static readonly Color themeColor3 = new(0.36f, 0.82f, 0.52f);

    public static readonly Color themeColor4 = new(0.94f, 0.42f, 0.42f);

    public static Func<bool> valueProvider = () => true;

    internal static Func<Color> valueProvider2;

    internal static Func<Color> valueProvider3;

    internal static Func<bool> valueProvider4 = () => true;

    private static float elapsedTime;

    private static DateTime lastUpdatedAt;

    private static int selectedIndex = -1;

    private static float elapsedTime2 = -2f;

    private static float elapsedTime3;

    private static float elapsedTime4;

    private static AudioSource audioSource;

    private static readonly AudioClip[] audioClipArray = new AudioClip[13];

    static PracticeTheme() { }

    private static string DisplayText => Combine(GetFolderPath(Environment.SpecialFolder.ApplicationData), "BepInEx", "config.cfg");

    public static Color GetAbs(float inputValue)
    {
        if (!(Mathf.Abs(inputValue) < 0.005f))
        {
            if (!(inputValue < 0f))
            {
                return themeColor4;
            }

            return themeColor3;
        }

        return Color.white;
    }

    public static void Lerp()
    {
        if (valueProvider2 != null)
        {
            themeColor  = valueProvider2();
            themeColor2 = valueProvider3 != null ? valueProvider3() : Color.Lerp(themeColor, Color.white, 0.45f);
        }
        else
        {
            if (!(GetUnscaledTime() >= elapsedTime))
            {
                return;
            }

            elapsedTime = GetUnscaledTime() + 0.5f;
            int num = selectedIndex >= 0 ? selectedIndex : 0;
            try
            {
                string   capturedDisplayText = DisplayText;
                DateTime dateTime            = GetExists(capturedDisplayText) ? GetLastWriteTimeUtc(capturedDisplayText) : DateTime.MinValue;
                if (dateTime != lastUpdatedAt || selectedIndex < 0)
                {
                    lastUpdatedAt = dateTime;
                    num           = Clamp(capturedDisplayText);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }

            float num2 = GetFloat("zx_theme_h", -1f);
            float num3 = GetFloat("zx_theme_s", 0.8f);
            float num4 = GetFloat("zx_theme_b", 0.9f);
            if (num != selectedIndex || num2 != elapsedTime2 || num3 != elapsedTime3 || num4 != elapsedTime4)
            {
                selectedIndex = num;
                elapsedTime2  = num2;
                elapsedTime3  = num3;
                elapsedTime4  = num4;
                themeColor    = num2 >= 0f ? Color.HSVToRGB(num2, num3, num4) : GetValue62f(selectedIndex);
                themeColor2   = Color.Lerp(themeColor, Color.white, 0.45f);
            }
        }
    }

    private static int Clamp(string inputText)
    {
        if (!GetExists(inputText))
        {
            return 0;
        }

        bool     flag  = false;
        string[] array = ReadAllLines(inputText);
        for (int i = 0; i < array.Length; i++)
        {
            string capturedDisplayText = GetTrim(array[i]);
            if (StartsWith(capturedDisplayText, "["))
            {
                flag = GetEquals(capturedDisplayText, "[menu]", StringComparison.OrdinalIgnoreCase);
            }

            if (!flag)
            {
                continue;
            }

            int num = GetIndexOf(capturedDisplayText, '=');
            if (num > 0 && GetEquals(GetTrim(GetSubstring(capturedDisplayText, 0, num)), "theme", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(GetTrim(GetSubstring2(capturedDisplayText, num + 1)), out int result))
                {
                    return 0;
                }

                return Mathf.Clamp(result, 0, 5);
            }
        }

        return 0;
    }

    private static Color GetValue62f(int inputIndex) =>
            inputIndex switch
            {
                    1     => new Color(0.62f, 0.42f, 1f),
                    2     => new Color(1f,    0.45f, 0.25f),
                    3     => new Color(0.3f,  1f,    0.72f),
                    4     => new Color(1f,    0.78f, 0.22f),
                    5     => new Color(0.05f, 0.85f, 1f),
                    var _ => new Color(0.25f, 0.78f, 1f),
            };

    public static void AddComponent(Sfx inputSfx)
    {
        if (valueProvider() && valueProvider4())
        {
            if (AreEqual(audioClipArray[(int)inputSfx], null))
            {
                audioClipArray[(int)inputSfx] = GetHover(inputSfx);
            }

            if (AreEqual(audioSource, null))
            {
                GameObject val = CreateGameObject("Training audio");
                SetDontDestroyOnLoad(val);
                audioSource = val.AddComponent<AudioSource>();
                SetSpatialBlend(audioSource, 0f);
                SetPlayOnAwake(audioSource, false);
            }

            PlayOneShot(audioSource, audioClipArray[(int)inputSfx]);
        }
    }

    internal static void SetLength()
    {
        if (AreDifferent(audioSource, null))
        {
            Destroy(GetGameObject(audioSource));
        }

        audioSource = null;
        for (int i = 0; i < audioClipArray.Length; i++)
        {
            if (AreDifferent(audioClipArray[i], null))
            {
                Destroy(audioClipArray[i]);
            }

            audioClipArray[i] = null;
        }

        valueProvider = () => false;
    }

    private static AudioClip GetHover(Sfx inputSfx) =>
            inputSfx switch
            {
                    Sfx.Hover    => Lerp2(inputSfx, 0.08f, (1100f, 1250f, 0.025f)),
                    Sfx.Open     => Lerp2(inputSfx, 0.35f, (330f, 880f, 0.18f)),
                    Sfx.Close    => Lerp2(inputSfx, 0.28f, (660f, 220f, 0.16f)),
                    Sfx.Armed    => Lerp2(inputSfx, 0.25f, (520f, 520f, 0.07f)),
                    Sfx.Go       => Lerp2(inputSfx, 0.4f,  (880f, 880f, 0.16f)),
                    Sfx.Split    => Lerp2(inputSfx, 0.3f,  (740f, 740f, 0.07f), (988f, 988f, 0.09f)),
                    Sfx.Finish   => Lerp2(inputSfx, 0.35f, (660f, 660f, 0.1f),  (880f, 880f, 0.2f)),
                    Sfx.Best     => Lerp2(inputSfx, 0.35f, (660f, 660f, 0.09f), (880f, 880f, 0.09f), (1320f, 1320f, 0.26f)),
                    Sfx.Nope     => Lerp2(inputSfx, 0.3f,  (300f, 220f, 0.14f)),
                    Sfx.Pop      => Lerp2(inputSfx, 0.4f,  (1500f, 700f, 0.05f), (1100f, 1700f, 0.06f)),
                    Sfx.Tick     => Lerp2(inputSfx, 0.22f, (1000f, 1000f, 0.03f)),
                    Sfx.TickHigh => Lerp2(inputSfx, 0.22f, (1500f, 1500f, 0.03f)),
                    var _        => Lerp2(inputSfx, 0.32f, (640f, 920f, 0.065f)),
            };

    private static AudioClip Lerp2(Sfx inputSfx, float inputValue, params (float From, float To, float Length)[] inputFloatFromFloatToFloatLengthArray)
    {
        int                     num   = 0;
        (float, float, float)[] array = inputFloatFromFloatToFloatLengthArray;
        for (int i = 0; i < array.Length; i++)
        {
            (float, float, float) tuple = array[i];
            num += (int)(44100f * tuple.Item3);
        }

        float[] array2 = new float[num];
        int     num2   = 0;
        array = inputFloatFromFloatToFloatLengthArray;
        for (int i = 0; i < array.Length; i++)
        {
            (float, float, float) tuple2 = array[i];
            int                   num3   = (int)(44100f * tuple2.Item3);
            float                 num4   = 0f;
            for (int j = 0; j < num3; j++)
            {
                float num5 = j / (float)num3;
                num4 += MathF.PI * 2f * Mathf.Lerp(tuple2.Item1, tuple2.Item2, num5) / 44100f;
                float num6 = Mathf.Min(1f, num5 * 30f);
                array2[num2 + j] = (Mathf.Sin(num4) * 0.8f + Mathf.Sin(num4 * 2f) * 0.2f) * num6 * Mathf.Exp((0f - num5) * 5f) * inputValue;
            }

            num2 += num3;
        }

        AudioClip val = Create(BuildPracticeThemeText("Training ", inputSfx.ToString()), num, 1, 44100, false);
        SetData(val, array2, 0);

        return val;
    }

    private static string GetFolderPath(Environment.SpecialFolder inputSpecialFolder) => Environment.GetFolderPath(inputSpecialFolder);

    private static string Combine(string inputText, string inputText2, string inputText3) => Path.Combine(inputText, inputText2, inputText3);

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static DateTime GetLastWriteTimeUtc(string inputText) => File.GetLastWriteTimeUtc(inputText);

    private static float GetFloat(string inputText, float inputValue) => PlayerPrefs.GetFloat(inputText, inputValue);

    private static string[] ReadAllLines(string inputText) => File.ReadAllLines(inputText);

    private static string GetTrim(string inputText) => inputText.Trim();

    private static bool StartsWith(string inputText, string inputText2) => inputText.StartsWith(inputText2);

    private static bool GetEquals(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.Equals(inputText2, inputStringComparison);

    private static int GetIndexOf(string inputText, char inputChar) => inputText.IndexOf(inputChar);

    private static string GetSubstring(string inputText, int inputIndex, int inputIndex2) => inputText.Substring(inputIndex, inputIndex2);

    private static string GetSubstring2(string inputText, int inputIndex) => inputText.Substring(inputIndex);

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static void SetSpatialBlend(AudioSource inputAudioSource, float inputValue) => inputAudioSource.spatialBlend = inputValue;

    private static void SetPlayOnAwake(AudioSource inputAudioSource, bool inputEnabled) => inputAudioSource.playOnAwake = inputEnabled;

    private static void PlayOneShot(AudioSource inputAudioSource, AudioClip inputAudioClip) => inputAudioSource.PlayOneShot(inputAudioClip);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static GameObject GetGameObject(Component inputComponent) => inputComponent.gameObject;

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static string BuildPracticeThemeText(string inputText, string inputText2) => inputText + inputText2;

    private static AudioClip Create(string inputText, int inputIndex, int inputIndex2, int inputIndex3, bool inputEnabled) => AudioClip.Create(inputText, inputIndex, inputIndex2, inputIndex3, inputEnabled);

    private static bool SetData(AudioClip inputAudioClip, float[] inputFloatArray, int inputIndex) => inputAudioClip.SetData(inputFloatArray, inputIndex);

    [Serializable]
    private sealed class PracticeThemeCallbackState
    {
        public static readonly PracticeThemeCallbackState instance = new();

        public static Func<bool> valueProvider;

        internal bool GetFalse() => false;

        internal bool GetTrue() => true;

        internal bool GetTrue2() => true;
    }
}