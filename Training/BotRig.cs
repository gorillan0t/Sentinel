using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public sealed class BotRig
{

    private const float elapsedTime = 0.15f;

    private readonly BotRigHelper[] class13Array;

    private readonly Quaternion[] quaternionArray;

    private readonly Quaternion[] quaternionArray2;

    private readonly int selectedIndex2;

    private readonly int selectedIndex3;

    private readonly Quaternion targetRotation;

    private readonly Vector3[] vector3Array;

    private readonly Vector3[] vector3Array2;

    private readonly Vector3 worldPosition;

    private BotRig(int inputIndex, int inputIndex2, int inputIndex3, Vector3[] inputVector3Array, Quaternion[] inputQuaternionArray, Vector3[] inputVector3Array2, Quaternion[] inputQuaternionArray2, BotRigHelper[] inputBotRigHelperArray, Vector3 inputPosition, Quaternion inputRotation)
    {
        Bones            = inputIndex;
        selectedIndex2   = inputIndex2;
        selectedIndex3   = inputIndex3;
        vector3Array     = inputVector3Array;
        quaternionArray  = inputQuaternionArray;
        vector3Array2    = inputVector3Array2;
        quaternionArray2 = inputQuaternionArray2;
        class13Array     = inputBotRigHelperArray;
        worldPosition    = inputPosition;
        targetRotation   = inputRotation;
    }

    public int Bones { get; }

    public static BotRig From(GhostSource src)
    {
        BotMoves botMoves     = BotMoves.FromPose(src);
        Mesh     capturedMesh = AreDifferent(src?.Skin, null) ? GetSharedMesh(src.Skin) : null;
        if (botMoves != null && !AreEqual(capturedMesh, null))
        {
            Matrix4x4[] array = GetBindposes(capturedMesh);
            int         bones = botMoves.Bones;
            if (array == null || array.Length != bones)
            {
                return null;
            }

            int num  = BotMoves.ComputeBotMovesValue5(src, "body");
            int num2 = BotMoves.ComputeBotMovesValue5(src, "head");
            if (num >= 0 && num2 >= 0)
            {
                Vector3[]    array2 = new Vector3[bones];
                Quaternion[] array3 = new Quaternion[bones];
                for (int i = 0; i < bones; i++)
                {
                    Matrix4x4 inverse = array[i].inverse;
                    array2[i] = inverse.GetColumn(3);
                    array3[i] = inverse.rotation;
                }

                Vector3[]    array4 = botMoves.ComputeBotMovesValue(0);
                Quaternion[] array5 = botMoves.ComputeBotMovesValue2(0);
                float        num3   = Vector3.Distance(array2[num2], array2[num]);
                float        num4   = num3 > 0.0001f ? Vector3.Distance(array4[num2], array4[num]) / num3 : 1f;
                Quaternion   val    = array5[num] * Quaternion.Inverse(array3[num]);
                Vector3[]    array6 = new Vector3[bones];
                Quaternion[] array7 = new Quaternion[bones];
                for (int j = 0; j < bones; j++)
                {
                    array6[j] = array4[num] + val * (array2[j] - array2[num]) * num4;
                    array7[j] = val * array3[j];
                }

                BotRigHelper[] array8 = new BotRigHelper[2];
                int            num5   = 0;
                while (true)
                {
                    if (num5 < 2)
                    {
                        string capturedDisplayText = num5 == 0 ? "L" : "R";
                        BotRigHelper @class = new()
                        {
                                selectedIndex  = BotMoves.ComputeBotMovesValue5(src, BuildBotRigText("shoulder.",  capturedDisplayText)),
                                selectedIndex2 = BotMoves.ComputeBotMovesValue5(src, BuildBotRigText("upper_arm.", capturedDisplayText)),
                                selectedIndex3 = BotMoves.ComputeBotMovesValue5(src, BuildBotRigText("forearm.",   capturedDisplayText)),
                                selectedIndex4 = BotMoves.ComputeBotMovesValue5(src, BuildBotRigText("hand.",      capturedDisplayText)),
                                elapsedTime    = num5 == 0 ? -1f : 1f,
                        };

                        if (@class.selectedIndex2 < 0 || @class.selectedIndex3 < 0 || @class.selectedIndex4 < 0)
                        {
                            break;
                        }

                        string text = BuildBotRigText(".", capturedDisplayText);
                        for (int k = 0; k < bones; k++)
                        {
                            Transform capturedTargetTransform = src.Bones[k];
                            if (!AreEqual(capturedTargetTransform, null) && k != @class.selectedIndex && k != @class.selectedIndex2 && k != @class.selectedIndex3 && (GetContains(GetName(capturedTargetTransform), BuildBotRigText(text, "_")) || GetEndsWith(GetName(capturedTargetTransform), text, StringComparison.Ordinal)))
                            {
                                @class.items.Add(k);
                            }
                        }

                        @class.elapsedTime2 = Vector3.Distance(array6[@class.selectedIndex3], array6[@class.selectedIndex2]);
                        @class.elapsedTime3 = Vector3.Distance(array6[@class.selectedIndex4], array6[@class.selectedIndex3]);
                        array8[num5]        = @class;
                        num5++;

                        continue;
                    }

                    return new BotRig(bones, num2, num, array4, array5, array6, array7, array8, botMoves.ComputeBotMovesValue3(0), botMoves.ComputeBotMovesValue4(0));
                }

                return null;
            }

            return null;
        }

        return null;
    }

    public void Pose(Motion m, Input i, float dt, Vector3[] pos, Quaternion[] rot, out Vector3 facePos, out Quaternion faceRot)
    {
        BotRigData capturedBotRigData = default;
        capturedBotRigData.motion      = m;
        capturedBotRigData.elapsedTime = dt;
        Style style = capturedBotRigData.motion.Style ?? Style.Default;
        if (capturedBotRigData.motion.random == null)
        {
            capturedBotRigData.motion.random = CreateRandom(style.Seed);
        }

        Vector3 val       = new(i.Velocity.x, 0f, i.Velocity.z);
        float   magnitude = val.magnitude;
        float   num       = Mathf.Clamp(i.Ground, 0.3f, 3f);
        capturedBotRigData.motion.Clock += capturedBotRigData.elapsedTime;
        float num2 = Mathf.Clamp(0.3f + 0.07f * magnitude, 0.32f, 0.72f)         * style.Stride;
        float num3 = (0f - Mathf.Clamp(0.05f + 0.03f * magnitude, 0.05f, 0.24f)) * style.Stride;
        float num4 = Mathf.Clamp(0.16f + 0.06f * magnitude, 0.18f, 0.5f)         * style.Raise;
        float num5 = (0.26f + 0.015f * magnitude)                                * style.Width;
        bool  flag = style.Offset < 0.12f;
        float num6 = Mathf.Clamp((0f - i.TurnRate) * 0.04f, -10f, 10f);
        float num7 = 0f;
        float num8;
        if (i.Climbing)
        {
            num8 = 6f;
        }
        else
        {
            num8 = !i.Grounded ? Mathf.Lerp(14f, 2f, Mathf.InverseLerp(-4f, 4f, i.Velocity.y)) * style.Lean : Mathf.Clamp(3f + 2.2f * magnitude, 3f, 16f) * style.Lean;
        }

        if (!i.Grounded || i.Climbing)
        {
            if (i.Climbing)
            {
                capturedBotRigData.motion.Phase += (Mathf.Abs(i.Velocity.y) / 0.9f + 0.2f) * capturedBotRigData.elapsedTime;
            }
            else
            {
                capturedBotRigData.motion.Phase += 1.5f * capturedBotRigData.elapsedTime;
            }
        }
        else
        {
            float num9 = magnitude * 0.5f / Mathf.Max(0.25f, num2 - num3) * style.Tempo;
            capturedBotRigData.motion.Phase += (Mathf.Min(num9, 3.4f) + (magnitude < 0.5f ? 0.2f : 0f)) * capturedBotRigData.elapsedTime;
            num7                            =  0.03f                                                    * Mathf.Clamp01(magnitude / 3f) * (0.5f - 0.5f * Mathf.Cos(capturedBotRigData.motion.Phase * MathF.PI * (flag ? 2f : 4f)));
        }

        if (i.SinceLand < 0.25f)
        {
            num7 -= 0.07f * (1f - i.SinceLand / 0.25f);
        }

        if (i.SinceJump < 0.1f)
        {
            num7 -= 0.05f;
        }

        if (!capturedBotRigData.motion.Started)
        {
            capturedBotRigData.motion.Lean = num8;
            capturedBotRigData.motion.Roll = num6;
            capturedBotRigData.motion.Bob  = num7;
        }

        capturedBotRigData.motion.Lean = Mathf.Lerp(capturedBotRigData.motion.Lean, num8, GetExp(8f,  ref capturedBotRigData));
        capturedBotRigData.motion.Roll = Mathf.Lerp(capturedBotRigData.motion.Roll, num6, GetExp(6f,  ref capturedBotRigData));
        capturedBotRigData.motion.Bob  = Mathf.Lerp(capturedBotRigData.motion.Bob,  num7, GetExp(20f, ref capturedBotRigData));
        float num10 = 0f;
        float num11 = 5f;
        if (i.Look.HasValue)
        {
            Vector3 val2 = i.Look.Value - vector3Array[selectedIndex2];
            num10 = Mathf.Atan2(val2.x, val2.z) * 57.29578f;
            float   y    = val2.y;
            Vector2 val3 = new(val2.x, val2.z);
            num11 = Mathf.Clamp((0f - Mathf.Atan2(y, val3.magnitude)) * 57.29578f, -30f, 30f);
        }
        else if (i.Climbing)
        {
            num11 = -35f;
        }
        else if (magnitude > 0.5f)
        {
            num10 = 0.6f * Mathf.Atan2(val.x, val.z) * 57.29578f;
            num11 = 8f;
        }

        if (!i.Focus && !i.Climbing)
        {
            if (capturedBotRigData.motion.Clock >= capturedBotRigData.motion.NextGlance)
            {
                capturedBotRigData.motion.GlanceYaw   = (GetNextDouble(capturedBotRigData.motion.random) < 0.5 ? -1f : 1f) * ComputeBotRigValue(30f, 85f, ref capturedBotRigData);
                capturedBotRigData.motion.GlancePitch = ComputeBotRigValue(-15f, 10f, ref capturedBotRigData);
                capturedBotRigData.motion.GlanceUntil = capturedBotRigData.motion.Clock + ComputeBotRigValue(0.45f, 1.1f, ref capturedBotRigData);
                capturedBotRigData.motion.NextGlance  = capturedBotRigData.motion.Clock + ComputeBotRigValue(1.4f, 4f, ref capturedBotRigData) / Mathf.Max(0.2f, style.Glances);
            }

            if (capturedBotRigData.motion.Clock < capturedBotRigData.motion.GlanceUntil)
            {
                num10 = i.Look.HasValue ? Mathf.Lerp(num10, capturedBotRigData.motion.GlanceYaw, 0.6f) : capturedBotRigData.motion.GlanceYaw;
                num11 = capturedBotRigData.motion.GlancePitch;
            }
        }
        else
        {
            capturedBotRigData.motion.GlanceUntil = -1f;
        }

        num10 = Mathf.Clamp(Mathf.DeltaAngle(0f, num10), -80f, 80f);
        float num12 = Mathf.Clamp(num10 * 0.5f,  -38f, 38f);
        float num13 = Mathf.Clamp(num10 - num12, -40f, 40f);
        if (!capturedBotRigData.motion.Started)
        {
            capturedBotRigData.motion.Twist     = num12;
            capturedBotRigData.motion.LookYaw   = num13;
            capturedBotRigData.motion.LookPitch = num11;
        }

        capturedBotRigData.motion.Twist      = Mathf.Lerp(capturedBotRigData.motion.Twist,      num12,                      GetExp(5f, ref capturedBotRigData));
        capturedBotRigData.motion.LookYaw    = Mathf.Lerp(capturedBotRigData.motion.LookYaw,    num13,                      GetExp(7f, ref capturedBotRigData));
        capturedBotRigData.motion.LookPitch  = Mathf.Lerp(capturedBotRigData.motion.LookPitch,  num11,                      GetExp(6f, ref capturedBotRigData));
        capturedBotRigData.motion.ReachBlend = Mathf.Lerp(capturedBotRigData.motion.ReachBlend, i.Reach.HasValue ? 1f : 0f, GetExp(8f, ref capturedBotRigData));
        Quaternion val4  = Quaternion.AngleAxis(capturedBotRigData.motion.Twist, Vector3.up) * Quaternion.AngleAxis(capturedBotRigData.motion.Roll, Vector3.forward) * Quaternion.AngleAxis(capturedBotRigData.motion.Lean, Vector3.right);
        float      num14 = 0f;
        if (i.Grounded && !i.Climbing)
        {
            num14 = Mathf.Max(0f, 0.15f + style.Tall - ((val4 * vector3Array[selectedIndex3]).y + num));
        }

        capturedBotRigData.motion.Lift = capturedBotRigData.motion.Started ? Mathf.Lerp(capturedBotRigData.motion.Lift, num14, GetExp(6f, ref capturedBotRigData)) : num14;
        Vector3 val5 = Vector3.up * (capturedBotRigData.motion.Bob + capturedBotRigData.motion.Lift);
        for (int j = 0; j < Bones; j++)
        {
            pos[j] = val4 * vector3Array[j] + val5;
            rot[j] = val4 * quaternionArray[j];
        }

        float      num15 = 2.5f                                                                                                  * Mathf.Clamp01(magnitude / 4f) * Mathf.Sin(capturedBotRigData.motion.Phase * MathF.PI * (flag ? 2f : 4f));
        Quaternion val6  = Quaternion.AngleAxis(capturedBotRigData.motion.Twist + capturedBotRigData.motion.LookYaw, Vector3.up) * Quaternion.AngleAxis(capturedBotRigData.motion.LookPitch + 0.2f * capturedBotRigData.motion.Lean + num15, Vector3.right);
        Vector3    val7  = val4 * vector3Array[selectedIndex2] + val5;
        pos[selectedIndex2] = val7;
        rot[selectedIndex2] = val6 * quaternionArray[selectedIndex2];
        facePos             = val7 + val6 * (worldPosition - vector3Array[selectedIndex2]);
        faceRot             = val6 * targetRotation;
        Vector3 val8  = magnitude > 0.5f ? val / magnitude : Vector3.forward;
        Vector3 val9  = Vector3.Cross(Vector3.up, val8);
        Vector3 val10 = new(i.Wall.x, 0f, i.Wall.z);
        val10 = val10.sqrMagnitude > 0.001f ? val10.normalized : Vector3.forward;
        Vector3 val11 = Vector3.Cross(Vector3.up, val10);
        int     num16 = !i.Reach.HasValue || i.Reach.Value.x >= 0f ? 1 : 0;
        for (int k = 0; k < 2; k++)
        {
            BotRigHelper @class = class13Array[k];
            float        field  = @class.elapsedTime;
            float        num17;
            if (k != 0)
            {
                num17 = i.Climbing ? 0.5f : style.Offset;
            }
            else
            {
                num17 = 0f;
            }

            float   num18               = Mathf.Repeat(capturedBotRigData.motion.Phase + num17, 1f);
            float   capturedElapsedTime = 25f;
            Vector3 val12;
            if (!i.Climbing)
            {
                if (!i.Grounded)
                {
                    if (i.SinceJump < 0.12f)
                    {
                        val12 = new Vector3(field * 0.3f, 0f - Mathf.Min(num, 0.65f), -0.18f);
                    }
                    else if (i.Velocity.y > 0f)
                    {
                        float num19 = Mathf.Clamp01(i.Velocity.y                                                                                                                                                  / 3f);
                        val12 = Vector3.Lerp(new Vector3(field * 0.45f, -0.25f, 0.3f), new Vector3(field * 0.4f, 0.12f, 0.42f), num19) + Vector3.up * 0.05f * Mathf.Sin((capturedBotRigData.motion.Phase + num17) * MathF.PI * 4f);
                    }
                    else
                    {
                        val12 = new Vector3(field * 0.36f, 0f - Mathf.Min(num, 0.7f), 0.45f);
                    }

                    capturedElapsedTime = 12f;
                }
                else if (magnitude < 0.5f)
                {
                    val12               = new Vector3(field * 0.32f * style.Width, 0f - num + 0.02f, 0.22f + 0.03f * Mathf.Sin((capturedBotRigData.motion.Phase + num17) * MathF.PI * 2f));
                    capturedElapsedTime = 10f;
                }
                else
                {
                    float num20 = 0f - num + 0.02f;
                    float num21;
                    if (num18 < 0.5f)
                    {
                        num21 = Mathf.Lerp(num2, num3, num18 / 0.5f);
                    }
                    else
                    {
                        float num22 = (num18 - 0.5f) / 0.5f;
                        num21 =  Mathf.Lerp(num3, num2, Mathf.SmoothStep(0f, 1f, num22));
                        num20 += num4 * Mathf.Sin(Mathf.Pow(num22, 0.75f) * MathF.PI);
                    }

                    val12 = val8 * num21 + val9 * (field * num5) + Vector3.up * num20;
                }
            }
            else
            {
                float num23 = num18 < 0.5f ? Mathf.Lerp(-0.25f, 0.45f, Mathf.SmoothStep(0f, 1f, num18 / 0.5f)) : Mathf.Lerp(0.45f, -0.25f, (num18 - 0.5f) / 0.5f);
                float num24 = num18 < 0.5f ? 0.1f                              * Mathf.Sin(num18 / 0.5f * MathF.PI) : 0f;
                val12               = val10 * (0.42f - num24) + val11 * (field * 0.26f) + Vector3.up * num23;
                capturedElapsedTime = 18f;
            }

            if (k == num16 && i.Reach.HasValue && capturedBotRigData.motion.ReachBlend > 0.01f)
            {
                val12 = Vector3.Lerp(val12, i.Reach.Value, capturedBotRigData.motion.ReachBlend);
            }

            capturedBotRigData.motion.Hands[k] = capturedBotRigData.motion.Started ? Vector3.Lerp(capturedBotRigData.motion.Hands[k], val12, GetExp(capturedElapsedTime, ref capturedBotRigData)) : val12;
            ClampState(@class, val4, val5, capturedBotRigData.motion.Hands[k], pos, rot);
        }

        capturedBotRigData.motion.Started = true;
    }

    private void ClampState(BotRigHelper inputBotRigHelper, Quaternion inputRotation, Vector3 inputPosition, Vector3 inputPosition2, Vector3[] inputVector3Array, Quaternion[] inputQuaternionArray)
    {
        if (inputBotRigHelper.selectedIndex >= 0)
        {
            inputVector3Array[inputBotRigHelper.selectedIndex]    = inputRotation * vector3Array[inputBotRigHelper.selectedIndex] + inputPosition;
            inputQuaternionArray[inputBotRigHelper.selectedIndex] = inputRotation * quaternionArray[inputBotRigHelper.selectedIndex];
        }

        Vector3 val    = inputRotation * vector3Array[inputBotRigHelper.selectedIndex2] + inputPosition;
        Vector3 val2   = inputRotation * (vector3Array2[inputBotRigHelper.selectedIndex3] - vector3Array2[inputBotRigHelper.selectedIndex2]);
        Vector3 val3   = inputRotation * (vector3Array2[inputBotRigHelper.selectedIndex4] - vector3Array2[inputBotRigHelper.selectedIndex3]);
        float   field  = inputBotRigHelper.elapsedTime2;
        float   field2 = inputBotRigHelper.elapsedTime3;
        Vector3 val4   = inputPosition2 - val;
        float   num    = Mathf.Clamp(val4.magnitude, Mathf.Abs(field - field2) + 0.01f, (field + field2) * 0.98f);
        Vector3 val5   = val4.sqrMagnitude > 1E-06f ? val4.normalized : Vector3.down;
        Vector3 val6   = new(inputBotRigHelper.elapsedTime * 0.8f, 0.1f, -0.6f);
        val6 -= val5 * Vector3.Dot(val6, val5);
        val6 =  val6.sqrMagnitude > 1E-06f ? val6.normalized : Vector3.back;
        float      num2  = (field * field - field2 * field2 + num * num) / (2f * num);
        Vector3    val7  = val              + val5 * num2 + val6 * Mathf.Sqrt(Mathf.Max(0f, field * field - num2 * num2));
        Vector3    val8  = val + val5 * num - val7;
        Vector3    val9  = val7             + val8.normalized * field2;
        Quaternion val10 = Quaternion.FromToRotation(val2, val7 - val);
        Quaternion val11 = Quaternion.FromToRotation(val3, val9 - val7);
        inputVector3Array[inputBotRigHelper.selectedIndex2]    = val;
        inputQuaternionArray[inputBotRigHelper.selectedIndex2] = val10 * inputRotation * quaternionArray2[inputBotRigHelper.selectedIndex2];
        inputVector3Array[inputBotRigHelper.selectedIndex3]    = val7;
        inputQuaternionArray[inputBotRigHelper.selectedIndex3] = val11 * inputRotation * quaternionArray2[inputBotRigHelper.selectedIndex3];
        Vector3 val12 = inputRotation * vector3Array2[inputBotRigHelper.selectedIndex4];
        foreach (int item in inputBotRigHelper.items)
        {
            inputVector3Array[item]    = val9 + val11 * (inputRotation * vector3Array2[item] - val12);
            inputQuaternionArray[item] = val11 * inputRotation * quaternionArray2[item];
        }
    }

    private static float ComputeBotRigValue(float inputValue, float inputValue2, ref BotRigData inputBotRigData) => inputValue + (float)GetNextDouble(inputBotRigData.motion.random) * (inputValue2 - inputValue);

    private static float GetExp(float inputValue, ref BotRigData inputBotRigData) => 1f - Mathf.Exp((0f - inputValue) * inputBotRigData.elapsedTime);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Mesh GetSharedMesh(SkinnedMeshRenderer inputSkinnedMeshRenderer) => inputSkinnedMeshRenderer.sharedMesh;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Matrix4x4[] GetBindposes(Mesh inputMesh) => inputMesh.bindposes;

    private static string BuildBotRigText(string inputText, string inputText2) => inputText + inputText2;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static bool GetContains(string inputText, string inputText2) => inputText.Contains(inputText2);

    private static bool GetEndsWith(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.EndsWith(inputText2, inputStringComparison);

    private static Random CreateRandom(int inputIndex) => new(inputIndex);

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    public struct Input
    {
        public Vector3 Velocity;

        public float Ground;

        public bool Grounded;

        public bool Climbing;

        public Vector3 Wall;

        public float SinceJump;

        public float SinceLand;

        public Vector3? Look;

        public bool Focus;

        public Vector3? Reach;

        public float TurnRate;
    }

    public sealed class Style
    {

        public static readonly Style Default = new();

        public float Glances = 1f;

        public float Lean = 1f;

        public string Name = "hands in turn";

        public float Offset = 0.5f;

        public float Raise = 1f;

        public int Seed;

        public float Stride = 1f;

        public float Tall;

        public float Tempo = 1f;

        public float Width = 1f;

        public static Style Pick(Random rng)
        {
            StyleData capturedStyleData = default;
            capturedStyleData.random = rng;
            Style style = new()
            {
                    Seed = GetNext(capturedStyleData.random),
            };

            double num = GetNextDouble(capturedStyleData.random);
            if (num >= 0.55)
            {
                if (num >= 0.8)
                {
                    style.Offset = ComputeStyleValue(0.2f, 0.3f, ref capturedStyleData);
                    style.Name   = "gallop";
                }
                else
                {
                    style.Offset = ComputeStyleValue(0f, 0.06f, ref capturedStyleData);
                    style.Name   = "both hands";
                }
            }
            else
            {
                style.Offset = ComputeStyleValue(0.45f, 0.55f, ref capturedStyleData);
                style.Name   = "hands in turn";
            }

            style.Stride  = ComputeStyleValue(0.85f, 1.2f,  ref capturedStyleData);
            style.Width   = ComputeStyleValue(0.85f, 1.25f, ref capturedStyleData);
            style.Raise   = ComputeStyleValue(0.8f,  1.35f, ref capturedStyleData);
            style.Tempo   = ComputeStyleValue(0.9f,  1.15f, ref capturedStyleData);
            style.Lean    = ComputeStyleValue(0.5f,  1.3f,  ref capturedStyleData);
            style.Tall    = ComputeStyleValue(0f,    0.06f, ref capturedStyleData);
            style.Glances = ComputeStyleValue(0.6f,  1.5f,  ref capturedStyleData);

            return style;
        }

        private static float ComputeStyleValue(float inputValue, float inputValue2, ref StyleData inputStyleData) => inputValue + (float)GetNextDouble(inputStyleData.random) * (inputValue2 - inputValue);

        internal static int GetNext(Random inputRandom) => inputRandom.Next();

        internal static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

        [StructLayout(LayoutKind.Auto)]
        private struct StyleData
        {
            public Random random;
        }
    }

    public sealed class Motion
    {

        public readonly Vector3[] Hands = new Vector3[2];

        public float Bob;

        public float Clock;

        public float GlancePitch;

        public float GlanceUntil = -1f;

        public float GlanceYaw;

        public float Lean;

        public float Lift;

        public float LookPitch;

        public float LookYaw;

        public float NextGlance = 1f;
        public float Phase;

        internal Random random;

        public float ReachBlend;

        public float Roll;

        public bool Started;

        public Style Style = Style.Default;

        public float Twist;
    }

    private sealed class BotRigHelper
    {

        public readonly List<int> items = new();

        public float elapsedTime;

        public float elapsedTime2;

        public float elapsedTime3;
        public int   selectedIndex;

        public int selectedIndex2;

        public int selectedIndex3;

        public int selectedIndex4;
    }

    [StructLayout(LayoutKind.Auto)]
    private struct BotRigData
    {
        public Motion motion;

        public float elapsedTime;
    }
}