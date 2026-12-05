using System.Collections.Generic;
using UnityEngine;

namespace Training;

public sealed class TreeRoute
{

    public readonly List<Vector3[]> Steps = new();
    public          string          Name  = "";

    public int Forks
    {
        get
        {
            int num = 0;
            foreach (Vector3[] step in Steps)
            {
                if (step.Length > 1)
                {
                    num++;
                }
            }

            return num;
        }
    }

    public Vector3 First
    {
        get
        {
            if (Steps.Count <= 0)
            {
                return Vector3.zero;
            }

            return Steps[0][0];
        }
    }

    public float Length
    {
        get
        {
            float num = 0f;
            for (int i = 1; i < Steps.Count; i++)
            {
                num += Vector3.Distance(Centre(Steps[i - 1]), Centre(Steps[i]));
            }

            return num;
        }
    }

    public static Vector3 Centre(Vector3[] step)
    {
        Vector3 val = Vector3.zero;
        foreach (Vector3 val2 in step)
        {
            val += val2;
        }

        return val / Mathf.Max(1, step.Length);
    }
}