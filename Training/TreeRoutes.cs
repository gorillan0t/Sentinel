using System;
using System.Collections;
using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public static class TreeRoutes
{

    public static readonly Kind[] Kinds = new Kind[6]
    {
            new()
            {
                    Name      = "Platform tour",
                    Steps     = 10,
                    ForkEvery = 4,
                    MinGap    = 2f,
                    MaxGap    = 4.6f,
                    MaxRise   = 2f,
                    MaxDrop   = 3f,
                    MinHeight = 1.2f,
                    MaxHeight = 10f,
                    Climb     = -0.05f,
                    Onwards   = 1.6f,
            },
            new()
            {
                    Name      = "Far side",
                    Steps     = 11,
                    ForkEvery = 3,
                    MinGap    = 2.5f,
                    MaxGap    = 6f,
                    MaxRise   = 2.8f,
                    MaxDrop   = 3.6f,
                    MinHeight = 2f,
                    MaxHeight = 18f,
                    Climb     = 0.05f,
                    Onwards   = 1.6f,
            },
            new()
            {
                    Name      = "Long jumps",
                    Steps     = 8,
                    ForkEvery = 4,
                    MinGap    = 4.6f,
                    MaxGap    = 7.6f,
                    MaxRise   = 0.9f,
                    MaxDrop   = 2.6f,
                    MinHeight = 2f,
                    MaxHeight = 14f,
                    Climb     = 0f,
                    Onwards   = 1.2f,
            },
            new()
            {
                    Name      = "Big gaps",
                    Steps     = 10,
                    ForkEvery = 3,
                    MinGap    = 3.2f,
                    MaxGap    = 6f,
                    MaxRise   = 2.2f,
                    MaxDrop   = 3.2f,
                    MinHeight = 2.5f,
                    MaxHeight = 13f,
                    Climb     = 0.1f,
            },
            new()
            {
                    Name      = "Canopy run",
                    Steps     = 12,
                    ForkEvery = 3,
                    MinGap    = 3.5f,
                    MaxGap    = 7.5f,
                    MaxRise   = 2.6f,
                    MaxDrop   = 3.6f,
                    MinHeight = 3f,
                    MaxHeight = 16f,
                    Climb     = 0.15f,
            },
            new()
            {
                    Name      = "Climb to the top",
                    Steps     = 14,
                    ForkEvery = 0,
                    MinGap    = 1.2f,
                    MaxGap    = 3.6f,
                    MaxRise   = 3f,
                    MaxDrop   = 0.6f,
                    MinHeight = 1.2f,
                    MaxHeight = 32f,
                    Climb     = 0.25f,
                    Onwards   = 0.2f,
                    FromTop   = true,
            },
    };

    private static readonly string[] stringArray = new string[6] { "Tree house tour", "West side", "Long jumps", "Big gaps", "Canopy run", "Tallest tree", };

    private static readonly Vector3 worldPosition = new(-54.5f, 2.6f, -64.2f);

    private static readonly Vector3[][] vector3ArrayArray = new Vector3[10][]
    {
            new Vector3[1] { CreateVector3(-54.18f, 7.41f, -66.66f), },
            new Vector3[1] { CreateVector3(-54.69f, 8.22f, -72.15f), },
            new Vector3[1] { CreateVector3(-50.11f, 6.96f, -72.77f), },
            new Vector3[1] { CreateVector3(-47.49f, 7.86f, -75.12f), },
            new Vector3[1] { CreateVector3(-42.25f, 8.57f, -73.65f), },
            new Vector3[1] { CreateVector3(-41.13f, 7.32f, -68.87f), },
            new Vector3[2]
            {
                    CreateVector3(-37.37f, 8.54f, -68.31f),
                    CreateVector3(-36.78f, 8.68f, -71.02f),
            },
            new Vector3[1] { CreateVector3(-34.74f, 6.39f, -69.84f), },
            new Vector3[1] { CreateVector3(-35.78f, 6.99f, -74.66f), },
            new Vector3[2]
            {
                    CreateVector3(-39.44f, 7.76f, -78.13f),
                    CreateVector3(-35.09f, 9.18f, -76.91f),
            },
    };

    private static readonly Vector3[][] vector3ArrayArray2 = new Vector3[12][]
    {
            new Vector3[1] { CreateVector3(-54.09f, 7.68f, -64.69f), },
            new Vector3[1] { CreateVector3(-53.45f, 6.8f,  -68.75f), },
            new Vector3[1] { CreateVector3(-54.69f, 8.22f, -72.15f), },
            new Vector3[2]
            {
                    CreateVector3(-47.64f, 9.07f,  -73.4f),
                    CreateVector3(-48.34f, 10.59f, -71.37f),
            },
            new Vector3[1] { CreateVector3(-43.76f, 11.22f, -68.94f), },
            new Vector3[1] { CreateVector3(-43.65f, 11.3f,  -63.47f), },
            new Vector3[2]
            {
                    CreateVector3(-41.49f, 9.69f, -60.22f),
                    CreateVector3(-43.51f, 8.99f, -57.79f),
            },
            new Vector3[1] { CreateVector3(-40.03f, 8.25f, -53.95f), },
            new Vector3[1] { CreateVector3(-34.53f, 8.05f, -50.87f), },
            new Vector3[2]
            {
                    CreateVector3(-30.14f, 10.01f, -54.47f),
                    CreateVector3(-28.3f,  9.94f,  -52.46f),
            },
            new Vector3[1] { CreateVector3(-32.6f,  10.61f, -57.13f), },
            new Vector3[1] { CreateVector3(-29.36f, 9.37f,  -63f), },
    };

    private static readonly Vector3[][] vector3ArrayArray3 = new Vector3[12][]
    {
            new Vector3[1] { CreateVector3(-54.35f, 8.22f,  -72.41f), },
            new Vector3[1] { CreateVector3(-54.57f, 7.43f,  -68.42f), },
            new Vector3[1] { CreateVector3(-50.64f, 7.35f,  -67.49f), },
            new Vector3[1] { CreateVector3(-49.77f, 6.1f,   -65.03f), },
            new Vector3[1] { CreateVector3(-46.34f, 6.72f,  -64.37f), },
            new Vector3[1] { CreateVector3(-43.43f, 7.07f,  -61.47f), },
            new Vector3[1] { CreateVector3(-43.92f, 9.01f,  -57.39f), },
            new Vector3[1] { CreateVector3(-46.1f,  10.53f, -55.59f), },
            new Vector3[1] { CreateVector3(-48.9f,  10.44f, -52.61f), },
            new Vector3[1] { CreateVector3(-51.15f, 11.31f, -50.99f), },
            new Vector3[1] { CreateVector3(-54.22f, 11.25f, -50f), },
            new Vector3[1] { CreateVector3(-57.09f, 9.25f,  -48.13f), },
    };

    private static readonly Vector3[][] vector3ArrayArray4 = new Vector3[11][]
    {
            new Vector3[1] { CreateVector3(-73.7f,  8.13f,  -61.59f), },
            new Vector3[1] { CreateVector3(-72.34f, 9.54f,  -64.43f), },
            new Vector3[1] { CreateVector3(-71.75f, 12.05f, -61.14f), },
            new Vector3[1] { CreateVector3(-74.05f, 12.48f, -58.26f), },
            new Vector3[1] { CreateVector3(-78.03f, 9.04f,  -55.74f), },
            new Vector3[1] { CreateVector3(-79.51f, 10.56f, -51.63f), },
            new Vector3[1] { CreateVector3(-76.77f, 13.05f, -49.3f), },
            new Vector3[1] { CreateVector3(-75.84f, 11.42f, -46.3f), },
            new Vector3[1] { CreateVector3(-71.61f, 13.01f, -46.48f), },
            new Vector3[1] { CreateVector3(-66.05f, 12.62f, -46.46f), },
            new Vector3[1] { CreateVector3(-63.96f, 15.32f, -42.62f), },
    };

    private static readonly Vector3[][] vector3ArrayArray5 = new Vector3[6][]
    {
            new Vector3[1] { CreateVector3(-62.64f, 14.4f,  -43.42f), },
            new Vector3[1] { CreateVector3(-57.09f, 13.79f, -48.13f), },
            new Vector3[1] { CreateVector3(-52.3f,  11.45f, -50.47f), },
            new Vector3[2]
            {
                    CreateVector3(-46.11f, 11.14f, -50.29f),
                    CreateVector3(-47.63f, 12.3f,  -47.6f),
            },
            new Vector3[1] { CreateVector3(-40.66f, 11.89f, -46.94f), },
            new Vector3[1] { CreateVector3(-39.92f, 10.67f, -41.64f), },
    };

    private static readonly Vector3[][] vector3ArrayArray6 = new Vector3[12][]
    {
            new Vector3[1] { CreateVector3(-80.77f, 12.26f, -51.06f), },
            new Vector3[1] { CreateVector3(-79.31f, 12.54f, -50.61f), },
            new Vector3[1] { CreateVector3(-80.99f, 13.83f, -50.93f), },
            new Vector3[1] { CreateVector3(-83.17f, 15.57f, -50.44f), },
            new Vector3[1] { CreateVector3(-80.63f, 17.66f, -49.01f), },
            new Vector3[1] { CreateVector3(-78.3f,  19.51f, -49.93f), },
            new Vector3[1] { CreateVector3(-75.65f, 20.24f, -48.46f), },
            new Vector3[1] { CreateVector3(-74.67f, 22.51f, -46.57f), },
            new Vector3[1] { CreateVector3(-74.72f, 24.1f,  -47.71f), },
            new Vector3[1] { CreateVector3(-73.68f, 26.03f, -49.53f), },
            new Vector3[1] { CreateVector3(-72.82f, 26.08f, -46.2f), },
            new Vector3[1] { CreateVector3(-72.27f, 26.34f, -45.11f), },
    };

    private static readonly Vector3[][][] vector3ArrayArrayArray = new Vector3[6][][] { vector3ArrayArray3, vector3ArrayArray4, vector3ArrayArray5, vector3ArrayArray, vector3ArrayArray2, vector3ArrayArray6, };

    public static readonly Vector3[][] ForestVia = new Vector3[6][]
    {
            new Vector3[4]
            {
                    CreateVector3(-56f, 0f, -73f),
                    CreateVector3(-46f, 0f, -66f),
                    CreateVector3(-50f, 0f, -55f),
                    CreateVector3(-60f, 0f, -50f),
            },
            new Vector3[4]
            {
                    CreateVector3(-74f,   0f, -61f),
                    CreateVector3(-74.5f, 0f, -54f),
                    CreateVector3(-68f,   0f, -46f),
                    CreateVector3(-62f,   0f, -40f),
            },
            new Vector3[4]
            {
                    CreateVector3(-64f, 0f, -42f),
                    CreateVector3(-54f, 0f, -46f),
                    CreateVector3(-44f, 0f, -48f),
                    CreateVector3(-36f, 0f, -44f),
            },
            null,
            null,
            new Vector3[1] { CreateVector3(-76.5f, 0f, -48.5f), },
    };

    private static readonly Dictionary<(int, int), TreeRoute[]> entriesByKey = new();

    private static Kind kind;

    static TreeRoutes() { }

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

    private static Vector3 CreateVector3(float inputValue, float inputValue2, float inputValue3) => new(inputValue, inputValue2, inputValue3);

    public static bool InForest(Vector3 you) => Vector3.Distance(you, worldPosition) < 60f;

    public static (float Gold, float Silver, float Bronze) Par(TreeRoute r, float scale)
    {
        if (r == null)
        {
            return (Gold: 0f, Silver: 0f, Bronze: 0f);
        }

        float num = 0.9f * r.Steps.Count + r.Length / Mathf.Max(0.2f, scale) / 6.5f;
        num = Mathf.Round(num * 2f) / 2f;

        return (Gold: num, Silver: Mathf.Round(num * 1.35f), Bronze: Mathf.Round(num * 1.9f));
    }

    public static int Medal(TreeRoute r, float time, float scale)
    {
        if (r != null && time > 0f)
        {
            (float, float, float) tuple = Par(r, scale);
            if (!(time > tuple.Item1 + 0.005f))
            {
                return 3;
            }

            if (!(time <= tuple.Item2 + 0.005f))
            {
                return time <= tuple.Item3 + 0.005f ? 1 : 0;
            }

            return 2;
        }

        return 0;
    }

    public static string ForestName(int index) => stringArray[Mathf.Clamp(index, 0, stringArray.Length - 1)];

    public static string PlaceFor(Vector3 you)
    {
        if (InForest(you))
        {
            return "forest";
        }

        return BuildTreeRoutesText("area", Mathf.FloorToInt(you.x / 60f).ToString(), "_", Mathf.FloorToInt(you.z / 60f).ToString());
    }

    public static TreeRoute For(int index, Vector3 you, float scale, out string place)
    {
        index = Mathf.Clamp(index, 0, Kinds.Length - 1);
        if (InForest(you) && vector3ArrayArrayArray[index] != null)
        {
            place = "forest";
            TreeRoute treeRoute = new();
            treeRoute.Name = stringArray[index];
            treeRoute.Steps.AddRange(vector3ArrayArrayArray[index]);

            return treeRoute;
        }

        (int, int) key = (Mathf.FloorToInt(you.x / 60f), Mathf.FloorToInt(you.z / 60f));
        place = BuildTreeRoutesText("area", key.Item1.ToString(), "_", key.Item2.ToString());
        if (!entriesByKey.TryGetValue(key, out TreeRoute[] value))
        {
            Random rng = CreateRandom(key.Item1 * 7919 + key.Item2);
            List<Perches.Perch> perches = Perches.Find(MapSpots.Find(you, scale, rng, new MapSpots.Options
            {
                    Clearance  = 0.5f,
                    MinHeight  = 0.6f,
                    MaxHeight  = 1.2f,
                    MaxFromYou = 45f,
                    Want       = 300,
            }), scale, rng, 700);

            value = new TreeRoute[Kinds.Length];
            for (int i = 0; i < Kinds.Length; i++)
            {
                value[i] = Build(perches, you, Kinds[i], CreateRandom(100 + i), scale);
            }

            entriesByKey[key] = value;
        }

        return value[index];
    }

    private static int GetForkEvery(Kind inputKind)
    {
        if (inputKind.ForkEvery <= 0)
        {
            return 0;
        }

        return Mathf.Max(1, inputKind.Steps / inputKind.ForkEvery - 1);
    }

    public static TreeRoute Build(List<Perches.Perch> perches, Vector3 start, Kind kind, Random rng, float scale = 1f, Vector3[] via = null)
    {
        List<Perches.Perch> list = perches.FindAll(inputPerch => inputPerch.Height >= kind.MinHeight && inputPerch.Height <= kind.MaxHeight);
        if (list.Count >= 3)
        {
            Kind kind2 = kind;
            if (!kind.FromTop)
            {
                Vector3 worldPosition = via == null || via.Length == 0 ? start : via[0];
                List<Perches.Perch> list2 = list.FindAll(inputPerch =>
                                                         {
                                                             return GetX(inputPerch.At - worldPosition) < 25f * scale;
                                                         });

                Dictionary<Vector3, float> entriesByKey = new();
                foreach (Perches.Perch item in list2)
                {
                    entriesByKey[item.At] = GetX(item.At - worldPosition) + 4f * (float)GetNextDouble(rng);
                }

                list2.Sort((inputPerch, inputPerch2) =>
                           {
                               return entriesByKey[inputPerch.At].CompareTo(entriesByKey[inputPerch2.At]);
                           });

                TreeRoutesHelper2 @class = new()
                {
                        perch         = list,
                        kind          = kind2,
                        random        = rng,
                        elapsedTime   = scale,
                        selectedIndex = 30000,
                        worldPosition = start,
                        vector3Array  = via,
                };

                @class.RunEncoder();
                bool capturedIsEnabled = GetQueriesHitBackfaces();
                SetQueriesHitBackfaces(true);
                try
                {
                    foreach (Perches.Perch item2 in list2)
                    {
                        if (@class.selectedIndex > 0)
                        {
                            List<Vector3[]> list3 = new();
                            list3.Add(new Vector3[1] { item2.At, });
                            List<Vector3[]> capturedItems = list3;
                            @class.GetEnumeratorResult(capturedItems);
                            if (@class.items != null && @class.items.Count >= kind2.Steps && GetLength(@class.items) >= GetForkEvery(kind2) && @class.CheckTreeRoutesHelper2State(@class.items))
                            {
                                break;
                            }

                            continue;
                        }

                        break;
                    }
                }
                finally
                {
                    SetQueriesHitBackfaces(capturedIsEnabled);
                }

                if (@class.items != null && @class.items.Count >= 3)
                {
                    TreeRoute treeRoute = new();
                    treeRoute.Name = kind.Name;
                    treeRoute.Steps.AddRange(@class.items);

                    return treeRoute;
                }

                return null;
            }

            return FindAll(list, start, kind, rng, scale);
        }

        return null;
    }

    private static List<int> Add(TreeRoutesHelper inputTreeRoutesHelper, int inputIndex, Func<int, bool> inputFuncIntBool, HashSet<int> inputHashSetInt, float inputValue)
    {
        int     count  = inputTreeRoutesHelper.perch.Count;
        float[] array  = new float[count];
        int[]   array2 = new int[count];
        for (int i = 0; i < count; i++)
        {
            array[i]  = float.MaxValue;
            array2[i] = -1;
        }

        SortedSet<(float, int)> sortedSet = new();
        array[inputIndex] = 0f;
        sortedSet.Add((0f, inputIndex));
        int num2;
        while (true)
        {
            if (sortedSet.Count <= 0)
            {
                return null;
            }

            float num;
            (num, num2) = sortedSet.Min;
            sortedSet.Remove(sortedSet.Min);
            if (num > array[num2])
            {
                continue;
            }

            if (num2 != inputIndex && inputFuncIntBool(num2))
            {
                break;
            }

            foreach (int item in inputTreeRoutesHelper.AddResult(num2))
            {
                if (!inputHashSetInt.Contains(item))
                {
                    float num3 = 1f + GetDistance(inputTreeRoutesHelper.perch[num2].At, inputTreeRoutesHelper.perch[item].At, inputValue);
                    if (num + num3 < array[item])
                    {
                        array[item]  = num + num3;
                        array2[item] = num2;
                        sortedSet.Add((array[item], item));
                    }
                }
            }
        }

        List<int> list = new();
        for (int num4 = num2; num4 != inputIndex; num4 = array2[num4])
        {
            list.Add(num4);
        }

        list.Reverse();

        return list;
    }

    private static float GetDistance(Vector3 inputPosition, Vector3 inputPosition2, float inputValue)
    {
        if (kind == null)
        {
            return 0f;
        }

        float num  = Vector3.Distance(inputPosition, inputPosition2) / inputValue;
        float num2 = (kind.MinGap + kind.MaxGap)                     * 0.5f;

        return 0.12f * Mathf.Abs(num - num2);
    }

    public static TreeRoute Along(List<Perches.Perch> perches, Kind kind, Vector3[] via, float scale = 1f)
    {
        List<Perches.Perch> perch = perches.FindAll(inputPerch => inputPerch.Height >= kind.MinHeight && inputPerch.Height <= kind.MaxHeight);
        if (perch.Count >= 3 && via != null && via.Length >= 2)
        {
            TreeRoutesHelper @class = new(perch, kind, scale);
            kind = kind;
            bool capturedIsEnabled = GetQueriesHitBackfaces();
            SetQueriesHitBackfaces(true);
            try
            {
                List<int> list = new();
                for (int num = 0; num < perch.Count; num++)
                {
                    if (GetX(perch[num].At - via[0]) < 6f * scale)
                    {
                        list.Add(num);
                    }
                }

                list.Sort((inputIndex, inputIndex2) =>
                          {
                              return GetX(perch[inputIndex].At - via[0]).CompareTo(GetX(perch[inputIndex2].At - via[0]));
                          });

                List<int> list2 = null;
                int       num2  = 0;
                foreach (int item in list)
                {
                    List<int> list3 = new()
                            { item, };

                    HashSet<int> hashSet = new()
                            { item, };

                    int num3 = 1;
                    for (int num4 = 1; num4 < via.Length; num4++)
                    {
                        Vector3 worldPosition = via[num4];
                        List<int> list4 = Add(@class, list3[list3.Count - 1], inputIndex =>
                                                                              {
                                                                                  return GetX(perch[inputIndex].At - worldPosition) < 5f * scale;
                                                                              }, hashSet, scale);

                        if (list4 == null)
                        {
                            break;
                        }

                        num3++;
                        foreach (int item2 in list4)
                        {
                            list3.Add(item2);
                            for (int num5 = 0; num5 < perch.Count; num5++)
                            {
                                Vector3 val = perch[num5].At - perch[item2].At;
                                if (val.sqrMagnitude < 4f * scale * scale)
                                {
                                    hashSet.Add(num5);
                                }
                            }
                        }
                    }

                    if (num3 > num2 && list3.Count >= 4)
                    {
                        num2  = num3;
                        list2 = list3;
                    }

                    if (num3 == via.Length)
                    {
                        break;
                    }
                }

                if (list2 == null)
                {
                    return null;
                }

                TreeRoute treeRoute = new()
                {
                        Name = kind.Name,
                };

                foreach (int item3 in list2)
                {
                    treeRoute.Steps.Add(new Vector3[1] { perch[item3].At, });
                }

                Add2(treeRoute, @class, list2, kind, scale);

                return treeRoute;
            }
            finally
            {
                SetQueriesHitBackfaces(capturedIsEnabled);
                kind = null;
            }
        }

        return null;
    }

    private static void Add2(TreeRoute inputTreeRoute, TreeRoutesHelper inputTreeRoutesHelper, List<int> inputListInt, Kind inputKind, float inputValue)
    {
        if (inputKind.ForkEvery <= 0)
        {
            return;
        }

        HashSet<int> hashSet = new(inputListInt);
        for (int i = inputKind.ForkEvery - 1; i < inputListInt.Count - 1; i += inputKind.ForkEvery)
        {
            if (i <= 0)
            {
                continue;
            }

            Vector3 at  = inputTreeRoutesHelper.perch[inputListInt[i]].At;
            Vector3 at2 = inputTreeRoutesHelper.perch[inputListInt[i + 1]].At;
            foreach (int item in inputTreeRoutesHelper.AddResult(inputListInt[i - 1]))
            {
                if (!hashSet.Contains(item))
                {
                    float num = Vector3.Distance(inputTreeRoutesHelper.perch[item].At, at) / inputValue;
                    if (!(num < 1.6f) && !(num > 6f) && GetDistance2(inputTreeRoutesHelper.perch[item].At, at2, inputKind, inputValue))
                    {
                        inputTreeRoute.Steps[i] = new Vector3[2]
                        {
                                at,
                                inputTreeRoutesHelper.perch[item].At,
                        };

                        hashSet.Add(item);

                        break;
                    }
                }
            }
        }
    }

    public static TreeRoute Up(List<Perches.Perch> perches, Kind kind, Vector3 tree, float scale = 1f)
    {
        Kind capturedKind = new()
        {
                Name      = kind.Name,
                Steps     = kind.Steps,
                ForkEvery = 0,
                MinGap    = kind.MinGap,
                MaxGap    = kind.MaxGap,
                MaxRise   = kind.MaxDrop,
                MaxDrop   = kind.MaxRise,
                MinHeight = kind.MinHeight,
                MaxHeight = kind.MaxHeight,
        };

        List<Perches.Perch> perch = perches.FindAll(inputPerch =>
                                                    {
                                                        return inputPerch.Height >= kind.MinHeight && inputPerch.Height <= kind.MaxHeight && GetX(inputPerch.At - tree) < 14f * scale;
                                                    });

        if (perch.Count >= 4)
        {
            TreeRoutesHelper capturedTreeRoutesHelper = new(perch, capturedKind, scale);
            kind = null;
            bool capturedIsEnabled = GetQueriesHitBackfaces();
            SetQueriesHitBackfaces(true);
            try
            {
                List<int> list = new();
                for (int num = 0; num < perch.Count; num++)
                {
                    if (GetX(perch[num].At - tree) < 6f * scale)
                    {
                        list.Add(num);
                    }
                }

                list.Sort((inputIndex, inputIndex2) =>
                          {
                              return perch[inputIndex2].At.y.CompareTo(perch[inputIndex].At.y);
                          });

                int       num2 = 0;
                List<int> list2;
                while (true)
                {
                    if (num2 < Mathf.Min(12, list.Count))
                    {
                        list2 = Add(capturedTreeRoutesHelper, list[num2], inputIndex => perch[inputIndex].Height <= 5f, new HashSet<int> { list[num2], }, scale);
                        if (list2 != null)
                        {
                            break;
                        }

                        num2++;

                        continue;
                    }

                    return null;
                }

                TreeRoute treeRoute = new()
                {
                        Name = kind.Name,
                };

                treeRoute.Steps.Add(new Vector3[1] { perch[list[num2]].At, });
                foreach (int item in list2)
                {
                    treeRoute.Steps.Add(new Vector3[1] { perch[item].At, });
                }

                treeRoute.Steps.Reverse();

                return treeRoute;
            }
            finally
            {
                SetQueriesHitBackfaces(capturedIsEnabled);
            }
        }

        return null;
    }

    private static TreeRoute FindAll(List<Perches.Perch> inputPerch, Vector3 inputPosition, Kind inputKind, Random inputRandom, float inputValue)
    {
        Kind field = new()
        {
                Name      = inputKind.Name,
                Steps     = inputKind.Steps,
                ForkEvery = 0,
                MinGap    = inputKind.MinGap,
                MaxGap    = inputKind.MaxGap,
                MaxRise   = inputKind.MaxDrop,
                MaxDrop   = inputKind.MaxRise,
                MinHeight = inputKind.MinHeight,
                MaxHeight = inputKind.MaxHeight,
                Climb     = 0f - inputKind.Climb,
                Onwards   = inputKind.Onwards,
        };

        Dictionary<Vector3, float> dictionary = new();
        foreach (Perches.Perch item in inputPerch)
        {
            dictionary[item.At] = item.Height;
        }

        List<Perches.Perch> list = inputPerch.FindAll(perch =>
                                                      {
                                                          return GetX(perch.At - inputPosition) < 80f * inputValue;
                                                      });

        list.Sort((perch2, perch) =>
                  {
                      return perch.At.y.CompareTo(perch2.At.y);
                  });

        List<Vector3[]> list2             = null;
        float           num               = 0f;
        bool            capturedIsEnabled = GetQueriesHitBackfaces();
        SetQueriesHitBackfaces(true);
        try
        {
            for (int num2 = 0; num2 < Mathf.Min(40, list.Count); num2++)
            {
                bool flag = false;
                for (int num3 = 0; num3 < num2; num3++)
                {
                    if (flag)
                    {
                        break;
                    }

                    Vector3 val = list[num3].At - list[num2].At;
                    flag = val.sqrMagnitude < 9f * inputValue * inputValue;
                }

                if (flag)
                {
                    continue;
                }

                TreeRoutesHelper2 @class = new()
                {
                        perch         = inputPerch,
                        kind          = field,
                        random        = inputRandom,
                        elapsedTime   = inputValue,
                        selectedIndex = 2500,
                        worldPosition = list[num2].At,
                };

                @class.RunEncoder();
                @class.GetEnumeratorResult(new List<Vector3[]> { new Vector3[1] { list[num2].At, }, });
                if (@class.items == null || @class.items.Count < 4)
                {
                    continue;
                }

                Vector3 val2 = @class.items[@class.items.Count - 1][0];
                if (!dictionary.TryGetValue(val2, out float value) || !(value > 6f))
                {
                    float num4 = list[num2].At.y - val2.y;
                    if (num4 > num)
                    {
                        num   = num4;
                        list2 = @class.items;
                    }
                }
            }
        }
        finally
        {
            SetQueriesHitBackfaces(capturedIsEnabled);
        }

        if (list2 == null)
        {
            return null;
        }

        TreeRoute treeRoute = new();
        treeRoute.Name = inputKind.Name;
        treeRoute.Steps.AddRange(list2);
        treeRoute.Steps.Reverse();

        return treeRoute;
    }

    private static float GetX(Vector3 inputPosition)
    {
        Vector2 val = new(inputPosition.x, inputPosition.z);

        return val.magnitude;
    }

    private static int GetLength(List<Vector3[]> inputListVector3Array)
    {
        int num = 0;
        if (inputListVector3Array != null)
        {
            foreach (Vector3[] item in inputListVector3Array)
            {
                if (item.Length > 1)
                {
                    num++;
                }
            }
        }

        return num;
    }

    private static bool GetDistance2(Vector3 inputPosition, Vector3 inputPosition2, Kind inputKind, float inputValue)
    {
        float num = Vector3.Distance(inputPosition, inputPosition2) / inputValue;
        if (!(num < inputKind.MinGap) && num <= inputKind.MaxGap)
        {
            float num2 = (inputPosition2.y - inputPosition.y) / inputValue;
            if (!(num2 > inputKind.MaxRise) && 0f - num2 <= inputKind.MaxDrop)
            {
                Vector3 val        = inputPosition2 - inputPosition;
                Vector3 normalized = val.normalized;

                return !GetLinecast(inputPosition + normalized * 0.3f * inputValue, inputPosition2 - normalized * 0.3f * inputValue, SelectedIndex, (QueryTriggerInteraction)1);
            }

            return false;
        }

        return false;
    }

    private static Vector3 GetY(Vector3 inputPosition)
    {
        inputPosition.y = 0f;
        if (!(inputPosition.sqrMagnitude > 0.0001f))
        {
            return Vector3.forward;
        }

        return inputPosition.normalized;
    }

    private static GTPlayer GetInstance() => GTPlayer.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static string BuildTreeRoutesText(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static Random CreateRandom(int inputIndex) => new(inputIndex);

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static bool GetQueriesHitBackfaces() => Physics.queriesHitBackfaces;

    private static void SetQueriesHitBackfaces(bool inputEnabled) => Physics.queriesHitBackfaces = inputEnabled;

    private static bool GetLinecast(Vector3 inputPosition, Vector3 inputPosition2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Linecast(inputPosition, inputPosition2, inputIndex, inputQueryTriggerInteraction);

    public sealed class Kind
    {

        public float Climb;

        public int ForkEvery;

        public bool FromTop;

        public float MaxDrop;

        public float MaxGap;

        public float MaxHeight;

        public float MaxRise;

        public float MinGap;

        public float  MinHeight;
        public string Name;

        public float Onwards = 1f;

        public int Steps;
    }

    private sealed class TreeRoutesHelper
    {

        private readonly float elapsedTime;

        private readonly float elapsedTime2;

        private readonly Dictionary<(int, int), List<int>> entriesByKey = new();

        private readonly Dictionary<int, List<int>> entriesByKey2 = new();

        private readonly Kind                kind;
        public readonly  List<Perches.Perch> perch;

        public TreeRoutesHelper(List<Perches.Perch> inputPerch, Kind inputKind, float inputValue)
        {
            perch        = inputPerch;
            kind         = inputKind;
            elapsedTime  = inputValue;
            elapsedTime2 = 8f * inputValue;
            for (int i = 0; i < inputPerch.Count; i++)
            {
                (int, int) key = (Mathf.FloorToInt(inputPerch[i].At.x / elapsedTime2), Mathf.FloorToInt(inputPerch[i].At.z / elapsedTime2));
                if (!entriesByKey.TryGetValue(key, out List<int> value))
                {
                    value = entriesByKey[key] = new List<int>();
                }

                value.Add(i);
            }
        }

        public List<int> AddResult(int inputIndex)
        {
            if (entriesByKey2.TryGetValue(inputIndex, out List<int> value))
            {
                return value;
            }

            value = new List<int>();
            Vector3 at   = perch[inputIndex].At;
            int     num  = Mathf.CeilToInt(kind.MaxGap * elapsedTime / elapsedTime2);
            int     num2 = Mathf.FloorToInt(at.x                     / elapsedTime2);
            int     num3 = Mathf.FloorToInt(at.z                     / elapsedTime2);
            for (int i = num2 - num; i <= num2 + num; i++)
            {
                for (int j = num3 - num; j <= num3 + num; j++)
                {
                    if (!entriesByKey.TryGetValue((i, j), out List<int> value2))
                    {
                        continue;
                    }

                    foreach (int item in value2)
                    {
                        if (item != inputIndex && GetDistance2(at, perch[item].At, kind, elapsedTime))
                        {
                            value.Add(item);
                        }
                    }
                }
            }

            entriesByKey2[inputIndex] = value;

            return value;
        }
    }

    private sealed class TreeRoutesHelper2
    {

        private readonly Dictionary<(int, int), List<Perches.Perch>> instance = new();

        public float elapsedTime;

        private float elapsedTime2;

        public List<Vector3[]> items;

        public Kind kind;

        public List<Perches.Perch> perch;

        public Random random;

        public int selectedIndex;

        public Vector3[] vector3Array;

        public Vector3 worldPosition;

        public void RunEncoder()
        {
            elapsedTime2 = 8f * elapsedTime;
            foreach (Perches.Perch item in perch)
            {
                (int, int) key = (Mathf.FloorToInt(item.At.x / elapsedTime2), Mathf.FloorToInt(item.At.z / elapsedTime2));
                if (!instance.TryGetValue(key, out List<Perches.Perch> value))
                {
                    value = instance[key] = new List<Perches.Perch>();
                }

                value.Add(item);
            }
        }

        private IEnumerable<Perches.Perch> ComputeTreeRoutesHelper2Value(Vector3 inputPosition)
        {
            int num  = Mathf.CeilToInt(kind.MaxGap * elapsedTime / elapsedTime2);
            int num2 = Mathf.FloorToInt(inputPosition.x          / elapsedTime2);
            int num3 = Mathf.FloorToInt(inputPosition.z          / elapsedTime2);
            for (int i = num2 - num; i <= num2 + num; i++)
            {
                for (int j = num3 - num; j <= num3 + num; j++)
                {
                    if (!instance.TryGetValue((i, j), out List<Perches.Perch> value))
                    {
                        continue;
                    }

                    foreach (Perches.Perch item in value)
                    {
                        yield return item;
                    }
                }
            }
        }

        public int ComputeTreeRoutesHelper2Value2(List<Vector3[]> inputListVector3Array)
        {
            if (vector3Array == null)
            {
                return 0;
            }

            int num  = 0;
            int num2 = 0;
            while (num < vector3Array.Length)
            {
                int num3 = -1;
                for (int i = num2; i < inputListVector3Array.Count; i++)
                {
                    if (num3 >= 0)
                    {
                        break;
                    }

                    Vector3[] array = inputListVector3Array[i];
                    for (int j = 0; j < array.Length; j++)
                    {
                        if (!(GetX(array[j] - vector3Array[num]) >= 7f * elapsedTime))
                        {
                            num3 = i;

                            break;
                        }
                    }
                }

                if (num3 < 0)
                {
                    break;
                }

                num++;
                num2 = num3;
            }

            return num;
        }

        public bool CheckTreeRoutesHelper2State(List<Vector3[]> inputListVector3Array)
        {
            if (vector3Array != null)
            {
                return ComputeTreeRoutesHelper2Value2(inputListVector3Array) >= vector3Array.Length;
            }

            return true;
        }

        public bool GetEnumeratorResult(List<Vector3[]> inputListVector3Array)
        {
            UpdateTreeRoutesHelper2State(inputListVector3Array);
            if (inputListVector3Array.Count >= kind.Steps)
            {
                return true;
            }

            if (--selectedIndex <= 0)
            {
                return false;
            }

            Vector3[] array = inputListVector3Array[inputListVector3Array.Count - 1];
            Vector3   val   = TreeRoute.Centre(array);
            Vector3   val2  = inputListVector3Array.Count >= 2 ? GetY(val - TreeRoute.Centre(inputListVector3Array[inputListVector3Array.Count - 2])) : GetY(val - worldPosition);
            int       num   = ComputeTreeRoutesHelper2Value2(inputListVector3Array);
            float     num2  = kind.Onwards;
            if (vector3Array != null && num < vector3Array.Length)
            {
                val2 = GetY(vector3Array[num] - val);
                num2 = Mathf.Max(num2, 2.2f);
            }

            List<(Vector3, float)>     list       = new();
            IEnumerator<Perches.Perch> enumerator = ComputeTreeRoutesHelper2Value(val).GetEnumerator();
            try
            {
                while (MoveNext(enumerator))
                {
                    Perches.Perch current = enumerator.Current;
                    if (CheckTreeRoutesHelper2State2(current.At, inputListVector3Array))
                    {
                        continue;
                    }

                    bool      flag   = true;
                    Vector3[] array2 = array;
                    foreach (Vector3 capturedWorldPosition in array2)
                    {
                        flag &= GetDistance2(capturedWorldPosition, current.At, kind, elapsedTime);
                    }

                    if (flag)
                    {
                        float num3 = Vector3.Dot(GetY(current.At - val), val2);
                        if (inputListVector3Array.Count < 2 || !(num3 < -0.5f))
                        {
                            float num4 = Vector3.Distance(val, current.At) / elapsedTime;
                            float num5 = (kind.MinGap + kind.MaxGap)       * 0.5f;
                            list.Add((current.At, num2 * num3 + kind.Climb * current.Height - 0.3f * Mathf.Abs(num4 - num5) + (float)GetNextDouble(random)));
                        }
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

            if (list.Count == 0)
            {
                return false;
            }

            list.Sort(((Vector3 At, float Score) tuple2, (Vector3 At, float Score) tuple) => tuple.Score.CompareTo(tuple2.Score));
            List<Vector3[]> list2 = new();
            if (kind.ForkEvery > 0 && inputListVector3Array.Count % kind.ForkEvery == 0)
            {
                for (int num6 = 0; num6 < Mathf.Min(4, list.Count); num6++)
                {
                    if (list2.Count >= 2)
                    {
                        break;
                    }

                    for (int num7 = num6 + 1; num7 < list.Count; num7++)
                    {
                        if (list2.Count >= 2)
                        {
                            break;
                        }

                        float num8 = Vector3.Distance(list[num7].Item1, list[num6].Item1) / elapsedTime;
                        if (num8 >= 1.6f && num8 <= 6f)
                        {
                            list2.Add(new Vector3[2]
                            {
                                    list[num6].Item1,
                                    list[num7].Item1,
                            });
                        }
                    }
                }
            }

            for (int num9 = 0; num9 < Mathf.Min(3, list.Count); num9++)
            {
                list2.Add(new Vector3[1] { list[num9].Item1, });
            }

            foreach (Vector3[] item in list2)
            {
                inputListVector3Array.Add(item);
                bool flag2 = GetEnumeratorResult(inputListVector3Array);
                inputListVector3Array.RemoveAt(inputListVector3Array.Count - 1);
                if (!flag2 || GetLength(items) < GetForkEvery(kind) || !CheckTreeRoutesHelper2State(items))
                {
                    if (selectedIndex <= 0)
                    {
                        return false;
                    }

                    continue;
                }

                return true;
            }

            return false;
        }

        private void UpdateTreeRoutesHelper2State(List<Vector3[]> inputListVector3Array)
        {
            if (items == null || ComputeTreeRoutesHelper2Value3(inputListVector3Array) > ComputeTreeRoutesHelper2Value3(items))
            {
                items = new List<Vector3[]>(inputListVector3Array);
            }
        }

        private int ComputeTreeRoutesHelper2Value3(List<Vector3[]> inputListVector3Array) => ComputeTreeRoutesHelper2Value2(inputListVector3Array) * 1000 + Mathf.Min(inputListVector3Array.Count, kind.Steps) * 10 + GetLength(inputListVector3Array);

        private bool CheckTreeRoutesHelper2State2(Vector3 inputPosition, List<Vector3[]> inputListVector3Array)
        {
            float num = 2f * elapsedTime * 2f * elapsedTime;
            foreach (Vector3[] item in inputListVector3Array)
            {
                for (int i = 0; i < item.Length; i++)
                {
                    Vector3 val = item[i] - inputPosition;
                    if (!(val.sqrMagnitude >= num))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        internal static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

        internal static bool MoveNext(IEnumerator inputIEnumerator) => inputIEnumerator.MoveNext();

        internal static void Dispose(IDisposable inputIDisposable) => inputIDisposable.Dispose();

        [Serializable]
        private sealed class TreeRouteScoreComparer
        {
            public static readonly TreeRouteScoreComparer instance = new();

            public static Comparison<(Vector3 At, float Score)> comparisonVector3AtFloatScore;

            internal int CompareScoresDescending((Vector3 At, float Score) inputVector3AtFloatScore, (Vector3 At, float Score) inputVector3AtFloatScore2) => inputVector3AtFloatScore2.Score.CompareTo(inputVector3AtFloatScore.Score);
        }
    }

    [Serializable]
    private sealed class TreeRoutesCallbackState
    {
        public static readonly TreeRoutesCallbackState instance = new();

        public static Comparison<Perches.Perch> perch;

        internal int ComputeTreeRoutesValue(Perches.Perch inputPerch, Perches.Perch inputPerch2) => inputPerch2.At.y.CompareTo(inputPerch.At.y);
    }

    private sealed class TreeRoutesCallbackState2
    {

        public float elapsedTime;
        public Kind  kind;

        internal bool CheckTreeRoutesState(Perches.Perch inputPerch)
        {
            if (inputPerch.Height >= kind.MinHeight)
            {
                return inputPerch.Height <= kind.MaxHeight;
            }

            return false;
        }
    }

    private sealed class TreeRoutesCallbackState3
    {

        public Dictionary<Vector3, float> entriesByKey;

        public TreeRoutesCallbackState2 treeRoutesCallbackState2;
        public Vector3                  worldPosition;

        internal bool CheckTreeRoutesState(Perches.Perch inputPerch) => GetX(inputPerch.At - worldPosition) < 25f * treeRoutesCallbackState2.elapsedTime;

        internal int ComputeTreeRoutesValue(Perches.Perch inputPerch, Perches.Perch inputPerch2) => entriesByKey[inputPerch.At].CompareTo(entriesByKey[inputPerch2.At]);
    }

    private sealed class TreeRoutesCallbackState4
    {

        public float elapsedTime;
        public Kind  kind;

        public List<Perches.Perch> perch;

        public Vector3[] vector3Array;

        internal bool CheckTreeRoutesState(Perches.Perch inputPerch)
        {
            if (inputPerch.Height >= kind.MinHeight)
            {
                return inputPerch.Height <= kind.MaxHeight;
            }

            return false;
        }

        internal int ComputeTreeRoutesValue(int inputIndex, int inputIndex2) => GetX(perch[inputIndex].At - vector3Array[0]).CompareTo(GetX(perch[inputIndex2].At - vector3Array[0]));
    }

    private sealed class TreeRoutesCallbackState5
    {

        public TreeRoutesCallbackState4 treeRoutesCallbackState4;
        public Vector3                  worldPosition;

        internal bool CheckTreeRoutesState(int inputIndex) => GetX(treeRoutesCallbackState4.perch[inputIndex].At - worldPosition) < 5f * treeRoutesCallbackState4.elapsedTime;
    }

    private sealed class TreeRoutesCallbackState6
    {

        public float elapsedTime;
        public Kind  kind;

        public List<Perches.Perch> perch;

        public Func<int, bool> valueProvider;

        public Vector3 worldPosition;

        internal bool CheckTreeRoutesState(Perches.Perch inputPerch)
        {
            if (inputPerch.Height >= kind.MinHeight && inputPerch.Height <= kind.MaxHeight)
            {
                return GetX(inputPerch.At - worldPosition) < 14f * elapsedTime;
            }

            return false;
        }

        internal int ComputeTreeRoutesValue(int inputIndex, int inputIndex2) => perch[inputIndex2].At.y.CompareTo(perch[inputIndex].At.y);

        internal bool CheckTreeRoutesState2(int inputIndex) => perch[inputIndex].Height <= 5f;
    }

    private sealed class TreeRoutesCallbackState7
    {

        public float   elapsedTime;
        public Vector3 worldPosition;

        internal bool CheckTreeRoutesState(Perches.Perch inputPerch) => GetX(inputPerch.At - worldPosition) < 80f * elapsedTime;
    }
}