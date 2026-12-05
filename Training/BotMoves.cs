using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Training;

public sealed class BotMoves
{
    private readonly List<Vector3[]> items = new();

    private readonly List<Quaternion[]> items2 = new();

    private readonly List<Vector3> items3 = new();

    private readonly List<Quaternion> items4 = new();

    private readonly List<float> items5 = new();

    public int Bones { get; private set; }

    public int Frames => items5.Count;

    public float Duration { get; private set; }

    public float Speed { get; private set; }

    private static Quaternion GetForward(Quaternion inputRotation)
    {
        Vector3 val = inputRotation * Vector3.forward;
        val.y = 0f;
        if (!(val.sqrMagnitude > 0.0001f))
        {
            return Quaternion.identity;
        }

        return Quaternion.LookRotation(val);
    }

    public static BotMoves FromClip(GhostClip clip)
    {
        if (clip != null && clip.Count >= 4 && clip.Bones != 0)
        {
            BotMoves botMoves = new()
            {
                    Bones = clip.Bones,
            };

            float num = 0f;
            for (int i = 0; i < clip.Count; i += 2)
            {
                Quaternion   val    = Quaternion.Inverse(GetForward(clip.HeadRot[i]));
                float        num2   = Mathf.Max(0.05f, clip.Scale[i]);
                Vector3[]    array  = new Vector3[clip.Bones];
                Quaternion[] array2 = new Quaternion[clip.Bones];
                for (int j = 0; j < clip.Bones; j++)
                {
                    array[j]  = val * (clip.BonePos[i * clip.Bones + j] - clip.Head[i]) / num2;
                    array2[j] = val                                                     * clip.BoneRot[i * clip.Bones + j];
                }

                botMoves.items.Add(array);
                botMoves.items2.Add(array2);
                botMoves.items3.Add(val * (clip.Face[i] - clip.Head[i]) / num2);
                botMoves.items4.Add(val                                 * clip.FaceRot[i]);
                botMoves.items5.Add(clip.T[i]);
                if (i >= 2)
                {
                    num += Vector3.Distance(clip.Head[i], clip.Head[i - 2]);
                }
            }

            botMoves.Duration = botMoves.items5[botMoves.items5.Count - 1] - botMoves.items5[0];
            if (botMoves.Duration < 0.3f)
            {
                return null;
            }

            botMoves.Speed = num / botMoves.Duration;

            return botMoves;
        }

        return null;
    }

    public static BotMoves FromPose(GhostSource src)
    {
        if (src != null && !AreEqual(src.Head, null) && src.Bones.Length != 0)
        {
            BotMoves botMoves = new()
            {
                    Bones = src.Bones.Length,
            };

            Quaternion   val    = Quaternion.Inverse(GetForward(GetRotation(src.Head)));
            float        num    = Mathf.Max(0.05f, src.Scale);
            Vector3[]    array  = new Vector3[botMoves.Bones];
            Quaternion[] array2 = new Quaternion[botMoves.Bones];
            for (int i = 0; i < botMoves.Bones; i++)
            {
                Transform capturedTargetTransform = src.Bones[i];
                array[i]  = AreDifferent(capturedTargetTransform, null) ? val * (GetPosition(capturedTargetTransform) - GetPosition(src.Head)) / num : Vector3.zero;
                array2[i] = AreDifferent(capturedTargetTransform, null) ? val                                                                  * GetRotation(capturedTargetTransform) : Quaternion.identity;
            }

            botMoves.items.Add(array);
            botMoves.items2.Add(array2);
            botMoves.items3.Add(AreDifferent(src.Face, null) ? val * (GetPosition(src.Face) - GetPosition(src.Head)) / num : Vector3.zero);
            botMoves.items4.Add(AreDifferent(src.Face, null) ? val                                                   * GetRotation(src.Face) : Quaternion.identity);
            botMoves.items5.Add(0f);
            botMoves.Duration = 0f;

            return botMoves;
        }

        return null;
    }

    public bool Lively(GhostSource src)
    {
        if (src != null && Frames >= 4 && src.Bones.Length == Bones)
        {
            int num  = GetLength(src, "head");
            int num2 = GetLength(src, "hand.L");
            int num3 = GetLength(src, "hand.R");
            if (num >= 0 && num2 >= 0 && num3 >= 0)
            {
                float num4  = 0f;
                int[] array = new int[2] { num2, num3, };
                foreach (int num5 in array)
                {
                    Vector3 val = Vector3.zero;
                    foreach (Vector3[] item in items)
                    {
                        val += item[num5];
                    }

                    val /= Frames;
                    foreach (Vector3[] item2 in items)
                    {
                        num4 = Mathf.Max(num4, Vector3.Distance(item2[num5], val));
                    }
                }

                foreach (Vector3[] item3 in items)
                {
                    if (!(item3[num].magnitude <= 0.4f))
                    {
                        return false;
                    }
                }

                return num4 > 0.15f;
            }

            return false;
        }

        return false;
    }

    private static int GetLength(GhostSource inputGhostSource, string inputText)
    {
        for (int i = 0; i < inputGhostSource.Bones.Length; i++)
        {
            Transform capturedTargetTransform = inputGhostSource.Bones[i];
            if (AreDifferent(capturedTargetTransform, null) && (AreEqual2(GetName(capturedTargetTransform), inputText) || StartsWith(GetName(capturedTargetTransform), BuildBotMovesText(inputText, "_"), StringComparison.Ordinal)))
            {
                return i;
            }
        }

        return -1;
    }

    internal Vector3[] ComputeBotMovesValue(int inputIndex) => items[inputIndex];

    internal Quaternion[] ComputeBotMovesValue2(int inputIndex) => items2[inputIndex];

    internal Vector3 ComputeBotMovesValue3(int inputIndex) => items3[inputIndex];

    internal Quaternion ComputeBotMovesValue4(int inputIndex) => items4[inputIndex];

    internal static int ComputeBotMovesValue5(GhostSource inputGhostSource, string inputText) => GetLength(inputGhostSource, inputText);

    public void Apply(float t, float scale, Transform[] bones, Vector3[] boneScale, Transform face, Vector3 faceScale)
    {
        int   i     = 0;
        int   index = 0;
        float num   = 0f;
        if (Frames > 1 && Duration > 0f)
        {
            float num2;
            for (num2 = items5[0] + Mathf.Repeat(t, Duration); i + 1 < Frames && !(items5[i + 1] > num2); i++) { }
            index = Mathf.Min(i + 1, Frames - 1);
            float num3 = items5[index] - items5[i];
            num = num3 > 0.0001f ? Mathf.Clamp01((num2 - items5[i]) / num3) : 0f;
        }

        int num4 = Mathf.Min(Bones, bones.Length);
        for (int j = 0; j < num4; j++)
        {
            SetLocalPosition(bones[j], Vector3.Lerp(items[i][j], items[index][j], num) * scale);
            SetLocalRotation(bones[j], Quaternion.Slerp(items2[i][j], items2[index][j], num));
            SetLocalScale(bones[j], boneScale[j] * scale);
        }

        if (AreDifferent(face, null))
        {
            SetLocalPosition(face, Vector3.Lerp(items3[i], items3[index], num) * scale);
            SetLocalRotation(face, Quaternion.Slerp(items4[i], items4[index], num));
            SetLocalScale(face, faceScale * scale);
        }
    }

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Quaternion GetRotation(Transform inputTransform) => inputTransform.rotation;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static bool AreEqual2(string inputText, string inputText2) => inputText == inputText2;

    private static string BuildBotMovesText(string inputText, string inputText2) => inputText + inputText2;

    private static bool StartsWith(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.StartsWith(inputText2, inputStringComparison);

    private static void SetLocalPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.localPosition = inputPosition;

    private static void SetLocalRotation(Transform inputTransform, Quaternion inputRotation) => inputTransform.localRotation = inputRotation;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;
}