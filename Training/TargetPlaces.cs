using System;
using System.Collections;
using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public static class TargetPlaces
{
    private static int SelectedIndex
    {
        get
        {
            if (!AreDifferent(GetInstance(), null))
            {
                return -1;
            }

            return GetInstance().locomotionEnabledLayers.value;
        }
    }

    public static List<Vector3> Around(Vector3 centre, int count, float reach, float radius, float scale, Random rng, IList<Vector3> avoid, float minFromCentre = 1.8f)
    {
        List<Vector3> list              = new();
        bool          capturedIsEnabled = GetQueriesHitBackfaces();
        SetQueriesHitBackfaces(true);
        try
        {
            int        num       = SelectedIndex;
            float      num2      = Mathf.Max(1.4f, radius * 6f) * scale;
            float      num3      = radius * 2f + 0.4f * scale;
            float      num4      = minFromCentre * scale;
            float      num5      = reach         * scale;
            int        num6      = count         * 80;
            RaycastHit wallHit   = default;
            RaycastHit groundHit = default;
            for (int i = 0; i < num6; i++)
            {
                if (list.Count >= count)
                {
                    break;
                }

                float   capturedElapsedTime = i < num6                                                     / 2 ? num2 : Mathf.Max(num3, num2 * 0.55f);
                float   num7                = (float)(GetNextDouble(rng)                                   * Math.PI * 2.0);
                float   num8                = Mathf.Lerp(-20f, 35f, (float)GetNextDouble(rng)) * (MathF.PI / 180f);
                Vector3 val                 = new(Mathf.Cos(num7) * Mathf.Cos(num8), Mathf.Sin(num8), Mathf.Sin(num7) * Mathf.Cos(num8));
                float   num9                = GetRaycast(centre, val, ref wallHit, num5, num, (QueryTriggerInteraction)1) ? wallHit.distance - 0.5f * scale : num5;
                if (num9 < num4)
                {
                    continue;
                }

                Vector3 val2 = centre + val * Mathf.Lerp(num4, num9, Mathf.Sqrt((float)GetNextDouble(rng)));
                if (GetRaycast(val2, Vector3.down, ref groundHit, 8f * scale, num, (QueryTriggerInteraction)1) && !(Vector3.Dot(groundHit.normal, Vector3.down) > 0f) && !(groundHit.normal.y < 0.35f))
                {
                    float   num10 = Mathf.Lerp(0.5f, 2.2f, (float)GetNextDouble(rng)) * scale;
                    Vector3 val3  = groundHit.point + Vector3.up * Mathf.Min(num10, val2.y - groundHit.point.y);
                    if (val3.y - groundHit.point.y < 0.35f * scale)
                    {
                        val3 = groundHit.point + Vector3.up * 0.35f * scale;
                    }

                    if (!GetCheckSphere(val3, radius + 0.12f * scale, num, (QueryTriggerInteraction)1) && !GetLinecast(centre, val3, num, (QueryTriggerInteraction)1) && !GetUp(val3, num) && !GetEnumerator(val3, list, capturedElapsedTime) && (avoid == null || !GetEnumerator(val3, avoid, capturedElapsedTime)))
                    {
                        list.Add(val3);
                    }
                }
            }
        }
        finally
        {
            SetQueriesHitBackfaces(capturedIsEnabled);
        }

        return list;
    }

    public static Vector3 InReach(Transform head, float scale, Random rng)
    {
        Vector3 val = GetForward(head);
        val.y = 0f;
        val   = val.sqrMagnitude > 0.0001f ? val.normalized : Vector3.forward;
        Vector3 val2 = Vector3.Cross(Vector3.up, val);
        float   num  = Mathf.Lerp(-60f, 60f, (float)GetNextDouble(rng)) * (MathF.PI / 180f);
        float   num2 = Mathf.Lerp(-30f, 15f, (float)GetNextDouble(rng)) * (MathF.PI / 180f);
        Vector3 val3 = (val * Mathf.Cos(num) + val2 * Mathf.Sin(num)) * Mathf.Cos(num2) + Vector3.up * Mathf.Sin(num2);
        float   num3 = Mathf.Lerp(0.45f, 0.7f, (float)GetNextDouble(rng)) * scale;

        return GetPosition(head) + val3 * num3 - Vector3.up * 0.1f * scale;
    }

    private static bool GetEnumerator(Vector3 inputPosition, IList<Vector3> inputIListVector3, float inputValue)
    {
        IEnumerator<Vector3> enumerator = inputIListVector3.GetEnumerator();
        try
        {
            while (MoveNext(enumerator))
            {
                Vector3 val = enumerator.Current - inputPosition;
                if (!(val.sqrMagnitude >= inputValue * inputValue))
                {
                    return true;
                }
            }
        }
        finally
        {
            if (enumerator != null)
            {
                Dispose(enumerator);
            }
        }

        return false;
    }

    public static bool InsideSomething(Vector3 spot)
    {
        bool capturedIsEnabled = GetQueriesHitBackfaces();
        SetQueriesHitBackfaces(true);
        try
        {
            return GetUp(spot, SelectedIndex) || GetCheckSphere(spot, 0.1f, SelectedIndex, (QueryTriggerInteraction)1);
        }
        finally
        {
            SetQueriesHitBackfaces(capturedIsEnabled);
        }
    }

    private static bool GetUp(Vector3 inputPosition, int inputIndex)
    {
        Vector3[] array = new Vector3[6]
        {
                Vector3.up,
                Vector3.down,
                Vector3.left,
                Vector3.right,
                Vector3.forward,
                Vector3.back,
        };

        RaycastHit capturedRaycastHit = default;
        foreach (Vector3 val in array)
        {
            if (GetRaycast(inputPosition, val, ref capturedRaycastHit, 30f, inputIndex, (QueryTriggerInteraction)1) && !(Vector3.Dot(capturedRaycastHit.normal, val) <= 0.01f))
            {
                return true;
            }
        }

        return false;
    }

    private static GTPlayer GetInstance() => GTPlayer.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static bool GetQueriesHitBackfaces() => Physics.queriesHitBackfaces;

    private static void SetQueriesHitBackfaces(bool inputEnabled) => Physics.queriesHitBackfaces = inputEnabled;

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static bool GetRaycast(Vector3 inputPosition, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, out inputRaycastHit, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static bool GetCheckSphere(Vector3 inputPosition, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.CheckSphere(inputPosition, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static bool GetLinecast(Vector3 inputPosition, Vector3 inputPosition2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Linecast(inputPosition, inputPosition2, inputIndex, inputQueryTriggerInteraction);

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static bool MoveNext(IEnumerator inputIEnumerator) => inputIEnumerator.MoveNext();

    private static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();
}