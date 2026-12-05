using System;
using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public sealed class TargetGame
{
    public enum Phase
    {
        Off,
        Countdown,
        Playing,
        Done,
    }

    private const float elapsedTime = 3f;

    private const float elapsedTime2 = 60f;

    private const float elapsedTime3 = 3f;

    private const float elapsedTime4 = 600f;

    private const float elapsedTime5 = 0.28f;

    private const float elapsedTime6 = 6f;

    private const int selectedIndex = 3;

    private const int selectedIndex2 = 3;

    private const int selectedIndex3 = 10;

    private const int selectedIndex4 = 30;

    private readonly float[] floatArray = new float[TreeRoutes.Kinds.Length];

    private readonly TargetViews instance = new();

    private readonly Banner instance2 = new();

    private readonly List<TargetGameHelper> items = new();

    private readonly List<float> items2 = new();

    private readonly List<(Vector3 At, float When)> items3 = new();

    private readonly Random random = CreateRandom();

    private readonly string[] stringArray = new string[TreeRoutes.Kinds.Length];

    private readonly TargetRecords targetRecords;

    private readonly Trainer trainer;

    private readonly TreeRoute[] treeRouteArray = new TreeRoute[TreeRoutes.Kinds.Length];

    private string displayText;

    private string displayText2 = "";

    private float elapsedTime10;

    private float elapsedTime11;

    private float elapsedTime12;

    private float elapsedTime13;

    private float elapsedTime14;

    private float elapsedTime15;

    private float elapsedTime18 = 1f;

    private float elapsedTime7;

    private float elapsedTime8;

    private float elapsedTime9;

    private bool isEnabled;

    private bool isEnabled2;

    private bool isEnabled3;

    private bool isEnabled4;

    private bool isEnabled5;

    private List<Vector3> items4;

    private int selectedIndex5;

    private int selectedIndex6;

    private int selectedIndex7;

    private TreeRoute treeRoute;

    public TargetGame(Trainer inputTrainer, string inputText)
    {
        trainer       = inputTrainer;
        targetRecords = new TargetRecords(inputText);
    }

    public Phase State { get; private set; }

    public int Mode { get; private set; }

    public int Broken { get; private set; }

    public int Missed { get; private set; }

    public int Total { get; private set; }

    public int Round { get; private set; }

    public float Result { get; private set; }

    public bool NewBest { get; private set; }

    public string Note { get; private set; }

    public bool Active
    {
        get
        {
            if (State != Phase.Countdown)
            {
                return State == Phase.Playing;
            }

            return true;
        }
    }

    public int PlayingTree { get; private set; } = -1;

    public bool PreviewTrees { get; set; }

    public Vector3? DemoHand { get; set; }

    public float RushLength { get; set; } = 60f;

    public int Rounds { get; set; } = 10;

    private Settings CurrentSettings => trainer.S;

    public int Medal { get; private set; } = -1;

    public int OwnCount => trainer.Route.targets.Count;

    private static float GetValue1f
    {
        get
        {
            if (!AreDifferent(GetInstance2(), null))
            {
                return 1f;
            }

            return Mathf.Max(0.2f, GetScale(GetInstance2()));
        }
    }

    public string ResultText
    {
        get
        {
            if (!(Result < 0f))
            {
                return BuildTargetGameText3(BuildTargetGameText2(Mode, Result), Mode == 3 ? " average" : "");
            }

            return "No hits";
        }
    }

    public string BestText
    {
        get
        {
            float num                   = targetRecords.Get(BuildTargetGameText());
            int   capturedSelectedIndex = CurrentSettings.TargetLayout.Value != 2 ? CurrentSettings.TargetMode.Value : 0;
            if (!(num <= 0f))
            {
                return BuildTargetGameText2(capturedSelectedIndex, num);
            }

            return "None yet";
        }
    }

    private static Vector3 CurrentVector3
    {
        get
        {
            GorillaTagger val = GetInstance();
            if (AreDifferent(val, null) && AreDifferent(val.mainCamera, null))
            {
                return GetPosition(GetTransform(val.mainCamera));
            }

            return Vector3.zero;
        }
    }

    public string RouteInfo
    {
        get
        {
            float     num       = AreDifferent(GetInstance2(), null) ? Mathf.Max(0.2f, GetScale(GetInstance2())) : 1f;
            TreeRoute treeRoute = TreeRoutes.For(CurrentSettings.TreeRoutePick.Value, CurrentVector3, num, out string place);
            if (treeRoute != null)
            {
                return Concat(new string[9]
                {
                        treeRoute.Name,
                        " · ",
                        treeRoute.Steps.Count.ToString(),
                        " steps",
                        treeRoute.Forks > 0 ? BuildTargetGameText4(", ", treeRoute.Forks.ToString(), treeRoute.Forks == 1 ? " fork" : " forks") : "",
                        " · about ",
                        Mathf.RoundToInt(treeRoute.Length / num).ToString(),
                        " m",
                        AreEqual(place, "forest") ? "" : " · made for here",
                });
            }

            return "No trees or platforms to make a route from here";
        }
    }

    public string WristTitle
    {
        get
        {
            if (treeRoute == null)
            {
                return ModeName(Mode);
            }

            return treeRoute.Name;
        }
    }

    public string BannerText => instance2.Text;

    public Setup FromSettings() =>
            new()
            {
                    Mode       = CurrentSettings.TargetMode.Value,
                    Own        = CurrentSettings.TargetLayout.Value == 1,
                    Count      = CurrentSettings.TargetCount.Value,
                    Radius     = CurrentSettings.TargetRadius,
                    Reach      = CurrentSettings.TargetReach,
                    Moving     = CurrentSettings.TargetMoving.Value,
                    Chain      = CurrentSettings.TargetChain.Value,
                    WholeMap   = CurrentSettings.TargetsWholeMap,
                    RushLength = RushLength,
                    Rounds     = Rounds,
            };

    public void Dispose()
    {
        instance.Dispose();
        instance2.Dispose();
    }

    public string Start(Transform head, float scale, Setup setup = null, int tree = -1)
    {
        Stop(null);
        bool flag = setup == null;
        if (setup == null)
        {
            setup = FromSettings();
        }

        PlayingTree = -1;
        if (flag && (tree >= 0 || CurrentSettings.TargetLayout.Value == 2))
        {
            int num = tree >= 0 ? tree : CurrentSettings.TreeRoutePick.Value;
            setup.Route = TreeRoutes.For(num, GetPosition(head), scale, out displayText2);
            if (setup.Route == null)
            {
                return "No trees or platforms to make a route from here";
            }

            PlayingTree = num;
        }

        treeRoute = setup.Route;
        if (treeRoute != null)
        {
            setup.Mode     = 0;
            setup.Own      = false;
            setup.WholeMap = false;
            setup.Chain    = true;
        }

        Mode           = setup.Mode;
        isEnabled3     = setup.Own   && Mode != 3;
        isEnabled      = setup.Chain && Mode == 0;
        isEnabled2     = setup.Moving;
        isEnabled4     = setup.Quiet;
        elapsedTime13  = setup.Reach;
        elapsedTime14  = setup.RushLength;
        selectedIndex7 = setup.Rounds;
        elapsedTime15  = setup.Radius * scale;
        if (Mode == 3)
        {
            elapsedTime15 = Mathf.Min(elapsedTime15, Settings.TargetSizes[1] * scale);
        }

        ref string field = ref displayText;
        string     text;
        if (flag)
        {
            text = PlayingTree >= 0 ? PlaceForResult(PlayingTree) : BuildTargetGameText();
        }
        else
        {
            text = null;
        }

        field          = text;
        selectedIndex6 = 0;
        Total          = 0;
        Round          = 0;
        int num2 = 0;
        Missed  = 0;
        Broken  = 0;
        Result  = 0f;
        NewBest = false;
        Note    = null;
        items2.Clear();
        items3.Clear();
        isEnabled5 = setup.WholeMap && !isEnabled3 && (Mode == 0 || Mode == 1);
        items4     = null;
        if (isEnabled5)
        {
            items4 = MapSpots.Find(GetPosition(head), scale, random, new MapSpots.Options
            {
                    Clearance = setup.Radius + 0.12f,
                    MinHeight = 0.5f,
                    MaxHeight = 2.2f,
                    Want      = Mathf.Max(250, setup.Count * 20),
            });

            if (items4.Count < 4)
            {
                return "No room for targets here. Try somewhere more open";
            }
        }

        if (treeRoute == null)
        {
            if (Mode == 0)
            {
                List<Vector3> list;
                if (!isEnabled3)
                {
                    if (!isEnabled5)
                    {
                        list = TargetPlaces.Around(GetPosition(head), setup.Count, elapsedTime13, elapsedTime15, scale, random, null);
                        if (list.Count == 0)
                        {
                            return "No room for targets here. Try somewhere more open";
                        }

                        if (list.Count < setup.Count)
                        {
                            Note = BuildTargetGameText3("Only found room for ", list.Count.ToString());
                        }
                    }
                    else
                    {
                        list = MapSpots.Spread(items4, setup.Count, GetPosition(head));
                        if (list.Count < setup.Count)
                        {
                            Note = BuildTargetGameText3("Only found room for ", list.Count.ToString());
                        }
                    }
                }
                else
                {
                    list = new List<Vector3>(trainer.Route.targets);
                    if (list.Count == 0)
                    {
                        return "Add some targets first, or switch to Around you";
                    }
                }

                foreach (Vector3 item in list)
                {
                    items.Add(ComputeTargetGameValue(item, 0f));
                }

                Total = list.Count;
            }
            else if (isEnabled3 && trainer.Route.targets.Count < 4)
            {
                return BuildTargetGameText4("Place at least ", 4.ToString(), " targets, or switch to Around you");
            }
        }
        else
        {
            for (int i = 0; i < treeRoute.Steps.Count; i++)
            {
                Vector3[] array = treeRoute.Steps[i];
                foreach (Vector3 capturedWorldPosition in array)
                {
                    TargetGameHelper @class = ComputeTargetGameValue(capturedWorldPosition, 0f);
                    @class.selectedIndex = i;
                    items.Add(@class);
                }
            }

            Total = treeRoute.Steps.Count;
        }

        State          = Phase.Countdown;
        elapsedTime7   = GetTime() + 3f;
        selectedIndex5 = 0;

        return null;
    }

    public void Stop(string why)
    {
        if (State == Phase.Playing)
        {
            trainer.Stats.CancelRun();
        }

        State = Phase.Off;
        items.Clear();
        instance.HideAll();
        instance2.Hide();
        if (why != null)
        {
            Note = why;
        }
    }

    public string StopByUser()
    {
        if (!Active)
        {
            return "No target game running";
        }

        Stop(null);

        return "Target game stopped";
    }

    private TargetGameHelper ComputeTargetGameValue(Vector3 inputPosition, float inputValue)
    {
        double  capturedDouble = GetNextDouble(random) * Math.PI * 2.0;
        Vector3 val            = new((float)GetCos(capturedDouble), (float)(GetNextDouble(random) - 0.5) * 0.8f, (float)GetSin(capturedDouble));
        Vector3 normalized     = val.normalized;

        return new TargetGameHelper
        {
                worldPosition  = inputPosition,
                worldPosition2 = normalized,
                elapsedTime    = (float)(GetNextDouble(random) * Math.PI * 2.0),
                elapsedTime2   = GetTime(),
                elapsedTime3   = inputValue,
                selectedIndex  = selectedIndex6++,
        };
    }

    public void Tick(float now, Transform head, Transform left, Transform right, float scale, bool preview)
    {
        instance2.Tick(head, scale);
        if (State != Phase.Countdown)
        {
            if (State == Phase.Playing)
            {
                FindState(now, head, left, right, scale);
            }
        }
        else
        {
            int num = Mathf.CeilToInt(elapsedTime7 - now);
            if (num != selectedIndex5 && num > 0)
            {
                selectedIndex5 = num;
                instance2.Show(num.ToString(), 0.95f);
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Armed);
            }

            if (now >= elapsedTime7)
            {
                ShowState(now, head, scale);
            }
        }

        AddState3(now, head, scale, preview);
    }

    private void ShowState(float inputValue, Transform inputTransform, float inputValue2)
    {
        State         = Phase.Playing;
        elapsedTime8  = inputValue;
        elapsedTime18 = inputValue2;
        trainer.Stats.BeginRun(treeRoute != null ? treeRoute.Name : ModeName(Mode), treeRoute != null ? "tree" : "targets");
        elapsedTime12 = 0f;
        instance2.Show("Go", 0.6f);
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Go);
        foreach (TargetGameHelper item in items)
        {
            item.elapsedTime2 = inputValue;
        }

        if (Mode == 1 || Mode == 2)
        {
            RunEncoder(inputValue, inputTransform, inputValue2);
        }

        if (Mode == 3)
        {
            elapsedTime10 = inputValue + LerpResult();
        }
    }

    private void FindState(float inputValue, Transform inputTransform, Transform inputTransform2, Transform inputTransform3, float inputValue2)
    {
        float capturedElapsedTime = elapsedTime15 + 0.06f * inputValue2;
        int   num                 = ComputeTargetGameValue2();
        foreach (TargetGameHelper item in items)
        {
            if (!item.IsAvailable && (!isEnabled || item.selectedIndex == num))
            {
                int num2 = ComputeTargetGameValue4(ComputeTargetGameValue3(item, inputValue, inputValue2), capturedElapsedTime, inputTransform2, inputTransform3);
                if (num2 >= 0)
                {
                    AddState2(item, inputValue, num2 == 0);
                }
            }
        }

        switch (Mode)
        {
            case 0:
                if (Broken >= Total)
                {
                    GetState(inputValue - elapsedTime8, inputValue);
                }

                break;

            case 1:
                if (inputValue - elapsedTime8 < elapsedTime14)
                {
                    RunEncoder(inputValue, inputTransform, inputValue2);
                }
                else
                {
                    GetState(Broken, inputValue);
                }

                break;

            case 2:
                foreach (TargetGameHelper item2 in items)
                {
                    if (!item2.IsAvailable && !(item2.elapsedTime3 <= 0f) && !(inputValue - item2.elapsedTime2 < item2.elapsedTime3))
                    {
                        item2.isEnabled2   = true;
                        item2.elapsedTime4 = inputValue;
                        Missed++;
                        PracticeTheme.AddComponent(PracticeTheme.Sfx.Nope);
                        UpdateTargetGameState2(true,  0.4f, 0.12f);
                        UpdateTargetGameState2(false, 0.4f, 0.12f);
                    }
                }

                if (Missed >= 3)
                {
                    GetState(Broken, inputValue);
                }
                else
                {
                    RunEncoder(inputValue, inputTransform, inputValue2);
                }

                break;

            case 3:
            {
                TargetGameHelper @class = items.Find(inputTargetGameHelper => !inputTargetGameHelper.IsAvailable);
                if (@class != null && inputValue - elapsedTime11 > 3f)
                {
                    @class.isEnabled2   = true;
                    @class.elapsedTime4 = inputValue;
                    Missed++;
                    PracticeTheme.AddComponent(PracticeTheme.Sfx.Nope);
                    elapsedTime10 = inputValue + LerpResult();
                    @class        = null;
                }

                if (@class == null && Round < selectedIndex7 && inputValue >= elapsedTime10)
                {
                    items.Add(ComputeTargetGameValue(TargetPlaces.InReach(inputTransform, inputValue2, random), 0f));
                    elapsedTime11 = inputValue;
                    Round++;
                }
                else if (@class == null && Round >= selectedIndex7)
                {
                    GetState(items2.Count > 0 ? GetCount(items2) * 1000f : -1f, inputValue);
                }

                break;
            }
        }

        if (State == Phase.Playing && inputValue - elapsedTime8 > 600f)
        {
            Stop("Game stopped after 10 minutes");
        }

        items.RemoveAll(inputTargetGameHelper => inputTargetGameHelper.IsAvailable && inputValue - inputTargetGameHelper.elapsedTime4 > 0.28f && State == Phase.Playing);
    }

    private void RunEncoder(float inputValue, Transform inputTransform, float inputValue2)
    {
        TargetGameCallbackState3 targetPlacementState = new();
        targetPlacementState.elapsedTime = inputValue;
        targetPlacementState.targetGame  = this;
        if (!(targetPlacementState.elapsedTime >= elapsedTime12))
        {
            return;
        }

        targetPlacementState.items = new List<Vector3>();
        foreach (TargetGameHelper item in items)
        {
            if (!item.IsAvailable)
            {
                targetPlacementState.items.Add(item.worldPosition);
            }
        }

        int num = targetPlacementState.items.Count;
        items3.RemoveAll(tuple => targetPlacementState.elapsedTime - tuple.When > 1.5f);
        targetPlacementState.elapsedTime2 = elapsedTime15 * 2f + 0.5f * inputValue2;
        while (true)
        {
            if (num >= 3)
            {
                return;
            }

            Vector3? val = null;
            if (!isEnabled3)
            {
                if (items4 != null)
                {
                    float num2 = 3f  * inputValue2;
                    float num3 = 30f * inputValue2;
                    for (int num4 = 0; num4 < 40; num4++)
                    {
                        if (val.HasValue)
                        {
                            break;
                        }

                        Vector3 val2         = items4[GetNext(random, items4.Count)];
                        Vector3 val3         = val2 - GetPosition(inputTransform);
                        float   sqrMagnitude = val3.sqrMagnitude;
                        if (sqrMagnitude >= num2 * num2 && sqrMagnitude <= num3 * num3 && targetPlacementState.CheckTargetGameState2(val2))
                        {
                            val = val2;
                        }
                    }
                }
            }
            else
            {
                List<Vector3> targets = trainer.Route.targets;
                int           num5    = GetNext(random, targets.Count);
                for (int num6 = 0; num6 < targets.Count; num6++)
                {
                    if (val.HasValue)
                    {
                        break;
                    }

                    Vector3 val4 = targets[(num5 + num6) % targets.Count];
                    if (targetPlacementState.CheckTargetGameState2(val4))
                    {
                        val = val4;
                    }
                }
            }

            if (!val.HasValue && !isEnabled3)
            {
                for (int num7 = 0; num7 < 4; num7++)
                {
                    if (val.HasValue)
                    {
                        break;
                    }

                    List<Vector3> list = TargetPlaces.Around(GetPosition(inputTransform), 1, elapsedTime13, elapsedTime15, inputValue2, random, targetPlacementState.items, 2.5f);
                    if (list.Count == 0)
                    {
                        break;
                    }

                    if (targetPlacementState.CheckTargetGameState2(list[0]))
                    {
                        val = list[0];
                    }
                }
            }

            if (!val.HasValue)
            {
                break;
            }

            float capturedElapsedTime = Mode == 2 ? Mathf.Max(2f, 5f - 0.08f * Broken) : 0f;
            items.Add(ComputeTargetGameValue(val.Value, capturedElapsedTime));
            targetPlacementState.items.Add(val.Value);
            num++;
        }

        elapsedTime12 = targetPlacementState.elapsedTime + 0.25f;
    }

    private int ComputeTargetGameValue2()
    {
        int num = int.MaxValue;
        foreach (TargetGameHelper item in items)
        {
            if (!item.IsAvailable && item.selectedIndex < num)
            {
                num = item.selectedIndex;
            }
        }

        return num;
    }

    private Vector3 ComputeTargetGameValue3(TargetGameHelper inputTargetGameHelper, float inputValue, float inputValue2)
    {
        if (!isEnabled2)
        {
            return inputTargetGameHelper.worldPosition;
        }

        return inputTargetGameHelper.worldPosition + inputTargetGameHelper.worldPosition2 * (Mathf.Sin(inputValue * 1.2f + inputTargetGameHelper.elapsedTime) * 0.6f * inputValue2);
    }

    private int ComputeTargetGameValue4(Vector3 inputPosition, float inputValue, Transform inputTransform, Transform inputTransform2)
    {
        float   num = inputValue * inputValue;
        Vector3 val;
        if (AreDifferent(inputTransform, null))
        {
            val = GetPosition(inputTransform) - inputPosition;
            if (val.sqrMagnitude <= num)
            {
                return 0;
            }
        }

        if (AreDifferent(inputTransform2, null))
        {
            val = GetPosition(inputTransform2) - inputPosition;
            if (!(val.sqrMagnitude > num))
            {
                return 1;
            }
        }

        if (DemoHand.HasValue)
        {
            val = DemoHand.Value - inputPosition;
            if (!(val.sqrMagnitude > num))
            {
                return 1;
            }
        }

        return -1;
    }

    private void AddState2(TargetGameHelper inputTargetGameHelper, float inputValue, bool inputEnabled)
    {
        inputTargetGameHelper.isEnabled    = true;
        inputTargetGameHelper.elapsedTime4 = inputValue;
        Broken++;
        items3.Add((inputTargetGameHelper.worldPosition, inputValue));
        if (treeRoute != null)
        {
            foreach (TargetGameHelper item in items)
            {
                if (item != inputTargetGameHelper && item.selectedIndex == inputTargetGameHelper.selectedIndex && !item.IsAvailable)
                {
                    item.isEnabled3   = true;
                    item.elapsedTime4 = inputValue;
                }
            }
        }

        PracticeTheme.AddComponent(PracticeTheme.Sfx.Pop);
        UpdateTargetGameState2(inputEnabled, 0.6f, 0.05f);
        trainer.Stats.AddTarget();
        if (Mode == 3)
        {
            items2.Add(inputValue - elapsedTime11);
            elapsedTime10 = inputValue + LerpResult();
        }
    }

    private float LerpResult() => Mathf.Lerp(0.8f, 2f, (float)GetNextDouble(random));

    private static float GetCount(List<float> inputListFloat)
    {
        float num = 0f;
        foreach (float item in inputListFloat)
        {
            num += item;
        }

        return num / inputListFloat.Count;
    }

    private void GetState(float inputValue, float inputValue2)
    {
        State        = Phase.Done;
        elapsedTime9 = inputValue2;
        Result       = inputValue;
        foreach (TargetGameHelper item in items)
        {
            if (!item.IsAvailable)
            {
                item.isEnabled2   = true;
                item.elapsedTime4 = inputValue2;
            }
        }

        bool flag = Mode == 0 || Mode == 3;
        Medal = treeRoute == null || Mode != 0 || inputValue <= 0f ? -1 : TreeRoutes.Medal(treeRoute, inputValue, elapsedTime18);
        float num = isEnabled4 || displayText == null ? 0f : targetRecords.Get(displayText);
        if (isEnabled4)
        {
            UpdateTargetGameState(inputValue, num, false, flag);

            return;
        }

        if (inputValue < 0f)
        {
            instance2.Show("No hits", 3f);
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);
            trainer.Stats.CancelRun();

            return;
        }

        NewBest = !SlowMo.Active && (num <= 0f || (flag ? inputValue < num : inputValue > num)) && (flag || inputValue > 0f);
        if (NewBest)
        {
            targetRecords.Set(displayText, inputValue);
        }

        string text                = Medal >= 1 ? BuildTargetGameText3("   ", Packs.MedalName(Medal)) : "";
        Banner field               = instance2;
        string resultText          = ResultText;
        string capturedDisplayText = text;
        string capturedDisplayText2;
        if (NewBest)
        {
            capturedDisplayText2 = "   New best";
        }
        else
        {
            capturedDisplayText2 = SlowMo.Active ? "   Slow motion" : "";
        }

        field.Show(BuildTargetGameText4(resultText, capturedDisplayText, capturedDisplayText2), 4f, Medal < 1 || NewBest ? null : Packs.MedalColour(Medal));
        PracticeTheme.AddComponent(NewBest                                                                    || Medal == 3 ? PracticeTheme.Sfx.Best : PracticeTheme.Sfx.Finish);
        UpdateTargetGameState2(true,  0.5f, 0.1f);
        UpdateTargetGameState2(false, 0.5f, 0.1f);
        UpdateTargetGameState(inputValue, num, NewBest && num > 0f, flag);
    }

    private void UpdateTargetGameState(float inputValue, float inputValue2, bool inputEnabled, bool inputEnabled2)
    {
        if (inputValue < 0f)
        {
            trainer.Stats.CancelRun();
        }
        else if (Mode == 0)
        {
            trainer.Stats.EndRun(ResultText, inputValue, inputValue2 > 0f ? inputValue2 : -1f, inputEnabled, -1, -1, Medal);
        }
        else
        {
            trainer.Stats.EndRun(ResultText, -1f, -1f, inputEnabled, Mathf.RoundToInt(inputValue), inputValue2 > 0f ? Mathf.RoundToInt(inputValue2) : -1);
        }
    }

    private void AddState3(float inputValue, Transform inputTransform, float inputValue2, bool inputEnabled)
    {
        instance.Begin();
        if (State == Phase.Playing || State == Phase.Done)
        {
            int num = ComputeTargetGameValue2();
            foreach (TargetGameHelper item in items)
            {
                if (treeRoute != null && !item.IsAvailable && item.selectedIndex == num + 1 && State == Phase.Playing)
                {
                    instance.Add(ComputeTargetGameValue3(item, inputValue, inputValue2), elapsedTime15, GetPosition(inputTransform), 0.3f, 0.7f, null);
                }
                else
                {
                    if (!item.IsAvailable && isEnabled && item.selectedIndex != num)
                    {
                        continue;
                    }

                    float alpha = 1f;
                    float grow  = 1f;
                    if (item.IsAvailable)
                    {
                        float num2 = Mathf.Clamp01((inputValue - item.elapsedTime4) / 0.28f);
                        if (num2 >= 1f)
                        {
                            continue;
                        }

                        grow  = item.isEnabled ? 1f + 1.2f * num2 : 1f - 0.6f * num2;
                        alpha = 1f - num2;
                    }
                    else if (item.elapsedTime3 > 0f && inputValue - item.elapsedTime2 > item.elapsedTime3 - 1f)
                    {
                        alpha = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Cos(inputValue * 20f));
                    }

                    instance.Add(ComputeTargetGameValue3(item, inputValue, inputValue2), elapsedTime15, GetPosition(inputTransform), alpha, grow, null);
                }
            }
        }

        if (inputEnabled && !Active)
        {
            if (!PreviewTrees && CurrentSettings.TargetLayout.Value != 2)
            {
                List<Vector3> targets = trainer.Route.targets;
                for (int i = 0; i < targets.Count; i++)
                {
                    instance.Add(targets[i], CurrentSettings.TargetRadius * inputValue2, GetPosition(inputTransform), 0.55f, 1f, (i + 1).ToString());
                }
            }
            else
            {
                TreeRoute treeRoute = TreeRoutes.For(CurrentSettings.TreeRoutePick.Value, GetPosition(inputTransform), inputValue2, out string _);
                if (treeRoute != null)
                {
                    for (int j = 0; j < treeRoute.Steps.Count; j++)
                    {
                        for (int k = 0; k < treeRoute.Steps[j].Length; k++)
                        {
                            TargetViews field               = instance;
                            Vector3     at                  = treeRoute.Steps[j][k];
                            float       radius              = CurrentSettings.TargetRadius * inputValue2;
                            Vector3     head                = GetPosition(inputTransform);
                            string      capturedDisplayText = (j + 1).ToString();
                            string      capturedDisplayText2;
                            if (treeRoute.Steps[j].Length > 1)
                            {
                                capturedDisplayText2 = k == 0 ? "a" : "b";
                            }
                            else
                            {
                                capturedDisplayText2 = "";
                            }

                            field.Add(at, radius, head, 0.55f, 1f, BuildTargetGameText3(capturedDisplayText, capturedDisplayText2));
                        }
                    }
                }
            }
        }

        instance.End();
    }

    public void Guides(Guide guide, Vector3 head, float scale, float now)
    {
        if (State != Phase.Playing)
        {
            return;
        }

        if (treeRoute != null || isEnabled)
        {
            int     num  = ComputeTargetGameValue2();
            Vector3 val  = Vector3.zero;
            int     num2 = 0;
            foreach (TargetGameHelper item in items)
            {
                if (!item.IsAvailable && item.selectedIndex == num)
                {
                    Vector3 val2 = ComputeTargetGameValue3(item, now, scale);
                    guide.FromYou(head, val2, elapsedTime15, scale);
                    val += val2;
                    num2++;
                }
            }

            if (num2 == 0 || treeRoute == null)
            {
                return;
            }

            val /= num2;
            {
                foreach (TargetGameHelper item2 in items)
                {
                    if (!item2.IsAvailable && item2.selectedIndex == num + 1)
                    {
                        guide.Onwards(val, ComputeTargetGameValue3(item2, now, scale), elapsedTime15, scale);
                    }
                }

                return;
            }
        }

        if (Mode != 0)
        {
            return;
        }

        Vector3? val3 = null;
        float    num3 = float.MaxValue;
        foreach (TargetGameHelper item3 in items)
        {
            if (!item3.IsAvailable)
            {
                Vector3 val4         = ComputeTargetGameValue3(item3, now, scale);
                Vector3 val5         = val4 - head;
                float   sqrMagnitude = val5.sqrMagnitude;
                if (sqrMagnitude < num3)
                {
                    num3 = sqrMagnitude;
                    val3 = val4;
                }
            }
        }

        if (val3.HasValue && num3 > 36f * scale * scale)
        {
            guide.FromYou(head, val3.Value, elapsedTime15, scale);
        }
    }

    private static void UpdateTargetGameState2(bool inputEnabled, float inputValue, float inputValue2)
    {
        try
        {
            if (AreDifferent(GetInstance(), null))
            {
                StartVibration(GetInstance(), inputEnabled, inputValue, inputValue2);
            }
        }
        catch (Exception) { }
    }

    public string AddOwn(Vector3 at)
    {
        List<Vector3> targets = trainer.Route.targets;
        if (targets.Count >= 30)
        {
            return "That's the most targets a layout can have";
        }

        targets.Add(at);
        trainer.Routes.Save(trainer.Slot);
        targetRecords.RemoveContaining(BuildTargetGameText3("own", trainer.Slot.ToString()));

        return BuildTargetGameText4("Target ", targets.Count.ToString(), " placed");
    }

    public string ClearOwn()
    {
        List<Vector3> targets = trainer.Route.targets;
        if (targets.Count != 0)
        {
            targets.Clear();
            trainer.Routes.Save(trainer.Slot);
            targetRecords.RemoveContaining(BuildTargetGameText3("own", trainer.Slot.ToString()));

            return "Your targets removed";
        }

        return "You haven't placed any targets";
    }

    private string PlaceForResult(int inputIndex)
    {
        string[] array = new string[6];
        array[0] = "tree2-";
        array[1] = TreeRoutes.PlaceFor(CurrentVector3);
        array[2] = "-";
        array[3] = inputIndex.ToString();
        array[4] = "-size";
        array[5] = CurrentSettings.TargetSize.Value.ToString();

        return Concat(array);
    }

    public TreeRoute TreeAt(int index)
    {
        index = Mathf.Clamp(index, 0, TreeRoutes.Kinds.Length - 1);
        float num = GetUnscaledTime();
        if (treeRouteArray[index] == null || num >= floatArray[index])
        {
            float scale = AreDifferent(GetInstance2(), null) ? Mathf.Max(0.2f, GetScale(GetInstance2())) : 1f;
            treeRouteArray[index] = TreeRoutes.For(index, CurrentVector3, scale, out stringArray[index]);
            floatArray[index]     = num + 1f;
        }

        return treeRouteArray[index];
    }

    public bool TreeIsMadeForHere(int index)
    {
        TreeAt(index);

        return AreDifferent2(stringArray[index], "forest");
    }

    public string TreeBest(int index)
    {
        float num = targetRecords.Get(PlaceForResult(index));
        if (!(num <= 0f))
        {
            return Trainer.Clock(num);
        }

        return null;
    }

    public int TreeMedal(int index)
    {
        float num = targetRecords.Get(PlaceForResult(index));
        if (!(num > 0f))
        {
            return -1;
        }

        return TreeRoutes.Medal(TreeAt(index), num, GetValue1f);
    }

    public string TreePar(int index)
    {
        (float, float, float) tuple = TreeRoutes.Par(TreeAt(index), GetValue1f);
        if (tuple.Item1 > 0f)
        {
            return Concat(new string[6]
            {
                    "Gold ",
                    GetFloorToInt(tuple.Item1),
                    " · silver ",
                    GetFloorToInt(tuple.Item2),
                    " · bronze ",
                    GetFloorToInt(tuple.Item3),
            });
        }

        return "";
    }

    public float TreeGold(int index) => TreeRoutes.Par(TreeAt(index), GetValue1f).Gold;

    private string BuildTargetGameText()
    {
        if (CurrentSettings.TargetLayout.Value == 2)
        {
            return PlaceForResult(CurrentSettings.TreeRoutePick.Value);
        }

        bool   flag;
        string text = (flag = CurrentSettings.TargetLayout.Value == 1) ? BuildTargetGameText3("own", trainer.Slot.ToString()) : BuildTargetGameText3("around", CurrentSettings.TargetArea.Value.ToString());
        string text2 = Concat(new string[5]
        {
                "size",
                CurrentSettings.TargetSize.Value.ToString(),
                "-",
                text,
                CurrentSettings.TargetMoving.Value ? "-moving" : "",
        });

        return CurrentSettings.TargetMode.Value switch
               {
                       1     => BuildTargetGameText3("rush-",         text2),
                       2     => BuildTargetGameText3("endless-",      text2),
                       3     => BuildTargetGameText3("reaction-size", CurrentSettings.TargetSize.Value.ToString()),
                       var _ => BuildTargetGameText5("clear-", flag ? "" : BuildTargetGameText3(CurrentSettings.TargetCount.Value.ToString(), "-"), text2, CurrentSettings.TargetChain.Value ? "-chain" : ""),
               };
    }

    public static string ModeName(int mode) =>
            mode switch
            {
                    1     => "60 s rush",
                    2     => "Endless",
                    3     => "Reaction",
                    var _ => "Clear all",
            };

    private string BuildTargetGameText2(int inputIndex, float inputValue) =>
            inputIndex switch
            {
                    3     => BuildTargetGameText3(Mathf.RoundToInt(inputValue).ToString(), " ms"),
                    0     => Trainer.Clock(inputValue),
                    var _ => BuildTargetGameText3(Mathf.RoundToInt(inputValue).ToString(), Mathf.RoundToInt(inputValue) == 1 ? " target" : " targets"),
            };

    public string Describe()
    {
        if (CurrentSettings.TargetLayout.Value == 2)
        {
            return BuildTargetGameText4("Tree route · ", RouteInfo, " · one step at a time");
        }

        int    value = CurrentSettings.TargetMode.Value;
        string text  = BuildTargetGameText3(new string[3] { "small", "normal", "big", }[Mathf.Clamp(CurrentSettings.TargetSize.Value, 0, 2)], " size");
        if (value != 3)
        {
            bool   flag;
            string text2;
            if (flag = CurrentSettings.TargetLayout.Value == 1)
            {
                text2 = BuildTargetGameText5("your own ", OwnCount.ToString(), " on route ", (trainer.Slot + 1).ToString());
            }
            else if (CurrentSettings.TargetsWholeMap)
            {
                text2 = value == 2 ? "far area" : "the whole map";
            }
            else
            {
                text2 = BuildTargetGameText3(new string[3] { "close", "medium", "far", }[Mathf.Clamp(CurrentSettings.TargetArea.Value, 0, 2)], " area");
            }

            string text3 = Concat(new string[6]
            {
                    ModeName(value),
                    " · ",
                    value != 0 || flag ? "" : BuildTargetGameText3(CurrentSettings.TargetCount.Value.ToString(), " targets · "),
                    text2,
                    " · ",
                    text,
            });

            if (CurrentSettings.TargetMoving.Value)
            {
                text3 = BuildTargetGameText3(text3, " · moving");
            }

            if (value == 0 && CurrentSettings.TargetChain.Value)
            {
                text3 = BuildTargetGameText3(text3, " · one at a time");
            }

            return text3;
        }

        return BuildTargetGameText5("Reaction · ", Rounds.ToString(), " rounds · ", text);
    }

    public bool OnWrist(float now)
    {
        if (!Active)
        {
            if (State == Phase.Done)
            {
                return now - elapsedTime9 < 6f;
            }

            return false;
        }

        return true;
    }

    public string Clock(float now)
    {
        if (State == Phase.Done)
        {
            if (!(Result < 0f))
            {
                return BuildTargetGameText2(Mode, Result);
            }

            return "—";
        }

        if (State == Phase.Countdown)
        {
            if (Mode != 1)
            {
                if (Mode == 3)
                {
                    return "—";
                }

                return Trainer.Clock(0f);
            }

            return Trainer.Clock(elapsedTime14);
        }

        switch (Mode)
        {
            case 3:
                if (items2.Count <= 0)
                {
                    return "—";
                }

                return BuildTargetGameText3(Mathf.RoundToInt(items2[items2.Count - 1] * 1000f).ToString(), " ms");

            default:
                return Trainer.Clock(now - elapsedTime8);

            case 1:
                return Trainer.Clock(Mathf.Max(0f, elapsedTime14 - (now - elapsedTime8)));
        }
    }

    public (string, Color) Line(float now)
    {
        switch (State)
        {
            case Phase.Countdown:
                return (Note ?? "Get ready", Color.white);

            default:
                switch (Mode)
                {
                    default:
                        if (treeRoute != null)
                        {
                            float? num2 = ComputeTargetGameValue5(now);
                            string text;
                            if (!num2.HasValue)
                            {
                                text = "";
                            }
                            else
                            {
                                float valueOrDefault = num2.GetValueOrDefault();
                                text = BuildTargetGameText4(" · ", valueOrDefault.ToString(valueOrDefault < 10f ? "0.0" : "0"), " m");
                            }

                            string text2 = text;

                            return (Concat(new string[5]
                                       {
                                               "Step ",
                                               Mathf.Min(Broken + 1, Total).ToString(),
                                               " of ",
                                               Total.ToString(),
                                               text2,
                                       }), Color.white);
                        }

                        if (isEnabled5)
                        {
                            float? num2 = ComputeTargetGameValue5(now);
                            if (num2.HasValue)
                            {
                                float valueOrDefault2 = num2.GetValueOrDefault();

                                return (BuildTargetGameText5((Total - Broken).ToString(), " left · nearest ", valueOrDefault2.ToString(valueOrDefault2 < 10f ? "0.0" : "0"), " m"), Color.white);
                            }
                        }

                        return (BuildTargetGameText3((Total - Broken).ToString(), " left"), Color.white);

                    case 1:
                        return (BuildTargetGameText3(Broken.ToString(), " broken"), Color.white);

                    case 2:
                        return (Concat(new string[5]
                                   {
                                           Broken.ToString(),
                                           " broken · ",
                                           (3 - Missed).ToString(),
                                           3  - Missed == 1 ? " life" : " lives",
                                           " left",
                                   }), Color.white);

                    case 3:
                        return (BuildTargetGameText5("Round ", Round.ToString(), " of ", selectedIndex7.ToString()), Color.white);
                }

            case Phase.Done:
                if (!NewBest)
                {
                    float num = displayText != null ? targetRecords.Get(displayText) : 0f;

                    return (num > 0f ? BuildTargetGameText3("Best ", BuildTargetGameText2(Mode, num)) : "", Trainer.TextLo);
                }

                return ("New best", PracticeTheme.themeColor3);
        }
    }

    private float? ComputeTargetGameValue5(float inputValue)
    {
        GorillaTagger val = GetInstance();
        if (!AreEqual2(val, null) && !AreEqual2(val.mainCamera, null))
        {
            Vector3 val2  = GetPosition(GetTransform(val.mainCamera));
            float   scale = AreDifferent(GetInstance2(), null) ? Mathf.Max(0.2f, GetScale(GetInstance2())) : 1f;
            float   num   = float.MaxValue;
            foreach (Vector3 item in LiveSpots(inputValue, scale))
            {
                num = Mathf.Min(num, Vector3.Distance(val2, item));
            }

            if (!(num < float.MaxValue))
            {
                return null;
            }

            return num;
        }

        return null;
    }

    public List<Vector3> LiveSpots(float now, float scale)
    {
        List<Vector3> list = new();
        int           num  = ComputeTargetGameValue2();
        foreach (TargetGameHelper item in items)
        {
            if (!item.IsAvailable && (!isEnabled || item.selectedIndex == num))
            {
                list.Add(ComputeTargetGameValue3(item, now, scale));
            }
        }

        return list;
    }

    public void HideBanner() => instance2.Hide();

    internal static string GetFloorToInt(float inputValue) => BuildTargetGameText4(Mathf.FloorToInt(inputValue / 60f).ToString(), ":", (inputValue % 60f).ToString("00.#"));

    private static Random CreateRandom() => new();

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static string BuildTargetGameText3(string inputText, string inputText2) => inputText + inputText2;

    private static string BuildTargetGameText4(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static float GetTime() => Time.time;

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static double GetCos(double inputValue) => Math.Cos(inputValue);

    private static double GetSin(double inputValue) => Math.Sin(inputValue);

    private static int GetNext(Random inputRandom, int inputIndex) => inputRandom.Next(inputIndex);

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static bool AreDifferent2(string inputText, string inputText2) => inputText != inputText2;

    private static string BuildTargetGameText5(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static bool AreEqual(string inputText, string inputText2) => inputText == inputText2;

    private static bool AreEqual2(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private sealed class TargetGameHelper
    {

        public float elapsedTime;

        public float elapsedTime2;

        public float elapsedTime3;

        public float elapsedTime4;

        public bool isEnabled;

        public bool isEnabled2;

        public bool isEnabled3;

        public int     selectedIndex;
        public Vector3 worldPosition;

        public Vector3 worldPosition2;

        public bool IsAvailable
        {
            get
            {
                if (!isEnabled && !isEnabled2)
                {
                    return isEnabled3;
                }

                return true;
            }
        }
    }

    public sealed class Setup
    {

        public bool Chain;

        public int Count = 10;
        public int Mode;

        public bool Moving;

        public bool Own;

        public bool Quiet;

        public float Radius = 0.2f;

        public float Reach = 12f;

        public int Rounds = 10;

        public TreeRoute Route;

        public float RushLength = 60f;

        public bool WholeMap;
    }

    [Serializable]
    private sealed class TargetGameCallbackState
    {
        public static readonly TargetGameCallbackState instance = new();

        public static Predicate<TargetGameHelper> inactiveTargetPredicate;

        internal bool CheckTargetGameState(TargetGameHelper inputTargetGameHelper) => !inputTargetGameHelper.IsAvailable;
    }

    private sealed class TargetGameCallbackState2
    {
        public float elapsedTime;

        public TargetGame targetGame;

        internal bool CheckTargetGameState(TargetGameHelper inputTargetGameHelper)
        {
            if (inputTargetGameHelper.IsAvailable && elapsedTime - inputTargetGameHelper.elapsedTime4 > 0.28f)
            {
                return targetGame.State == Phase.Playing;
            }

            return false;
        }
    }

    private sealed class TargetGameCallbackState3
    {
        public float elapsedTime;

        public float elapsedTime2;

        public List<Vector3> items;

        public TargetGame targetGame;

        internal bool CheckTargetGameState((Vector3 At, float When) inputVector3AtFloatWhen) => elapsedTime - inputVector3AtFloatWhen.When > 1.5f;

        internal bool CheckTargetGameState2(Vector3 inputPosition)
        {
            if (targetGame.items3.Exists(tuple =>
                                         {
                                             Vector3 val = tuple.At - inputPosition;

                                             return val.sqrMagnitude < elapsedTime2 * elapsedTime2;
                                         }))
            {
                return false;
            }

            return !items.Exists(val2 =>
                                 {
                                     Vector3 val = val2 - inputPosition;

                                     return val.sqrMagnitude < 0.25f;
                                 });
        }
    }

    private sealed class TargetGameCallbackState4
    {

        public TargetGameCallbackState3 targetGameCallbackState3;
        public Vector3                  worldPosition;

        internal bool CheckTargetGameState((Vector3 At, float When) inputVector3AtFloatWhen)
        {
            Vector3 val = inputVector3AtFloatWhen.At - worldPosition;

            return val.sqrMagnitude < targetGameCallbackState3.elapsedTime2 * targetGameCallbackState3.elapsedTime2;
        }

        internal bool CheckTargetGameState2(Vector3 inputPosition)
        {
            Vector3 val = inputPosition - worldPosition;

            return val.sqrMagnitude < 0.25f;
        }
    }
}