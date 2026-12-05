using System;
using System.Collections;
using System.Collections.Generic;
using GorillaLocomotion;
using GorillaNetworking;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public static class MapSpots
{

    private const float elapsedTime = 30f;

    private const float elapsedTime2 = 1.5f;

    private const float elapsedTime3 = 8f;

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

    public static List<Bounds> JoinZones(float scale = 1f, float margin = 3f)
    {
        List<Bounds> list = new();
        try
        {
            GorillaNetworkJoinTrigger[] array = Object.FindObjectsOfType<GorillaNetworkJoinTrigger>();
            for (int i = 0; i < array.Length; i++)
            {
                Collider[] componentsInChildren = array[i].GetComponentsInChildren<Collider>(true);
                for (int j = 0; j < componentsInChildren.Length; j++)
                {
                    Bounds item = GetBounds(componentsInChildren[j]);
                    item.Expand(2f * margin * scale);
                    list.Add(item);
                }
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildMapSpotsText("Training: couldn't look for the room-join triggers: ", GetMessage(exception)));
        }

        return list;
    }

    public static List<Bounds> PathZones(float scale = 1f) => JoinZones(scale, 1f);

    private static bool GetContains(Vector3 inputPosition, List<Bounds> inputListBounds)
    {
        foreach (Bounds item in inputListBounds)
        {
            Bounds current = item;
            if (current.Contains(inputPosition))
            {
                return true;
            }
        }

        return false;
    }

    public static bool Crosses(Vector3 a, Vector3 b, List<Bounds> zones)
    {
        float num = Vector3.Distance(a, b);
        if (num >= 0.001f)
        {
            Ray   val  = new(a, b - a);
            float num2 = default;
            foreach (Bounds zone in zones)
            {
                Bounds current = zone;
                if (!current.Contains(a) && current.IntersectRay(val, out num2) && !(num2 > num))
                {
                    return true;
                }
            }

            return false;
        }

        return false;
    }

    public static List<Vector3> Find(Vector3 from, float scale, Random rng, Options o)
    {
        List<Vector3> list          = new();
        List<Bounds>  capturedItems = JoinZones(scale);
        List<Bounds>  zones         = PathZones(scale);
        List<Vector3> list2 = new()
                { from, };

        List<float> list3 = new()
                { 0f, };

        List<float> list4             = new();
        bool        capturedIsEnabled = GetQueriesHitBackfaces();
        SetQueriesHitBackfaces(true);
        try
        {
            int        num                  = SelectedIndex;
            float      num2                 = 30f          * scale;
            float      num3                 = o.MaxFromYou * scale;
            float      capturedElapsedTime  = 1.5f         * scale;
            float      capturedElapsedTime2 = 8f           * scale;
            float      num4                 = 0f;
            int        num5                 = o.Want * 20;
            RaycastHit wallHit              = default;
            RaycastHit groundHit            = default;
            for (int i = 0; i < num5; i++)
            {
                if (list.Count >= o.Want)
                {
                    break;
                }

                if (i % 40 == 0 && list2.Count > 4)
                {
                    list4.Clear();
                    list4.AddRange(list3);
                    list4.Sort();
                    num4 = list4[(int)(list4.Count * 0.75f)];
                }

                double num6  = GetNextDouble(rng);
                int    index = GetNext(rng, list2.Count);
                if (num6 < 0.45 && list2.Count > 4)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        if (list3[index] >= num4)
                        {
                            break;
                        }

                        index = GetNext(rng, list2.Count);
                    }
                }
                else if (num6 < 0.7)
                {
                    index = list2.Count - 1 - Mathf.Min(list2.Count - 1, GetNext(rng, 8));
                }

                Vector3 val  = list2[index];
                float   num7 = (float)(GetNextDouble(rng)                                   * Math.PI * 2.0);
                float   num8 = Mathf.Lerp(-15f, 25f, (float)GetNextDouble(rng)) * (MathF.PI / 180f);
                Vector3 val2 = new(Mathf.Cos(num7) * Mathf.Cos(num8), Mathf.Sin(num8), Mathf.Sin(num7) * Mathf.Cos(num8));
                float   num9 = GetRaycast(val, val2, ref wallHit, num2, num, (QueryTriggerInteraction)1) ? wallHit.distance - 0.6f * scale : num2;
                if (num9 < 2f * scale)
                {
                    continue;
                }

                Vector3 val3 = val  + val2 * Mathf.Lerp(num9 * 0.4f, num9, (float)GetNextDouble(rng));
                Vector3 val4 = val3 - from;
                if (!(val4.sqrMagnitude > num3 * num3) && !Crosses(val, val3, zones) && GetRaycast(val3, Vector3.down, ref groundHit, capturedElapsedTime2, num, (QueryTriggerInteraction)1) && !(Vector3.Dot(groundHit.normal, Vector3.down) > 0f) && !(groundHit.normal.y < 0.35f))
                {
                    float   num10 = Mathf.Lerp(o.MinHeight, o.MaxHeight, (float)GetNextDouble(rng)) * scale;
                    Vector3 val5  = groundHit.point + Vector3.up * Mathf.Min(num10, val3.y - groundHit.point.y);
                    if (val5.y - groundHit.point.y < o.MinHeight * scale)
                    {
                        val5 = groundHit.point + Vector3.up * o.MinHeight * scale;
                    }

                    if ((!(val5.y > val3.y) || !GetLinecast(val3, val5, num, (QueryTriggerInteraction)1)) && !GetCount(val5, list, capturedElapsedTime) && !GetContains(val5, capturedItems) && !GetCheckSphere(val5, o.Clearance * scale, num, (QueryTriggerInteraction)1) && !GetUp(val5, num))
                    {
                        list.Add(val5);
                        list2.Add(val5);
                        list3.Add(Vector3.Distance(val5, from));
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

    public static List<Vector3> Spread(List<Vector3> pool, int count, Vector3? you = null)
    {
        List<Vector3> list = new();
        if (pool.Count != 0 && count > 0)
        {
            float[] array = new float[pool.Count];
            Vector3 val;
            for (int i = 0; i < pool.Count; i++)
            {
                int   num = i;
                float num2;
                if (!you.HasValue)
                {
                    num2 = float.MaxValue;
                }
                else
                {
                    val  = pool[i] - you.Value;
                    num2 = val.sqrMagnitude;
                }

                array[num] = num2;
            }

            bool[] array2 = new bool[pool.Count];
            while (list.Count < count && list.Count < pool.Count)
            {
                int num3 = -1;
                for (int j = 0; j < pool.Count; j++)
                {
                    if (!array2[j] && (num3 < 0 || array[j] > array[num3]))
                    {
                        num3 = j;
                    }
                }

                if (num3 < 0)
                {
                    break;
                }

                array2[num3] = true;
                Vector3 val2 = pool[num3];
                list.Add(val2);
                for (int k = 0; k < pool.Count; k++)
                {
                    int   num4 = k;
                    float num5 = array[k];
                    val         = pool[k] - val2;
                    array[num4] = Mathf.Min(num5, val.sqrMagnitude);
                }
            }

            return list;
        }

        return list;
    }

    public static List<Vector3> Tour(Vector3 start, List<Vector3> spots)
    {
        List<Bounds>  zones = PathZones();
        List<Vector3> list  = new(spots);
        List<Vector3> list2 = new();
        Vector3       val   = start;
        while (list.Count > 0)
        {
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                if (num >= 0)
                {
                    Vector3 val2         = list[i] - val;
                    float   sqrMagnitude = val2.sqrMagnitude;
                    val2 = list[num] - val;
                    if (!(sqrMagnitude < val2.sqrMagnitude))
                    {
                        continue;
                    }
                }

                if (!Crosses(val, list[i], zones))
                {
                    num = i;
                }
            }

            if (num < 0)
            {
                break;
            }

            val = list[num];
            list2.Add(val);
            list.RemoveAt(num);
        }

        return list2;
    }

    public static List<Vector3> Course(Vector3 start, List<Vector3> pool, int count)
    {
        List<Vector3> list = Tour(start, Spread(pool, count, start));
        for (int i = 1; i <= 4; i++)
        {
            if (list.Count >= count)
            {
                break;
            }

            if (pool.Count <= count)
            {
                break;
            }

            list = Tour(start, Spread(pool, count + i, start));
        }

        if (list.Count > count)
        {
            list.RemoveRange(count, list.Count - count);
        }

        return list;
    }

    public static float Length(Vector3 start, IList<Vector3> points)
    {
        float                num        = 0f;
        Vector3              val        = start;
        IEnumerator<Vector3> enumerator = points.GetEnumerator();
        try
        {
            while (MoveNext(enumerator))
            {
                Vector3 current = enumerator.Current;
                num += Vector3.Distance(val, current);
                val =  current;
            }

            return num;
        }
        finally
        {
            if (enumerator != null)
            {
                Dispose(enumerator);
            }
        }
    }

    private static bool GetCount(Vector3 inputPosition, List<Vector3> inputListVector3, float inputValue)
    {
        float num  = inputValue * inputValue;
        int   num2 = 0;
        while (true)
        {
            if (num2 < inputListVector3.Count)
            {
                Vector3 val = inputListVector3[num2] - inputPosition;
                if (!(val.sqrMagnitude >= num))
                {
                    break;
                }

                num2++;

                continue;
            }

            return false;
        }

        return true;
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

        int        num                = 0;
        RaycastHit capturedRaycastHit = default;
        while (true)
        {
            if (num < array.Length)
            {
                Vector3 val = array[num];
                if (GetRaycast(inputPosition, val, ref capturedRaycastHit, 30f, inputIndex, (QueryTriggerInteraction)1) && !(Vector3.Dot(capturedRaycastHit.normal, val) <= 0.01f))
                {
                    break;
                }

                num++;

                continue;
            }

            return false;
        }

        return true;
    }

    private static GTPlayer GetInstance() => GTPlayer.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Bounds GetBounds(Collider inputCollider) => inputCollider.bounds;

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildMapSpotsText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static bool GetQueriesHitBackfaces() => Physics.queriesHitBackfaces;

    private static void SetQueriesHitBackfaces(bool inputEnabled) => Physics.queriesHitBackfaces = inputEnabled;

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static int GetNext(Random inputRandom, int inputIndex) => inputRandom.Next(inputIndex);

    private static bool GetRaycast(Vector3 inputPosition, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, out inputRaycastHit, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static bool GetLinecast(Vector3 inputPosition, Vector3 inputPosition2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Linecast(inputPosition, inputPosition2, inputIndex, inputQueryTriggerInteraction);

    private static bool GetCheckSphere(Vector3 inputPosition, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.CheckSphere(inputPosition, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static bool MoveNext(IEnumerator inputIEnumerator) => inputIEnumerator.MoveNext();

    private static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();

    public sealed class Options
    {
        public float Clearance = 0.4f;

        public float MaxFromYou = 150f;

        public float MaxHeight = 2.2f;

        public float MinHeight = 0.5f;

        public int Want = 300;
    }
}