using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

internal static class PracticeGeometry
{

    public const float elapsedTime = 112f;

    public const float elapsedTime2 = 70f;

    public const float elapsedTime3 = 16f;

    public const float elapsedTime4 = 20f;

    public const float elapsedTime5 = 4f;

    public const float elapsedTime6 = 36f;

    public const float elapsedTime7 = 132f;

    public const float elapsedTime8 = 330f;

    public const float elapsedTime9 = -410f;

    public const float elapsedTime10 = 90f;

    public const float elapsedTime11 = 64f;

    public const float elapsedTime12 = 72f;

    public const float elapsedTime13 = 22f;

    public const float elapsedTime14 = -40f;

    public const float elapsedTime15 = 240f;

    public const float elapsedTime16 = 36f;

    public const float elapsedTime17 = 0.22f;

    private const int selectedIndex = 4;

    private const float elapsedTime18 = 0.28f;

    private static readonly float[] floatArray;

    private static readonly float[] floatArray2;

    static PracticeGeometry()
    {
        float[] array = new float[5];
        array      = new[] { 0.200000003f, 0.5f, 0.649999976f, 0.550000012f, 0.449999988f, };
        floatArray = array;
        float[] array2 = new float[5];
        array2      = new[] { 0.449999988f, 0.800000012f, 1f, 0.75f, 0.280000001f, };
        floatArray2 = array2;
    }

    private static float CurrentValue => 1000f;

    private static float CurrentValue2 => 580f;

    private static Vector2 GetNew => new(CurrentValue - 40f, CurrentValue2 - 40f);

    private static Vector4 Clamp(Vector3 inputPosition, float inputValue, float inputValue2, float inputValue3)
    {
        inputPosition = inputPosition.normalized;
        float   num        = Mathf.Clamp(inputPosition.z * 3f, -1f, 1f);
        Vector3 val        = new(0.45f                   * num, 0.9f, 0f);
        Vector3 normalized = val.normalized;
        float   num2       = 0.5f + 0.5f * Vector3.Dot(inputPosition, normalized);
        val = normalized + (inputPosition.z >= 0f ? Vector3.forward : Vector3.back);
        Vector3 normalized2 = val.normalized;
        float   num3        = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(inputPosition, normalized2)), 12f);

        return new Vector4(num2 * Mathf.Sqrt(num2), num3, inputValue * (1f + 0.12f * inputValue2 / CurrentValue2), inputValue3);
    }

    public static void Add(PracticeStrokeGraphic inputPracticeStrokeGraphic, float inputValue)
    {
        float                      num  = -56f;
        float                      num2 = 56f;
        float                      num3 = 16f;
        List<PracticeGeometryData> list = new();
        for (int i = 0; i <= 4; i++)
        {
            float num4 = MathF.PI / 2f * (i / 4f - 1f);
            list.Add(new PracticeGeometryData(0f - num3 + num3 * Mathf.Cos(num4), num + num3 + num3 * Mathf.Sin(num4), Mathf.Cos(num4), Mathf.Sin(num4), 1f, floatArray[i]));
        }

        for (int j = 0; j <= 4; j++)
        {
            float num5 = MathF.PI / 2f * j / 4f;
            list.Add(new PracticeGeometryData(0f - num3 + num3 * Mathf.Cos(num5), num2 - num3 + num3 * Mathf.Sin(num5), Mathf.Cos(num5), Mathf.Sin(num5), 1f, floatArray2[j]));
        }

        SetCount3(inputPracticeStrokeGraphic, Add6(inputValue, CurrentValue, CurrentValue2, 70f), 70f, list, false);
    }

    public static void Add2(PracticeStrokeGraphic inputPracticeStrokeGraphic)
    {
        float num  = 56f;
        float num2 = 4f;
        List<PracticeGeometryData> list = new()
        {
                new PracticeGeometryData(0f, 36f, -1f, 0f, 0.55f, 0.3f),
                new PracticeGeometryData(0f, 52f, -1f, 0f, 0.85f, 0.4f),
        };

        for (int i = 1; i <= 2; i++)
        {
            float num3 = MathF.PI / 4f * i;
            list.Add(new PracticeGeometryData(num2 - num2 * Mathf.Cos(num3), num - num2 + num2 * Mathf.Sin(num3), 0f - Mathf.Cos(num3), Mathf.Sin(num3), 1f, i == 1 ? 1f : 0.28f));
        }

        SetCount3(inputPracticeStrokeGraphic, Add5(GetNew.x,     GetNew.y,             36f), 36f, list, true);
        List<(Vector2, float)> list2 = Add5(GetNew.x     + num2, GetNew.y      + num2, 36f + num2);
        List<(Vector2, float)> list3 = Add5(CurrentValue - 16f,  CurrentValue2 - 16f,  54f);
        for (int j = 0; j < list2.Count; j++)
        {
            int     index = (j + 1) % list2.Count;
            Vector3 val   = GetCentre(list2[j],     36f + num2, num);
            Vector3 val2  = GetCentre(list2[index], 36f + num2, num);
            Vector3 val3  = GetCentre(list3[index], 54f,        num);
            Vector3 val4  = GetCentre(list3[j],     54f,        num);
            inputPracticeStrokeGraphic.RunEncoder(val, val2, val3, val4, Vector3.forward, Clamp(Vector3.forward, 1f, val.y, 0.28f), Clamp(Vector3.forward, 1f, val2.y, 0.28f), Clamp(Vector3.forward, 1f, val3.y, 0.28f), Clamp(Vector3.forward, 1f, val4.y, 0.28f));
        }
    }

    public static void SetBack(PracticeStrokeGraphic inputPracticeStrokeGraphic) => SetCount2(inputPracticeStrokeGraphic, CurrentValue - 16f, CurrentValue2 - 16f, 54f, 0f, Vector3.back, 0f);

    public static void Add3(PracticeStrokeGraphic inputPracticeStrokeGraphic, float inputValue)
    {
        float num  = CurrentValue;
        float num2 = CurrentValue + 132f;
        float num3 = 90f;
        float num4 = 330f;
        float num5 = -410f;
        float[] array = new float[6]
        {
                num,
                num  + 6f,
                num  + 14f,
                num  + 24f,
                num  + 34f,
                num2 - num3,
        };

        List<PracticeGeometryData2> list   = new();
        float[]                     array2 = array;
        foreach (float num6 in array2)
        {
            list.Add(new PracticeGeometryData2(new Vector3(num6, num4, 0f), Vector3.up, Clamp01(num6 - num), 1f, 0f));
        }

        for (int j = 1; j <= 10; j++)
        {
            float   num7 = MathF.PI / 20f * j;
            Vector3 val  = new(Mathf.Sin(num7), Mathf.Cos(num7), 0f);
            list.Add(new PracticeGeometryData2(new Vector3(num2 - num3, num4 - num3, 0f) + val * num3, val, 1f, 1f, 0f));
        }

        foreach (float item in ComputePracticeGeometryValue(num4 - num3, num5 + num3))
        {
            float num8 = Clamp012(item);
            float num9 = 1f + 0.22f * num8;
            list.Add(new PracticeGeometryData2(new Vector3(num2, item, 0f), Vector3.right, num9, num9, num8));
        }

        for (int k = 1; k <= 10; k++)
        {
            float   num10 = MathF.PI / 20f * k;
            Vector3 val2  = new(Mathf.Cos(num10), 0f                                     - Mathf.Sin(num10), 0f);
            list.Add(new PracticeGeometryData2(new Vector3(num2 - num3, num5 + num3, 0f) + val2 * num3, val2, 1f, 1f, 0f));
        }

        for (int num11 = array.Length - 2; num11 >= 0; num11--)
        {
            list.Add(new PracticeGeometryData2(new Vector3(array[num11], num5, 0f), Vector3.down, Clamp01(array[num11] - num), 1f, 0f));
        }

        SetCount(inputPracticeStrokeGraphic, list, inputValue);
    }

    private static float Clamp01(float inputValue)
    {
        float num = 1f - Mathf.Clamp01(inputValue / 30f);

        return 1f + 0.7f * num * num;
    }

    private static List<float> ComputePracticeGeometryValue(float inputValue, float inputValue2)
    {
        float                 num                           = 200f;
        float                 num2                          = -280f;
        PracticeGeometryData4 capturedPracticeGeometryData4 = default;
        capturedPracticeGeometryData4.items = new List<float>();
        AppendInterpolatedSteps(inputValue, num,         Mathf.Max(1, Mathf.CeilToInt((inputValue - num) / 40f)),   ref capturedPracticeGeometryData4);
        AppendInterpolatedSteps(num,        164f,        5,                                                         ref capturedPracticeGeometryData4);
        AppendInterpolatedSteps(164f,       -244f,       Mathf.CeilToInt(10.2f),                                    ref capturedPracticeGeometryData4);
        AppendInterpolatedSteps(-244f,      num2,        5,                                                         ref capturedPracticeGeometryData4);
        AppendInterpolatedSteps(num2,       inputValue2, Mathf.Max(1, Mathf.CeilToInt((num2 - inputValue2) / 40f)), ref capturedPracticeGeometryData4);

        return capturedPracticeGeometryData4.items;
    }

    private static float Clamp012(float inputValue)
    {
        float num = Mathf.Clamp01(Mathf.Min((200f - inputValue) / 36f, (inputValue - -40f + 240f) / 36f));

        return num * num * (3f - 2f * num);
    }

    private static void SetCount(PracticeStrokeGraphic inputPracticeStrokeGraphic, List<PracticeGeometryData2> inputListPracticeGeometryData2, float inputValue)
    {
        List<PracticeGeometryData3> list = Add4();
        for (int i = 0; i + 1 < inputListPracticeGeometryData2.Count; i++)
        {
            for (int j = 0; j < list.Count; j++)
            {
                PracticeGeometryData2 capturedPracticeGeometryData2  = inputListPracticeGeometryData2[i];
                PracticeGeometryData2 capturedPracticeGeometryData22 = inputListPracticeGeometryData2[i + 1];
                PracticeGeometryData3 capturedPracticeGeometryData3  = list[j];
                PracticeGeometryData3 capturedPracticeGeometryData32 = list[(j + 1) % list.Count];
                Vector3               val                            = GetX(capturedPracticeGeometryData2,  capturedPracticeGeometryData3,  inputValue);
                Vector3               val2                           = GetX(capturedPracticeGeometryData2,  capturedPracticeGeometryData32, inputValue);
                Vector3               val3                           = GetX(capturedPracticeGeometryData22, capturedPracticeGeometryData32, inputValue);
                Vector3               val4                           = GetX(capturedPracticeGeometryData22, capturedPracticeGeometryData3,  inputValue);
                Vector3               val5                           = GetX2(capturedPracticeGeometryData2,  capturedPracticeGeometryData3,  inputValue);
                Vector3               val6                           = GetX2(capturedPracticeGeometryData2,  capturedPracticeGeometryData32, inputValue);
                Vector3               val7                           = GetX2(capturedPracticeGeometryData22, capturedPracticeGeometryData32, inputValue);
                Vector3               val8                           = GetX2(capturedPracticeGeometryData22, capturedPracticeGeometryData3,  inputValue);
                Vector3               val9                           = val5 + val6 + val7 + val8;
                inputPracticeStrokeGraphic.RunEncoder(val, val2, val3, val4, val9.normalized, Clamp(val5, 1f, val.y, ComputePracticeGeometryValue2(capturedPracticeGeometryData2, capturedPracticeGeometryData3)), Clamp(val6, 1f, val2.y, ComputePracticeGeometryValue2(capturedPracticeGeometryData2, capturedPracticeGeometryData32)), Clamp(val7, 1f, val3.y, ComputePracticeGeometryValue2(capturedPracticeGeometryData22, capturedPracticeGeometryData32)), Clamp(val8, 1f, val4.y, ComputePracticeGeometryValue2(capturedPracticeGeometryData22, capturedPracticeGeometryData3)));
            }
        }
    }

    private static List<PracticeGeometryData3> Add4()
    {
        float   num   = 32f;
        float   num2  = 36f;
        float   num3  = 22f;
        float[] array = new float[5];
        array = new[] { 0.449999988f, 0.800000012f, 1f, 0.800000012f, 0.449999988f, };
        float[]                     array2 = array;
        List<PracticeGeometryData3> list   = new();
        for (int i = 0; i < 4; i++)
        {
            float num4 = (i == 0 || i == 3 ? 1f : -1f) * (num  - num3);
            float num5 = (i < 2 ? 1f : -1f)            * (num2 - num3);
            for (int j = 0; j <= 4; j++)
            {
                Vector2 val = CreateVector2(90f * i     + 22.5f * j);
                list.Add(new PracticeGeometryData3(num4 + val.x * num3, num5 + val.y * num3, val.x, val.y, array2[j]));
            }

            Vector2 val2 = CreateVector2(90f          * (i + 1));
            list.Add(new PracticeGeometryData3(val2.x * num, val2.y * num2, val2.x, val2.y, 0.2f));
        }

        return list;
    }

    private static Vector3 GetX(PracticeGeometryData2 inputPracticeGeometryData2, PracticeGeometryData3 inputPracticeGeometryData3, float inputValue)
    {
        Vector3 val = new(inputPracticeGeometryData2.worldPosition2.x * inputValue, inputPracticeGeometryData2.worldPosition2.y, 0f);

        return new Vector3(inputPracticeGeometryData2.worldPosition.x * inputValue, inputPracticeGeometryData2.worldPosition.y, inputPracticeGeometryData2.worldPosition.z) + val * (inputPracticeGeometryData3.elapsedTime * inputPracticeGeometryData2.elapsedTime) + Vector3.forward * (inputPracticeGeometryData3.elapsedTime2 * inputPracticeGeometryData2.elapsedTime2);
    }

    private static Vector3 GetX2(PracticeGeometryData2 inputPracticeGeometryData2, PracticeGeometryData3 inputPracticeGeometryData3, float inputValue)
    {
        Vector3 val = new Vector3(inputPracticeGeometryData2.worldPosition2.x * inputValue, inputPracticeGeometryData2.worldPosition2.y, 0f) * (inputPracticeGeometryData3.elapsedTime3 / inputPracticeGeometryData2.elapsedTime) + Vector3.forward * (inputPracticeGeometryData3.elapsedTime4 / inputPracticeGeometryData2.elapsedTime2);

        return val.normalized;
    }

    private static float ComputePracticeGeometryValue2(PracticeGeometryData2 inputPracticeGeometryData2, PracticeGeometryData3 inputPracticeGeometryData3) => inputPracticeGeometryData3.elapsedTime5 * (1f - inputPracticeGeometryData2.elapsedTime3);

    private static void SetCount2(PracticeStrokeGraphic inputPracticeStrokeGraphic, float inputValue, float inputValue2, float inputValue3, float inputValue4, Vector3 inputPosition, float inputValue5)
    {
        List<(Vector2, float)> list                  = Add5(inputValue, inputValue2, inputValue3);
        Vector3                capturedWorldPosition = new(0f, 0f, inputValue4);
        Vector4                capturedVector4       = Clamp(inputPosition, 1f, 0f, inputValue5);
        for (int i = 0; i < list.Count; i++)
        {
            Vector3 val  = GetCentre(list[i],                    inputValue3, inputValue4);
            Vector3 val2 = GetCentre(list[(i + 1) % list.Count], inputValue3, inputValue4);
            Vector4 val3 = Clamp(inputPosition,                                                                                                1f, val2.y, inputValue5);
            inputPracticeStrokeGraphic.RunEncoder(capturedWorldPosition, val, val2, val2, inputPosition, capturedVector4, Clamp(inputPosition, 1f, val.y,  inputValue5), val3, val3);
        }
    }

    private static void SetCount3(PracticeStrokeGraphic inputPracticeStrokeGraphic, List<(Vector2 Centre, float Deg)> inputListVector2CentreFloatDeg, float inputValue, List<PracticeGeometryData> inputListPracticeGeometryData, bool inputEnabled)
    {
        int num = inputEnabled ? inputListVector2CentreFloatDeg.Count : inputListVector2CentreFloatDeg.Count - 1;
        for (int i = 0; i + 1 < inputListPracticeGeometryData.Count; i++)
        {
            for (int j = 0; j < num; j++)
            {
                (Vector2, float)     capturedVector2Float  = inputListVector2CentreFloatDeg[j];
                (Vector2, float)     capturedVector2Float2 = inputListVector2CentreFloatDeg[(j + 1) % inputListVector2CentreFloatDeg.Count];
                PracticeGeometryData @struct               = inputListPracticeGeometryData[i];
                PracticeGeometryData struct2               = inputListPracticeGeometryData[i + 1];
                Vector3              val                   = GetDeg(capturedVector2Float, @struct) + GetDeg(capturedVector2Float2, @struct) + GetDeg(capturedVector2Float, struct2) + GetDeg(capturedVector2Float2, struct2);
                Vector3              normalized            = val.normalized;
                Vector3              val2                  = ComputePracticeGeometryValue3(capturedVector2Float,  inputValue, @struct);
                Vector3              val3                  = ComputePracticeGeometryValue3(capturedVector2Float2, inputValue, @struct);
                Vector3              val4                  = ComputePracticeGeometryValue3(capturedVector2Float2, inputValue, struct2);
                Vector3              val5                  = ComputePracticeGeometryValue3(capturedVector2Float,  inputValue, struct2);
                inputPracticeStrokeGraphic.RunEncoder(val2, val3, val4, val5, normalized, Clamp(GetDeg(capturedVector2Float, @struct), @struct.elapsedTime5, val2.y, @struct.elapsedTime6), Clamp(GetDeg(capturedVector2Float2, @struct), @struct.elapsedTime5, val3.y, @struct.elapsedTime6), Clamp(GetDeg(capturedVector2Float2, struct2), struct2.elapsedTime5, val4.y, struct2.elapsedTime6), Clamp(GetDeg(capturedVector2Float, struct2), struct2.elapsedTime5, val5.y, struct2.elapsedTime6));
            }
        }
    }

    private static List<(Vector2 Centre, float Deg)> Add5(float inputValue, float inputValue2, float inputValue3)
    {
        List<(Vector2, float)> list = new();
        for (int i = 0; i < 4; i++)
        {
            Vector2 item = GetSign(90f * i + 45f, inputValue, inputValue2, inputValue3);
            for (int j = 0; j <= 8; j++)
            {
                list.Add((item, 90f * i + 45f * j / 4f));
            }
        }

        return list;
    }

    private static List<(Vector2 Centre, float Deg)> Add6(float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        List<(Vector2, float)> list  = new();
        Vector2                item  = GetSign(inputValue - 22.5f, inputValue2, inputValue3, inputValue4);
        Vector2                item2 = GetSign(inputValue + 22.5f, inputValue2, inputValue3, inputValue4);
        for (int i = 0; i <= 4; i++)
        {
            list.Add((item, inputValue - 45f + 45f * i / 4f));
        }

        for (int j = 0; j <= 4; j++)
        {
            list.Add((item2, inputValue + 45f * j / 4f));
        }

        return list;
    }

    private static Vector2 GetSign(float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        Vector2 val = CreateVector2(inputValue);

        return new Vector2(Mathf.Sign(val.x) * (inputValue2 - inputValue4), Mathf.Sign(val.y) * (inputValue3 - inputValue4));
    }

    private static Vector2 CreateVector2(float inputValue) => new(Mathf.Cos(inputValue * (MathF.PI / 180f)), Mathf.Sin(inputValue * (MathF.PI / 180f)));

    private static Vector3 GetCentre((Vector2 Centre, float Deg) inputVector2CentreFloatDeg, float inputValue, float inputValue2)
    {
        Vector2 val = inputVector2CentreFloatDeg.Centre + CreateVector2(inputVector2CentreFloatDeg.Deg) * inputValue;

        return new Vector3(val.x, val.y, inputValue2);
    }

    private static Vector3 ComputePracticeGeometryValue3((Vector2 Centre, float Deg) inputVector2CentreFloatDeg, float inputValue, PracticeGeometryData inputPracticeGeometryData) => GetCentre(inputVector2CentreFloatDeg, inputValue + inputPracticeGeometryData.elapsedTime, inputPracticeGeometryData.elapsedTime2);

    private static Vector3 GetDeg((Vector2 Centre, float Deg) inputVector2CentreFloatDeg, PracticeGeometryData inputPracticeGeometryData)
    {
        Vector2 val = CreateVector2(inputVector2CentreFloatDeg.Deg);

        return new Vector3(val.x * inputPracticeGeometryData.elapsedTime3, val.y * inputPracticeGeometryData.elapsedTime3, inputPracticeGeometryData.elapsedTime4);
    }

    private static void AppendInterpolatedSteps(float inputValue, float inputValue2, int inputIndex, ref PracticeGeometryData4 inputPracticeGeometryData4)
    {
        for (int i = 1; i <= inputIndex; i++)
        {
            inputPracticeGeometryData4.items.Add(Mathf.Lerp(inputValue, inputValue2, i / (float)inputIndex));
        }
    }

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);

    private struct PracticeGeometryData(float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5, float inputValue6)
    {
        public readonly float elapsedTime = inputValue;

        public readonly float elapsedTime2 = inputValue2;

        public readonly float elapsedTime3 = inputValue3;

        public readonly float elapsedTime4 = inputValue4;

        public readonly float elapsedTime5 = inputValue5;

        public readonly float elapsedTime6 = inputValue6;
    }

    private struct PracticeGeometryData2(Vector3 inputPosition, Vector3 inputPosition2, float inputValue, float inputValue2, float inputValue3)
    {
        public readonly Vector3 worldPosition = inputPosition;

        public readonly Vector3 worldPosition2 = inputPosition2;

        public readonly float elapsedTime = inputValue;

        public readonly float elapsedTime2 = inputValue2;

        public readonly float elapsedTime3 = inputValue3;
    }

    private struct PracticeGeometryData3(float inputValue, float inputValue2, float inputValue3, float inputValue4, float inputValue5)
    {
        public readonly float elapsedTime = inputValue;

        public readonly float elapsedTime2 = inputValue2;

        public readonly float elapsedTime3 = inputValue3;

        public readonly float elapsedTime4 = inputValue4;

        public readonly float elapsedTime5 = inputValue5;
    }

    [StructLayout(LayoutKind.Auto)]
    private struct PracticeGeometryData4
    {
        public List<float> items;
    }
}