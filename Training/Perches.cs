using System;
using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public static class Perches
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

    public static List<Perch> Find(List<Vector3> ground, float scale, Random rng, int want = 500, float minHeight = 1.6f, float maxHeight = 16f, float top = 18f)
    {
        List<Perch> list = new();
        if (ground != null && ground.Count != 0)
        {
            bool capturedIsEnabled = GetQueriesHitBackfaces();
            SetQueriesHitBackfaces(false);
            try
            {
                int              num       = SelectedIndex;
                List<RaycastHit> list2     = new();
                int              num2      = want * 12;
                RaycastHit       groundHit = default;
                RaycastHit       perchHit  = default;
                for (int i = 0; i < num2; i++)
                {
                    if (list.Count >= want)
                    {
                        break;
                    }

                    Vector3 val = ground[GetNext(rng, ground.Count)];
                    if (!GetRaycast(val, Vector3.down, ref groundHit, 3f * scale, num, (QueryTriggerInteraction)1))
                    {
                        continue;
                    }

                    float   y    = groundHit.point.y;
                    float   num3 = (float)(GetNextDouble(rng) * Math.PI * 2.0);
                    float   num4 = (float)GetNextDouble(rng) * 3f * scale;
                    Vector3 val2 = val + new Vector3(Mathf.Cos(num3) * num4, top * scale, Mathf.Sin(num3) * num4);
                    list2.Clear();
                    Vector3 capturedWorldPosition = val2;
                    for (int j = 0; j < 12; j++)
                    {
                        if (!GetRaycast(capturedWorldPosition, Vector3.down, ref perchHit, 40f * scale, num, (QueryTriggerInteraction)1))
                        {
                            break;
                        }

                        list2.Add(perchHit);
                        capturedWorldPosition = perchHit.point - Vector3.up * 0.05f * scale;
                    }

                    if (list2.Count < 2)
                    {
                        continue;
                    }

                    for (int k = 0; k < list2.Count; k++)
                    {
                        RaycastHit val3 = list2[k];
                        if (val3.normal.y < 0.6f)
                        {
                            continue;
                        }

                        float num5 = val3.point.y - y;
                        if (!(num5 < minHeight * scale) && !(num5 > maxHeight * scale))
                        {
                            Vector3 val4 = val3.point + Vector3.up * 0.45f * scale;
                            if (!GetCount(val4, list, 1.2f * scale) && !GetCheckSphere(val4, 0.28f * scale, num, (QueryTriggerInteraction)1) && GetEuler(val4, scale, num) >= 3)
                            {
                                Perch item = new()
                                {
                                        At     = val4,
                                        Height = num5 / scale,
                                };

                                Bounds  val5 = GetBounds(val3.collider);
                                Vector3 size = val5.size;
                                item.Size = size.magnitude / scale;
                                item.Name = GetName(val3.collider);
                                list.Add(item);
                            }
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

        return list;
    }

    private static int GetEuler(Vector3 inputPosition, float inputValue, int inputIndex)
    {
        int        num                = 0;
        RaycastHit capturedRaycastHit = default;
        for (int i = 0; i < 8; i++)
        {
            Vector3 capturedWorldPosition = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
            if (!GetSphereCast(inputPosition, 0.2f * inputValue, capturedWorldPosition, ref capturedRaycastHit, 1.5f * inputValue, inputIndex, (QueryTriggerInteraction)1))
            {
                num++;
            }
        }

        return num;
    }

    private static bool GetCount(Vector3 inputPosition, List<Perch> inputListPerch, float inputValue)
    {
        float num = inputValue * inputValue;
        for (int i = 0; i < inputListPerch.Count; i++)
        {
            Vector3 val = inputListPerch[i].At - inputPosition;
            if (!(val.sqrMagnitude >= num))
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

    private static int GetNext(Random inputRandom, int inputIndex) => inputRandom.Next(inputIndex);

    private static bool GetRaycast(Vector3 inputPosition, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, out inputRaycastHit, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static bool GetCheckSphere(Vector3 inputPosition, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.CheckSphere(inputPosition, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static Bounds GetBounds(Collider inputCollider) => inputCollider.bounds;

    private static string GetName(Object inputUnityObject) => inputUnityObject.name;

    private static bool GetSphereCast(Vector3 inputPosition, float inputValue, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.SphereCast(inputPosition, inputValue, inputPosition2, out inputRaycastHit, inputValue2, inputIndex, inputQueryTriggerInteraction);

    public struct Perch
    {
        public Vector3 At;

        public float Height;

        public float Size;

        public string Name;
    }
}