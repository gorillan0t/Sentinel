using System;
using System.Collections.Generic;
using UnityEngine;

namespace Training;

[Serializable]
public sealed class RouteData
{
    public bool hasStart;

    public bool hasFinish;

    public Vector3 start;

    public Vector3 finish;

    public float startYaw;

    public List<Vector3> checkpoints = new();

    public List<Vector3> targets = new();

    public List<Vector3> hoops = new();

    public List<float> hoopYaws = new();

    public float hoopBest;

    public float hoopLast;

    public float best;

    public float last;

    public float bestLap;

    public float lastLap;

    public List<float> bestSplits = new();

    public List<float> lastSplits = new();
}