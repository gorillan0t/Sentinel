using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Training;

public static class SlowMo
{
    public static readonly float[] Speeds;

    public static readonly string[] Names;

    private static float elapsedTime;

    static SlowMo()
    {
        float[] array = new float[4];
        array  = new[] { 1f, 0.75f, 0.5f, 0.300000012f, };
        Speeds = array;
        string[] array2 = new string[4];
        array2[0] = "OFF";
        array2[1] = "75%";
        array2[2] = "50%";
        array2[3] = "30%";
        Names     = array2;
    }

    public static int Pick { get; set; }

    public static bool Active { get; private set; }

    public static float Factor
    {
        get
        {
            if (!Active)
            {
                return 1f;
            }

            return Speeds[Mathf.Clamp(Pick, 0, Speeds.Length - 1)];
        }
    }

    public static string Label => Names[Mathf.Clamp(Pick, 0, Names.Length - 1)];

    public static void Tick(bool allowed)
    {
        float num = allowed ? Speeds[Mathf.Clamp(Pick, 0, Speeds.Length - 1)] : 1f;
        if (num >= 0.999f)
        {
            Restore();

            return;
        }

        if (!Active)
        {
            elapsedTime = GetFixedDeltaTime();
            Active      = true;
        }

        if (Mathf.Abs(GetTimeScale() - num) > 0.0001f)
        {
            SetTimeScale(num);
        }

        float num2 = elapsedTime * num;
        if (!(Mathf.Abs(GetFixedDeltaTime() - num2) <= 1E-06f))
        {
            SetFixedDeltaTime(num2);
        }
    }

    public static void Restore()
    {
        if (Active)
        {
            SetTimeScale(1f);
            SetFixedDeltaTime(elapsedTime);
            Active = false;
        }
    }

    private static float GetFixedDeltaTime() => Time.fixedDeltaTime;

    private static float GetTimeScale() => Time.timeScale;

    private static void SetTimeScale(float inputValue) => Time.timeScale = inputValue;

    private static void SetFixedDeltaTime(float inputValue) => Time.fixedDeltaTime = inputValue;

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);
}