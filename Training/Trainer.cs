using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using BepInEx.Logging;
using GorillaLocomotion;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public sealed class Trainer : MonoBehaviour
{
    public enum Phase
    {
        Idle,
        Armed,
        Running,
        Finished,
    }

    private const float elapsedTime = 600f;

    private const int selectedIndex = 20;

    public static readonly Color TextLo = new(0.55f, 0.72f, 0.82f);

    private readonly Dictionary<string, GhostClip> entriesByKey = new();

    private readonly List<float> items = new();

    private Coroutine coroutine;

    private string displayText = "";

    private float elapsedTime3;

    private float elapsedTime4;

    private float elapsedTime5;

    private float elapsedTime6;

    private float elapsedTime7;

    private float elapsedTime8;

    private GhostClip ghostClip;

    private GhostClip ghostClip2;

    private Guide guide;

    private bool isEnabled4;

    private ManualLogSource manualLogSource;

    private Markers markers;

    private int selectedIndex5;

    private Color themeColor = Color.white;

    static Trainer() { }

    public Settings S { get; private set; }

    public Routes Routes { get; private set; }

    public Phase State { get; private set; }

    public bool Paused { get; private set; }

    public bool Watching { get; private set; }

    public bool StopwatchRunning { get; private set; }

    public float? Gap { get; private set; }

    public float? LastDelta { get; private set; }

    public float LastTime { get; private set; } = -1f;

    public int Lap { get; private set; }

    public int Next { get; private set; }

    public GhostView View { get; private set; }

    public GhostSource Source { get; private set; }

    public Wrist WristView { get; private set; }

    public Vector3? GhostAt { get; private set; }

    public TargetGame Targets { get; private set; }

    public TagGame Tag { get; private set; }

    public Drills Drills { get; private set; }

    public WallTrainer Walls { get; private set; }

    public Packs Packs { get; private set; }

    public Stats Stats { get; private set; }

    public ReportCard Card { get; private set; }

    public int MenuPage { get; set; } = -1;

    public int Slot => S.Slot.Value;

    public int Mode => S.Mode.Value;

    public RouteData Route => Routes[Slot];

    public Vector3? DemoFingertip { get; set; }

    public GhostClip RaceClip
    {
        get
        {
            if (Mode == 2)
            {
                return null;
            }

            bool    flag    = Mode            == 1;
            bool    flag2   = S.Against.Value == 0;
            Trainer trainer = this;
            Routes  routes  = Routes;
            int     slot    = Slot;
            string  kind;
            if (flag)
            {
                kind = flag2 ? "bestlap" : "lastlap";
            }
            else
            {
                kind = flag2 ? "best" : "last";
            }

            return trainer.LoadResult(routes.GhostPath(slot, kind));
        }
    }

    private GhostClip CurrentGhostClip
    {
        get
        {
            GhostClip ghostClip;
            if (Mode != 1)
            {
                ghostClip = LoadResult(Routes.GhostPath(Slot, "last"));
                if (ghostClip == null)
                {
                    return LoadResult(Routes.GhostPath(Slot, "best"));
                }
            }
            else
            {
                ghostClip = LoadResult(Routes.GhostPath(Slot, "lastlap")) ?? LoadResult(Routes.GhostPath(Slot, "bestlap"));
            }

            return ghostClip;
        }
    }

    private string DisplayText
    {
        get
        {
            RouteData route = Route;
            if (!route.hasStart)
            {
                return "Place a start ring";
            }

            if (Mode == 0 && !route.hasFinish)
            {
                return "Place a finish ring";
            }

            return BuildTrainerText4("Go to the start ring · ", BuildTrainerText(route.start));
        }
    }

    public float RunTime
    {
        get
        {
            if (Mode == 2)
            {
                if (!StopwatchRunning)
                {
                    return elapsedTime5;
                }

                return elapsedTime5 + GetTime() - elapsedTime4;
            }

            switch (State)
            {
                case Phase.Idle:
                    if (!(LastTime <= 0f))
                    {
                        return LastTime;
                    }

                    return 0f;

                default:
                    return 0f;

                case Phase.Running:
                    return GetTime() - elapsedTime3;

                case Phase.Finished:
                    return LastTime;
            }
        }
    }

    public string PhaseText
    {
        get
        {
            if (Paused)
            {
                return "Off in public lobbies";
            }

            if (Watching)
            {
                return "Watching a replay";
            }

            if (Packs.Running)
            {
                return "Training pack running";
            }

            if (Targets.Active)
            {
                return "Target game running";
            }

            if (!Tag.Active)
            {
                if (Mode != 2)
                {
                    switch (State)
                    {
                        default:
                            return DisplayText;

                        case Phase.Armed:
                            return "Leave the start ring to go";

                        case Phase.Running:
                            if (Mode != 1)
                            {
                                return "Running";
                            }

                            return BuildTrainerText4("Lap ", Lap.ToString());

                        case Phase.Finished:
                            return "Finished";
                    }
                }

                if (StopwatchRunning)
                {
                    return "Running";
                }

                if (!(elapsedTime5 > 0f))
                {
                    return "Ready";
                }

                return "Stopped";
            }

            return "Tag round running";
        }
    }

    public string BestText
    {
        get
        {
            if (Mode == 2)
            {
                return "None";
            }

            float num = Mode == 1 ? Route.bestLap : Route.best;
            if (!(num > 0f))
            {
                return "None yet";
            }

            return Clock(num);
        }
    }

    public string BestSub
    {
        get
        {
            if (Mode != 2)
            {
                return BuildTrainerText6("Route ", (Slot + 1).ToString(), Mode == 1 ? " · best lap" : " · start to finish");
            }

            return "The stopwatch keeps no records";
        }
    }

    public string GapText
    {
        get
        {
            if (State == Phase.Running && Gap.HasValue)
            {
                return Delta(Gap.Value);
            }

            if ((State == Phase.Finished || State == Phase.Idle) && LastDelta.HasValue)
            {
                return Delta(LastDelta.Value);
            }

            return "—";
        }
    }

    public Color GapColour
    {
        get
        {
            float? num = State == Phase.Running ? Gap : LastDelta;
            if (num.HasValue && !AreEqual2(GapText, "—"))
            {
                return PracticeTheme.GetAbs(num.Value);
            }

            return Color.white;
        }
    }

    public string GapSub
    {
        get
        {
            if (Mode == 2)
            {
                return "No ghost for the stopwatch";
            }

            if (!S.Race.Value)
            {
                return "Ghost is off";
            }

            if (RaceClip != null)
            {
                if (Mathf.Abs(S.GhostSpeed.Value - 1f) <= 0.01f)
                {
                    if (S.Against.Value == 0)
                    {
                        return "Racing your best";
                    }

                    return "Racing your last run";
                }

                return "Gap only shows at 1x speed";
            }

            return "No ghost yet: finish a run first";
        }
    }

    public string RouteSummary
    {
        get
        {
            RouteData route               = Route;
            string    capturedDisplayText = BuildTrainerText5("Route ", (Slot + 1).ToString(), " · ", route.hasStart ? BuildTrainerText6("start ", BuildTrainerText(route.start), " away") : "no start ring");
            if (Mode == 0)
            {
                capturedDisplayText = BuildTrainerText6(capturedDisplayText, " · ", route.hasFinish ? BuildTrainerText6("finish ", BuildTrainerText(route.finish), " away") : "no finish ring");
            }

            int count = route.checkpoints.Count;

            return BuildTrainerText5(capturedDisplayText, " · ", count.ToString(), count == 1 ? " checkpoint" : " checkpoints");
        }
    }

    public string StartInfo
    {
        get
        {
            if (!Route.hasStart)
            {
                return "Not placed yet";
            }

            return BuildTrainerText4(BuildTrainerText(Route.start), " from you");
        }
    }

    public string FinishInfo
    {
        get
        {
            if (Mode != 1)
            {
                if (!Route.hasFinish)
                {
                    return "Not placed yet";
                }

                return BuildTrainerText4(BuildTrainerText(Route.finish), " from you");
            }

            return "Laps finish back at the start ring";
        }
    }

    public string CheckpointInfo
    {
        get
        {
            if (Route.checkpoints.Count != 0)
            {
                return BuildTrainerText4(Route.checkpoints.Count.ToString(), " placed, passed in order");
            }

            return "None yet. Add them in the order you'll pass them";
        }
    }

    public string GhostInfo
    {
        get
        {
            bool      flag  = Mode == 1;
            RouteData route = Route;
            bool      flag2 = GetExists(Routes.GhostPath(Slot, flag ? "bestlap" : "best")) || entriesByKey.ContainsKey(Routes.GhostPath(Slot, flag ? "bestlap" : "best"));
            bool      flag3 = GetExists(Routes.GhostPath(Slot, flag ? "lastlap" : "last")) || entriesByKey.ContainsKey(Routes.GhostPath(Slot, flag ? "lastlap" : "last"));
            if (!flag2 && !flag3)
            {
                return BuildTrainerText6("None saved for route ", (Slot + 1).ToString(), " yet");
            }

            float num  = flag ? route.bestLap : route.best;
            float num2 = flag ? route.lastLap : route.last;

            return Concat(new string[6]
            {
                    "Route ",
                    (Slot + 1).ToString(),
                    ": best ",
                    !flag2 || num <= 0f ? "none" : Clock(num),
                    " · last ",
                    !flag3 || num2 <= 0f ? "none" : Clock(num2),
            });
        }
    }

    private Vector3 CurrentVector3
    {
        get
        {
            if (AreDifferent(GetInstance(), null) && AreDifferent(GetInstance().mainCamera, null))
            {
                return GetPosition(GetTransform(GetInstance().mainCamera));
            }

            return Vector3.zero;
        }
    }

    public float HeadYaw
    {
        get
        {
            GameObject capturedHostObject = AreDifferent(GetInstance(), null) ? GetInstance().mainCamera : null;
            if (!AreEqual(capturedHostObject, null))
            {
                Vector3 val = GetForward(GetTransform(capturedHostObject));
                val.y = 0f;
                if (!(val.sqrMagnitude <= 0.0001f))
                {
                    Quaternion val2 = Quaternion.LookRotation(val);

                    return val2.eulerAngles.y;
                }

                return 0f;
            }

            return 0f;
        }
    }

    public bool MovingYou => coroutine != null;

    private void Update()
    {
        if (S == null)
        {
            return;
        }

        PracticeTheme.Lerp();
        SlowMo.Tick(PracticeLobbyPolicy.GetFalse);
        GorillaTagger val  = GetInstance();
        GTPlayer      val2 = GetInstance2();
        if (AreEqual(val, null) || AreEqual(val.mainCamera, null) || AreEqual(val2, null))
        {
            return;
        }

        if (PracticeLobbyPolicy.GetFalse)
        {
            Paused = false;
            if (Source == null)
            {
                Source = GhostSource.Find();
                if (Source == null)
                {
                    return;
                }

                Source.Refresh();
                View = new GhostView(Source);
                ManualLogSource field = manualLogSource;
                if (field != null)
                {
                    SetLogInfo(field, BuildTrainerText4("Ghost: ", View.Report));
                }
            }

            Source.Refresh();
            Vector3 capturedWorldPosition = GetPosition(GetTransform(val.mainCamera));
            float   num                   = GetTime();
            bool    flag                  = Targets.Active || Tag.Active || Packs.Active;
            if (!Watching && !flag)
            {
                if (Mode != 0)
                {
                    if (Mode == 1)
                    {
                        UpdateTrainerState4(capturedWorldPosition, num);
                    }
                }
                else
                {
                    UpdateTrainerState3(capturedWorldPosition, num);
                }
            }

            if (State == Phase.Running && Mode != 2 && num >= elapsedTime7)
            {
                CaptureState(num);
            }

            if (!flag)
            {
                HideState(capturedWorldPosition, num);
                AddState2(capturedWorldPosition);
            }
            else
            {
                View?.Hide();
                markers.HideAll();
                GhostAt = null;
            }

            float num2 = Mathf.Max(0.2f, GetScale(val2));
            Targets.PreviewTrees = MenuPage == 8;
            Targets.Tick(num, GetTransform(val.mainCamera), val.leftHandTransform, val.rightHandTransform, num2, MenuPage == 4 && S.TargetLayout.Value != 0 || MenuPage == 8);
            Tag.Tick(num, GetTransform(val.mainCamera), val.leftHandTransform, val.rightHandTransform, GetAveragedVelocity(val2));
            Packs.Tick(num, GetTransform(val.mainCamera), num2);
            Drills.Tick(num, val, val2, num2, flag);
            Walls.Tick(num, val, val2);
            Stats   stats = Stats;
            float   dt    = GetDeltaTime();
            Vector3 val3  = GetAveragedVelocity(val2);
            stats.Tick(num, dt, val3.magnitude / num2, !Drills.Grounded, MovingYou);
            if (Card.Showing && (Tablet.IsOut || Tag.State == TagGame.Phase.Countdown || Targets.State == TargetGame.Phase.Countdown))
            {
                Card.Hide();
            }

            Card.Tick(GetTransform(val.mainCamera), num2);
            UpdateTrainerState(capturedWorldPosition, num2, num, flag);
            WristView.Touch(ComputeTrainerValue(val), num);
            HideState2(val, val2, num);
        }
        else
        {
            if (!Paused)
            {
                ToggleStopwatchState();
            }

            HideState3(val, val2);
        }
    }

    private void OnDisable()
    {
        if (S != null && Packs != null)
        {
            ToggleStopwatchState();
        }
    }

    private void OnDestroy()
    {
        View?.Dispose();
        markers?.Dispose();
        WristView?.Dispose();
        guide?.Dispose();
        Card?.Dispose();
        Stats?.Save();
        Targets?.Dispose();
        Tag?.Dispose();
        Drills?.Dispose();
        Walls?.Dispose();
        Packs?.Dispose();
        SlowMo.Restore();
        PracticeTheme.SetLength();
        PracticeUiResources.Clear();
    }

    public void Init(Settings settings, string folder, ManualLogSource logger)
    {
        S                           = settings;
        manualLogSource             = logger;
        Routes                      = new Routes(folder);
        PracticeTheme.valueProvider = () => S.Sounds.Value;
        PracticeUiResources.Add();
        markers = new Markers();
        Stats   = new Stats(folder);
        Card    = new ReportCard();
        Stats.Reported += inputReport =>
                          {
                              if (!Packs.Active)
                              {
                                  Card.Show(inputReport, metresPerSecond => S.Speed(metresPerSecond));
                              }
                          };

        WristView           = new Wrist();
        guide               = new Guide();
        Targets             = new TargetGame(this, folder);
        Tag                 = new TagGame(this, folder);
        Drills              = new Drills(this, folder);
        Walls               = new WallTrainer(this, folder);
        Packs               = new Packs(this, folder);
        WristView.Stats     = Stats;
        WristView.Packs     = Packs;
        WristView.SpeedText = inputValue => S.Speed(inputValue);
    }

    private Vector3? ComputeTrainerValue(GorillaTagger inputGorillaTagger)
    {
        if (!DemoFingertip.HasValue)
        {
            VRMapIndex val = AreDifferent(inputGorillaTagger.offlineVRRig, null) ? inputGorillaTagger.offlineVRRig.rightIndex : null;
            if (val != null && !AreEqual(val.fingerBone2, null) && !AreEqual(val.fingerBone3, null))
            {
                return GetPosition(val.fingerBone3) + (GetPosition(val.fingerBone3) - GetPosition(val.fingerBone2)) * 0.8f;
            }

            return null;
        }

        return DemoFingertip;
    }

    private void UpdateTrainerState(Vector3 inputPosition, float inputValue, float inputValue2, bool inputEnabled)
    {
        guide.Begin();
        if (S.GuideLine.Value)
        {
            if (!Targets.Active)
            {
                if (!inputEnabled && !Watching && !CheckTrainerState(inputPosition, inputValue))
                {
                    UpdateTrainerState2(inputPosition, inputValue);
                }
            }
            else
            {
                Targets.Guides(guide, inputPosition, inputValue, inputValue2);
            }
        }

        guide.End();
    }

    private bool CheckTrainerState(Vector3 inputPosition, float inputValue)
    {
        if (!S.Hoops.Value)
        {
            return false;
        }

        RouteData route = Route;
        int       num   = Mathf.Min(route.hoops.Count, route.hoopYaws.Count);
        if (num != 0)
        {
            if (!Drills.HoopRunning && Mode != 2 && route.hasStart)
            {
                return false;
            }

            int num2 = Drills.HoopRunning ? Drills.HoopNext : 0;
            if (num2 < num)
            {
                guide.FromYou(inputPosition, route.hoops[num2], 0.3f * inputValue, inputValue, Drills.HoopRunning ? 1f : 0.7f);
                if (num2 + 1 < num)
                {
                    guide.Onwards(route.hoops[num2], route.hoops[num2 + 1], 0.3f * inputValue, inputValue);
                }

                return true;
            }

            return false;
        }

        return false;
    }

    private void UpdateTrainerState2(Vector3 inputPosition, float inputValue)
    {
        if (Mode == 2)
        {
            return;
        }

        RouteData route      = Route;
        float     ringRadius = S.RingRadius;
        bool      flag       = Mode == 1;
        if (State != Phase.Running && State != Phase.Armed)
        {
            if (route.hasStart && Vector3.Distance(inputPosition, route.start) > ringRadius + 3f * inputValue)
            {
                guide.FromYou(inputPosition, route.start, ringRadius, inputValue, 0.7f);
            }

            return;
        }

        Vector3? val;
        if (Next < route.checkpoints.Count)
        {
            val = route.checkpoints[Next];
        }
        else if (flag)
        {
            val = route.hasStart ? route.start : null;
        }
        else
        {
            val = route.hasFinish ? route.finish : null;
        }

        Vector3? val2;
        if (Next + 1 < route.checkpoints.Count)
        {
            val2 = route.checkpoints[Next + 1];
        }
        else if (Next + 1 != route.checkpoints.Count)
        {
            val2 = null;
        }
        else if (flag)
        {
            val2 = route.hasStart ? route.start : null;
        }
        else
        {
            val2 = route.hasFinish ? route.finish : null;
        }

        if (val.HasValue)
        {
            guide.FromYou(inputPosition, val.Value, ringRadius, inputValue);
            if (val2.HasValue)
            {
                guide.Onwards(val.Value, val2.Value, ringRadius, inputValue);
            }
        }
    }

    public string StartTreeRoute(int index)
    {
        GorillaTagger val              = GetInstance();
        GTPlayer      capturedGTPlayer = GetInstance2();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(capturedGTPlayer, null))
        {
            S.TreeRoutePick.Value = Mathf.Clamp(index, 0, TreeRoutes.Kinds.Length - 1);
            Packs.Stop(null);
            Tag.Stop(null);
            ClearState3(null);
            Watching = false;

            return Targets.Start(GetTransform(val.mainCamera), Mathf.Max(0.2f, GetScale(capturedGTPlayer)), null, S.TreeRoutePick.Value);
        }

        return "Can't start right now";
    }

    public void AbortRun()
    {
        if (State == Phase.Running || State == Phase.Armed)
        {
            ClearState3(null);
        }

        Watching = false;
    }

    public void MoveHeadFacing(Vector3 at, float yaw)
    {
        GTPlayer capturedGTPlayer = GetInstance2();
        if (!AreEqual(capturedGTPlayer, null))
        {
            float y = GetEulerAngles(GetTransform2(capturedGTPlayer)).y;
            MoveHead(at, Quaternion.Euler(0f, y + Mathf.DeltaAngle(HeadYaw, yaw), 0f));
        }
    }

    public GhostClip FindMovesClip()
    {
        int num = Source != null ? Source.Bones.Length : -1;
        for (int i = 0; i < 3; i++)
        {
            int      slot  = (Slot + i) % 3;
            string[] array = new string[4] { "best", "last", "bestlap", "lastlap", };
            foreach (string kind in array)
            {
                GhostClip ghostClip = LoadResult(Routes.GhostPath(slot, kind));
                if (ghostClip != null && ghostClip.Bones == num && ghostClip.Count >= 8)
                {
                    return ghostClip;
                }
            }
        }

        return null;
    }

    public string StartTag()
    {
        GorillaTagger val              = GetInstance();
        GTPlayer      capturedGTPlayer = GetInstance2();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(capturedGTPlayer, null))
        {
            Packs.Stop(null);
            Targets.Stop(null);
            ClearState3(null);
            Watching = false;

            return Tag.Start(GetTransform(val.mainCamera), Mathf.Max(0.2f, GetScale(capturedGTPlayer)));
        }

        return "Can't start right now";
    }

    public string StartPack(int index, int onlyStep = -1)
    {
        GorillaTagger val = GetInstance();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(GetInstance2(), null))
        {
            Targets.Stop(null);
            Tag.Stop(null);
            ClearState3(null);
            Watching = false;

            return Packs.Start(index, onlyStep);
        }

        return "Can't start right now";
    }

    private void ToggleStopwatchState()
    {
        Paused = true;
        ClearState3(null);
        Watching = false;
        if (StopwatchRunning)
        {
            ToggleStopwatch();
        }

        Packs.Stop(null);
        Targets.Stop(null);
        Tag.Stop(null);
        Drills.Hide();
        Walls.Hide();
        View?.Hide();
        markers.HideAll();
        guide.HideAll();
        WristView.Hide();
        Card.Hide();
        Stats.CancelRun();
    }

    public string StartTargets()
    {
        GorillaTagger val              = GetInstance();
        GTPlayer      capturedGTPlayer = GetInstance2();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(capturedGTPlayer, null))
        {
            Packs.Stop(null);
            Tag.Stop(null);
            ClearState3(null);
            Watching = false;

            return Targets.Start(GetTransform(val.mainCamera), Mathf.Max(0.2f, GetScale(capturedGTPlayer)));
        }

        return "Can't start right now";
    }

    public string AddTargetHere() => Targets.AddOwn(CurrentVector3);

    private bool CheckTrainerState2(Vector3 inputPosition, Vector3 inputPosition2)
    {
        Vector3 val = inputPosition - inputPosition2;

        return val.sqrMagnitude <= S.RingRadius * S.RingRadius;
    }

    private void UpdateTrainerState3(Vector3 inputPosition, float inputValue)
    {
        RouteData route = Route;
        if (!route.hasStart || !route.hasFinish)
        {
            if (State != Phase.Idle)
            {
                ClearState3(null);
            }

            return;
        }

        bool flag = CheckTrainerState2(inputPosition, route.start);
        switch (State)
        {
            case Phase.Armed:
                if (!flag)
                {
                    ClearState2(inputValue);
                }

                break;

            case Phase.Running:
            {
                float num = inputValue - elapsedTime3;
                if (Next < route.checkpoints.Count)
                {
                    if (CheckTrainerState2(inputPosition, route.checkpoints[Next]))
                    {
                        RunEncoder(num);
                    }
                }
                else if (CheckTrainerState2(inputPosition, route.finish) && num > 0.5f)
                {
                    CaptureState2(num, inputValue);

                    break;
                }

                if (flag && num > 1.5f)
                {
                    ClearState();
                    Say("Back at the start: run reset", TextLo);
                }
                else if (num > 600f)
                {
                    ClearState3("Run stopped after 10 minutes");
                }

                break;
            }

            case Phase.Idle:
            case Phase.Finished:
                if (flag)
                {
                    ClearState();
                }

                break;
        }
    }

    private void UpdateTrainerState4(Vector3 inputPosition, float inputValue)
    {
        RouteData route = Route;
        if (route.hasStart)
        {
            bool flag = CheckTrainerState2(inputPosition, route.start);
            switch (State)
            {
                case Phase.Armed:
                    if (!flag)
                    {
                        ClearState2(inputValue);
                        Lap = 1;
                    }

                    break;

                case Phase.Running:
                {
                    float num = inputValue - elapsedTime3;
                    if (!isEnabled4)
                    {
                        Vector3 val = inputPosition - route.start;
                        if (val.magnitude > S.RingRadius * 2.5f)
                        {
                            isEnabled4 = true;
                        }
                    }

                    if (Next < route.checkpoints.Count && CheckTrainerState2(inputPosition, route.checkpoints[Next]))
                    {
                        RunEncoder(num);
                    }

                    if (flag && isEnabled4 && Next >= route.checkpoints.Count)
                    {
                        CaptureState3(num, inputValue);
                    }
                    else if (num > 600f)
                    {
                        ClearState3("Lap stopped after 10 minutes");
                    }

                    break;
                }

                case Phase.Idle:
                case Phase.Finished:
                    if (flag)
                    {
                        ClearState();
                    }

                    break;
            }
        }
        else if (State != Phase.Idle)
        {
            ClearState3(null);
        }
    }

    private void ClearState()
    {
        State = Phase.Armed;
        Next  = 0;
        items.Clear();
        Gap        = null;
        ghostClip  = null;
        isEnabled4 = false;
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Armed);
        UpdateTrainerState5(true, 0.15f, 0.03f);
    }

    private void ClearState2(float inputValue)
    {
        State        = Phase.Running;
        elapsedTime3 = inputValue;
        Next         = 0;
        items.Clear();
        isEnabled4     = false;
        selectedIndex5 = 0;
        LastDelta      = null;
        ghostClip      = new GhostClip(Source != null ? Source.Bones.Length : 0);
        elapsedTime7   = 0f;
        CaptureState(inputValue);
        Stats.BeginRun(Mode == 1 ? BuildTrainerText4("Lap 1 · route ", (Slot + 1).ToString()) : BuildTrainerText4("Route ", (Slot + 1).ToString()), "route");
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Go);
        UpdateTrainerState5(true,  0.4f, 0.06f);
        UpdateTrainerState5(false, 0.4f, 0.06f);
    }

    private void CaptureState(float inputValue)
    {
        if (ghostClip != null && Source != null && !AreEqual(Source.Head, null))
        {
            ghostClip.Capture(inputValue - elapsedTime3, Source);
            elapsedTime7 = inputValue + 1f / 30f;
        }
    }

    private void RunEncoder(float inputValue)
    {
        int next = Next;
        items.Add(inputValue);
        Next++;
        RouteData   route = Route;
        List<float> list;
        if (Mode != 0)
        {
            list = null;
        }
        else if (S.Splits.Value == 1)
        {
            list = route.bestSplits;
        }
        else
        {
            list = S.Splits.Value == 2 ? route.lastSplits : null;
        }

        if (list != null && next < list.Count)
        {
            float num = inputValue - list[next];
            Say(BuildTrainerText5("Checkpoint ", (next + 1).ToString(), "   ", Delta(num)), PracticeTheme.GetAbs(num));
        }
        else
        {
            Say(BuildTrainerText5("Checkpoint ", (next + 1).ToString(), "   ", Clock(inputValue)), Color.white);
        }

        PracticeTheme.AddComponent(PracticeTheme.Sfx.Split);
        UpdateTrainerState5(true, 0.3f, 0.04f);
    }

    private void CaptureState2(float inputValue, float inputValue2)
    {
        RouteData route = Route;
        if (ghostClip != null)
        {
            ghostClip.Capture(inputValue, Source);
        }

        GhostClip field = ghostClip;
        ghostClip = null;
        State     = Phase.Finished;
        LastTime  = inputValue;
        if (!SlowMo.Active)
        {
            bool  flag = route.best <= 0f;
            float best = route.best;
            route.last       = inputValue;
            route.lastSplits = new List<float>(items);
            SaveState(Routes.GhostPath(Slot, "last"), field);
            if (flag || inputValue < best)
            {
                route.best       = inputValue;
                route.bestSplits = new List<float>(items);
                SaveState(Routes.GhostPath(Slot, "best"), field);
                LastDelta = flag ? null : inputValue - best;
                Say(flag ? BuildTrainerText4("First run: ", Clock(inputValue)) : BuildTrainerText4("New best   ", Delta(inputValue - best)), PracticeTheme.themeColor3);
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Best);
            }
            else
            {
                LastDelta = inputValue - best;
                Say(BuildTrainerText4("Finished   ", Delta(inputValue - best)), PracticeTheme.GetAbs(inputValue - best));
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);
            }

            Routes.Save(Slot);
            Stats  stats = Stats;
            string result;
            if (flag)
            {
                result = "First run";
            }
            else
            {
                result = inputValue < best ? "New best" : "Finished";
            }

            stats.EndRun(result, inputValue, flag ? -1f : best, !flag && inputValue < best);
            UpdateTrainerState5(true,  0.5f, 0.1f);
            UpdateTrainerState5(false, 0.5f, 0.1f);
        }
        else
        {
            LastDelta = null;
            Say(BuildTrainerText6("Slow motion ", Clock(inputValue), "   not saved"), TextLo);
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);
            UpdateTrainerState5(true,  0.5f, 0.1f);
            UpdateTrainerState5(false, 0.5f, 0.1f);
        }
    }

    private void CaptureState3(float inputValue, float inputValue2)
    {
        RouteData route = Route;
        if (ghostClip != null)
        {
            ghostClip.Capture(inputValue, Source);
        }

        GhostClip field = ghostClip;
        LastTime = inputValue;
        if (SlowMo.Active)
        {
            LastDelta = null;
            Say(Concat(new string[5]
            {
                    "Lap ",
                    Lap.ToString(),
                    "   ",
                    Clock(inputValue),
                    "   slow motion, not saved",
            }), TextLo);

            PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);
        }
        else
        {
            bool  flag    = route.bestLap <= 0f;
            float bestLap = route.bestLap;
            route.lastLap = inputValue;
            SaveState(Routes.GhostPath(Slot, "lastlap"), field);
            if (!flag && inputValue >= bestLap)
            {
                LastDelta = inputValue - bestLap;
                Say(Concat(new string[6]
                {
                        "Lap ",
                        Lap.ToString(),
                        "   ",
                        Clock(inputValue),
                        "   ",
                        Delta(inputValue - bestLap),
                }), PracticeTheme.GetAbs(inputValue - bestLap));

                PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);
            }
            else
            {
                route.bestLap = inputValue;
                SaveState(Routes.GhostPath(Slot, "bestlap"), field);
                LastDelta = flag ? null : inputValue - bestLap;
                Say(Concat(new string[5]
                {
                        "Lap ",
                        Lap.ToString(),
                        "   ",
                        Clock(inputValue),
                        flag ? "" : BuildTrainerText4("   ", Delta(inputValue - bestLap)),
                }), PracticeTheme.themeColor3);

                PracticeTheme.AddComponent(PracticeTheme.Sfx.Best);
            }

            Routes.Save(Slot);
            Stats.EndRun(BuildTrainerText4("Lap ", Lap.ToString()), inputValue, flag ? -1f : bestLap, !flag && inputValue < bestLap);
        }

        UpdateTrainerState5(true, 0.4f, 0.08f);
        Lap++;
        Stats.BeginRun(BuildTrainerText5("Lap ", Lap.ToString(), " · route ", (Slot + 1).ToString()), "route");
        elapsedTime3 = inputValue2;
        Next         = 0;
        items.Clear();
        isEnabled4     = false;
        selectedIndex5 = 0;
        ghostClip      = new GhostClip(Source != null ? Source.Bones.Length : 0);
        CaptureState(inputValue2);
    }

    private void ClearState3(string inputText)
    {
        if (State == Phase.Running)
        {
            Stats.CancelRun();
        }

        State     = Phase.Idle;
        ghostClip = null;
        Next      = 0;
        items.Clear();
        Gap        = null;
        isEnabled4 = false;
        if (inputText != null)
        {
            Say(inputText, TextLo);
        }
    }

    private void SaveState(string inputText, GhostClip inputGhostClip)
    {
        if (inputGhostClip != null && inputGhostClip.Count >= 2)
        {
            entriesByKey[inputText] = inputGhostClip;
            Task.Run(() => inputGhostClip.Save(inputText));
        }
    }

    private GhostClip LoadResult(string inputText)
    {
        if (!entriesByKey.TryGetValue(inputText, out GhostClip value))
        {
            value                   = GhostClip.Load(inputText);
            entriesByKey[inputText] = value;
        }

        return value;
    }

    private void HideState(Vector3 inputPosition, float inputValue)
    {
        GhostAt = null;
        if (View == null)
        {
            return;
        }

        float value  = S.GhostSpeed.Value;
        int   value2 = S.Look.Value;
        bool  value3 = S.Trail.Value;
        if (!Watching)
        {
            GhostClip ghostClip = S.Race.Value ? RaceClip : null;
            if (ghostClip != null && ghostClip.Count >= 2)
            {
                if (State == Phase.Armed)
                {
                    ShowState(ghostClip, 0f, value2, value3, inputPosition, 0.5f);
                    Gap = null;
                }
                else if (State == Phase.Running)
                {
                    float num = (inputValue - elapsedTime3) * value;
                    if (num <= ghostClip.Duration + 2f)
                    {
                        ShowState(ghostClip, num, value2, value3, inputPosition);
                    }
                    else
                    {
                        View.Hide();
                    }

                    Gap = Mathf.Abs(value - 1f) < 0.01f ? ComputeTrainerValue2(ghostClip, inputPosition, inputValue - elapsedTime3) : null;
                }
                else
                {
                    View.Hide();
                    Gap = null;
                }
            }
            else
            {
                View.Hide();
                Gap = null;
            }
        }
        else
        {
            float num2 = (inputValue - elapsedTime6) * value;
            if (ghostClip2 != null && num2 <= ghostClip2.Duration + 1.5f)
            {
                ShowState(ghostClip2, num2, value2, value3, inputPosition);
            }
            else
            {
                Watching = false;
                View.Hide();
                Say("Replay finished", TextLo);
            }

            Gap = null;
        }
    }

    private void ShowState(GhostClip inputGhostClip, float inputValue, int inputIndex, bool inputEnabled, Vector3 inputPosition, float inputValue2 = 1f)
    {
        View.Show(inputGhostClip, inputValue, inputIndex, inputEnabled, inputPosition, inputValue2);
        GhostAt = inputGhostClip.HeadAt(inputValue);
    }

    private float? ComputeTrainerValue2(GhostClip inputGhostClip, Vector3 inputPosition, float inputValue)
    {
        int   num  = Mathf.Max(0, selectedIndex5    - 15);
        int   num2 = Mathf.Min(inputGhostClip.Count - 1, selectedIndex5 + 90);
        float num3 = float.PositiveInfinity;
        int   num4 = selectedIndex5;
        for (int i = num; i <= num2; i++)
        {
            Vector3 val          = inputGhostClip.Head[i] - inputPosition;
            float   sqrMagnitude = val.sqrMagnitude;
            if (sqrMagnitude < num3)
            {
                num3 = sqrMagnitude;
                num4 = i;
            }
        }

        selectedIndex5 = num4;
        if (num3 > 16f)
        {
            return null;
        }

        return inputValue - inputGhostClip.T[num4];
    }

    private void AddState2(Vector3 inputPosition)
    {
        markers.Begin();
        if (Mode != 2)
        {
            RouteData route      = Route;
            float     ringRadius = S.RingRadius;
            bool      flag       = State == Phase.Running;
            bool      flag2      = Mode  == 1;
            bool      flag3      = Next  >= route.checkpoints.Count;
            if (route.hasStart)
            {
                int state = !flag ? 1 : flag2 & flag3 && isEnabled4 ? 1 : flag && !flag2 ? 2 : 0;
                markers.Add(route.start, ringRadius, flag2 ? "Start · finish" : "Start", state, inputPosition);
            }

            for (int i = 0; i < route.checkpoints.Count; i++)
            {
                int state2 = flag ? i < Next ? 2 : i == Next ? 1 : 0 : 0;
                markers.Add(route.checkpoints[i], ringRadius, (i + 1).ToString(), state2, inputPosition);
            }

            if (!flag2 && route.hasFinish)
            {
                markers.Add(route.finish, ringRadius, "Finish", flag & flag3 ? 1 : 0, inputPosition);
            }
        }

        if (S.Hoops.Value)
        {
            RouteData route2 = Route;
            int       num    = Mathf.Min(route2.hoops.Count, route2.hoopYaws.Count);
            for (int j = 0; j < num; j++)
            {
                markers.Add(route2.hoops[j], 0.9f, BuildTrainerText4("Hoop ", (j + 1).ToString()), Drills.HoopState(j), inputPosition, route2.hoopYaws[j]);
            }
        }

        markers.End();
    }

    private void HideState2(GorillaTagger inputGorillaTagger, GTPlayer inputGTPlayer, float inputValue)
    {
        if (!S.Wrist.Value)
        {
            WristView.Hide();

            return;
        }

        WristView.Tilt = Settings.WatchTilts[Mathf.Clamp(S.WatchFace.Value, 0, Settings.WatchTilts.Length - 1)];
        Vector3 val;
        if (Packs.OnWrist(inputValue))
        {
            (string Title, string Clock, string Line, Color Tint) tuple             = Packs.Wrist(inputValue);
            string                                                item              = tuple.Title;
            string                                                item2             = tuple.Clock;
            string                                                item3             = tuple.Line;
            Color                                                 item4             = tuple.Tint;
            bool                                                  flag              = inputValue < elapsedTime8 && Packs.State == Packs.Phase.Intro;
            Wrist                                                 field             = WristView;
            Transform                                             leftHandTransform = inputGorillaTagger.leftHandTransform;
            Transform                                             head              = GetTransform(inputGorillaTagger.mainCamera);
            float                                                 scale             = Mathf.Max(0.2f, GetScale(inputGTPlayer));
            Settings                                              s                 = S;
            val = GetAveragedVelocity(inputGTPlayer);
            field.Show(leftHandTransform, head, scale, item, s.Speed(val.magnitude), item2, flag ? displayText : item3, flag ? themeColor : item4);

            return;
        }

        if (Tag.OnWrist(inputValue))
        {
            (string, Color) tuple2             = Tag.Line(inputValue);
            string          item5              = tuple2.Item1;
            Color           item6              = tuple2.Item2;
            Wrist           field2             = WristView;
            Transform       leftHandTransform2 = inputGorillaTagger.leftHandTransform;
            Transform       head2              = GetTransform(inputGorillaTagger.mainCamera);
            float           scale2             = Mathf.Max(0.2f, GetScale(inputGTPlayer));
            string          wristTitle         = Tag.WristTitle;
            Settings        s2                 = S;
            val = GetAveragedVelocity(inputGTPlayer);
            field2.Show(leftHandTransform2, head2, scale2, wristTitle, s2.Speed(val.magnitude), Tag.Clock(inputValue), item5, item6);

            return;
        }

        if (Walls.Going)
        {
            Wrist     field3             = WristView;
            Transform leftHandTransform3 = inputGorillaTagger.leftHandTransform;
            Transform head3              = GetTransform(inputGorillaTagger.mainCamera);
            float     scale3             = Mathf.Max(0.2f, GetScale(inputGTPlayer));
            string    title              = Walls.Title;
            Settings  s3                 = S;
            val = GetAveragedVelocity(inputGTPlayer);
            field3.Show(leftHandTransform3, head3, scale3, title, s3.Speed(val.magnitude), Clock(Walls.Clock(inputValue)), Walls.Line, Color.white);

            return;
        }

        if (Drills.HoopRunning && !Targets.OnWrist(inputValue))
        {
            int count = Route.hoops.Count;
            string message = inputValue < elapsedTime8 ? displayText : Concat(new string[5]
            {
                    "Next: hoop ",
                    (Drills.HoopNext + 1).ToString(),
                    " of ",
                    count.ToString(),
                    Drills.HoopNext < count ? BuildTrainerText4(" · ", BuildTrainerText(Route.hoops[Drills.HoopNext])) : "",
            });

            Wrist     field4             = WristView;
            Transform leftHandTransform4 = inputGorillaTagger.leftHandTransform;
            Transform head4              = GetTransform(inputGorillaTagger.mainCamera);
            float     scale4             = Mathf.Max(0.2f, GetScale(inputGTPlayer));
            Settings  s4                 = S;
            val = GetAveragedVelocity(inputGTPlayer);
            field4.Show(leftHandTransform4, head4, scale4, "Hoops", s4.Speed(val.magnitude), Clock(Drills.HoopClock(inputValue)), message, inputValue < elapsedTime8 ? themeColor : Color.white);

            return;
        }

        if (Targets.OnWrist(inputValue))
        {
            (string, Color) tuple3             = Targets.Line(inputValue);
            string          item7              = tuple3.Item1;
            Color           item8              = tuple3.Item2;
            Wrist           field5             = WristView;
            Transform       leftHandTransform5 = inputGorillaTagger.leftHandTransform;
            Transform       head5              = GetTransform(inputGorillaTagger.mainCamera);
            float           scale5             = Mathf.Max(0.2f, GetScale(inputGTPlayer));
            string          wristTitle2        = Targets.WristTitle;
            Settings        s5                 = S;
            val = GetAveragedVelocity(inputGTPlayer);
            field5.Show(leftHandTransform5, head5, scale5, wristTitle2, s5.Speed(val.magnitude), Targets.Clock(inputValue), item7, item8);

            return;
        }

        string text;
        if (Mode == 2)
        {
            text = "Stopwatch";
        }
        else if (Mode != 1)
        {
            text = BuildTrainerText4("Route ", (Slot + 1).ToString());
        }
        else
        {
            text = State == Phase.Running ? BuildTrainerText4("Lap ", Lap.ToString()) : BuildTrainerText4("Laps · route ", (Slot + 1).ToString());
        }

        if (SlowMo.Active)
        {
            text = BuildTrainerText5("Slow ", SlowMo.Label, " · ", text);
        }

        string message2;
        Color  messageColor;
        if (!(inputValue < elapsedTime8))
        {
            (message2, messageColor) = ComputeTrainerValue3();
        }
        else
        {
            message2     = displayText;
            messageColor = themeColor;
        }

        Wrist     field6             = WristView;
        Transform leftHandTransform6 = inputGorillaTagger.leftHandTransform;
        Transform head6              = GetTransform(inputGorillaTagger.mainCamera);
        float     scale6             = Mathf.Max(0.2f, GetScale(inputGTPlayer));
        string    what               = text;
        Settings  s6                 = S;
        val = GetAveragedVelocity(inputGTPlayer);
        field6.Show(leftHandTransform6, head6, scale6, what, s6.Speed(val.magnitude), Clock(RunTime), message2, messageColor);
    }

    private void HideState3(GorillaTagger inputGorillaTagger, GTPlayer inputGTPlayer)
    {
        if (!S.Wrist.Value)
        {
            WristView.Hide();

            return;
        }

        float   now       = GetTime();
        Vector3 val       = GetAveragedVelocity(inputGTPlayer);
        float   magnitude = val.magnitude;
        Stats.Tick(now, GetDeltaTime(), magnitude / Mathf.Max(0.2f, GetScale(inputGTPlayer)), false, false, false);
        WristView.Tilt = Settings.WatchTilts[Mathf.Clamp(S.WatchFace.Value, 0, Settings.WatchTilts.Length - 1)];
        WristView.Touch(ComputeTrainerValue(inputGorillaTagger), now);
        WristView.Show(inputGorillaTagger.leftHandTransform, GetTransform(inputGorillaTagger.mainCamera), Mathf.Max(0.2f, GetScale(inputGTPlayer)), "Watch", S.Speed(magnitude), "", "Training is off in public lobbies", TextLo);
    }

    private (string, Color) ComputeTrainerValue3()
    {
        if (Watching)
        {
            return ("Watching your last run", TextLo);
        }

        if (Mode == 2)
        {
            string item = StopwatchRunning ? "Running" : elapsedTime5 > 0f ? "Stopped" : "Start it from the menu";

            return (item, TextLo);
        }

        switch (State)
        {
            default:
                return (DisplayText, TextLo);

            case Phase.Armed:
                return ("Leave the ring to start", Color.white);

            case Phase.Running:
                if (!Gap.HasValue)
                {
                    RouteData route = Route;
                    Vector3   capturedWorldPosition;
                    if (Next < route.checkpoints.Count)
                    {
                        capturedWorldPosition = route.checkpoints[Next];
                    }
                    else
                    {
                        capturedWorldPosition = Mode == 1 ? route.start : route.finish;
                    }

                    string capturedDisplayText;
                    if (Next < route.checkpoints.Count)
                    {
                        capturedDisplayText = BuildTrainerText4("Next: checkpoint ", (Next + 1).ToString());
                    }
                    else
                    {
                        capturedDisplayText = Mode == 1 ? "Next: back to the start" : "Next: finish";
                    }

                    return (BuildTrainerText6(capturedDisplayText, " · ", BuildTrainerText(capturedWorldPosition)), TextLo);
                }

                return (Delta(Gap.Value), PracticeTheme.GetAbs(Gap.Value));

            case Phase.Finished:
                if (!LastDelta.HasValue)
                {
                    return ("Finished", Color.white);
                }

                return (Delta(LastDelta.Value), PracticeTheme.GetAbs(LastDelta.Value));
        }
    }

    public void Say(string text, Color colour)
    {
        displayText  = text;
        themeColor   = colour;
        elapsedTime8 = GetTime() + 3f;
    }

    public string PlaceStart()
    {
        RouteData route = Route;
        bool      flag  = ClearResult(route);
        route.start    = CurrentVector3;
        route.startYaw = HeadYaw;
        route.hasStart = true;
        Routes.Save(Slot);
        ClearState3(null);
        if (!flag)
        {
            return "Start ring placed here";
        }

        return "Start moved. This route's times start fresh";
    }

    public string PlaceFinish()
    {
        if (Mode == 1)
        {
            return "Laps finish back at the start ring";
        }

        RouteData route = Route;
        bool      flag  = ClearResult(route);
        route.finish    = CurrentVector3;
        route.hasFinish = true;
        Routes.Save(Slot);
        ClearState3(null);
        if (route.hasStart && CheckTrainerState3(route.finish, route.start))
        {
            return "Finish placed, but it touches the start ring. For a loop, use Laps";
        }

        if (!flag)
        {
            return "Finish ring placed here";
        }

        return "Finish moved. This route's times start fresh";
    }

    private bool CheckTrainerState3(Vector3 inputPosition, Vector3 inputPosition2)
    {
        Vector3 val = inputPosition - inputPosition2;

        return val.sqrMagnitude < 4f * S.RingRadius * S.RingRadius;
    }

    public string ClearFinish()
    {
        RouteData route = Route;
        if (route.hasFinish)
        {
            ClearResult(route);
            route.hasFinish = false;
            Routes.Save(Slot);
            ClearState3(null);

            return "Finish ring removed";
        }

        return "There's no finish ring";
    }

    public string AddCheckpoint()
    {
        RouteData route = Route;
        if (route.checkpoints.Count < 20)
        {
            bool    flag = ClearResult(route);
            Vector3 val  = CurrentVector3;
            bool    num  = route.checkpoints.Count > 0 ? CheckTrainerState3(val, route.checkpoints[route.checkpoints.Count - 1]) : route.hasStart && CheckTrainerState3(val, route.start);
            route.checkpoints.Add(val);
            Routes.Save(Slot);
            ClearState3(null);
            if (num)
            {
                return BuildTrainerText6("Checkpoint ", route.checkpoints.Count.ToString(), " placed, but it touches the ring before it");
            }

            return BuildTrainerText5("Checkpoint ", route.checkpoints.Count.ToString(), " placed", flag ? ". Times start fresh" : "");
        }

        return "That's the most checkpoints a route can have";
    }

    public string ClearCheckpoints()
    {
        RouteData route = Route;
        if (route.checkpoints.Count == 0)
        {
            return "There are no checkpoints";
        }

        ClearResult(route);
        route.checkpoints.Clear();
        Routes.Save(Slot);
        ClearState3(null);

        return "Checkpoints removed";
    }

    public string MakeRandomRoute()
    {
        GorillaTagger val              = GetInstance();
        GTPlayer      capturedGTPlayer = GetInstance2();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(capturedGTPlayer, null))
        {
            string text = "";
            if (Mode == 2)
            {
                SetMode(0);
                text = " (switched to Route)";
            }

            float   num           = Mathf.Max(0.2f, GetScale(capturedGTPlayer));
            int     num2          = Mathf.Clamp(S.RouteSize.Value, 0, 2);
            Vector3 worldPosition = GetPosition(GetTransform(val.mainCamera));
            List<Vector3> list = MapSpots.Find(worldPosition, num, CreateRandom(), new MapSpots.Options
            {
                    Clearance  = 0.45f,
                    MinHeight  = 0.6f,
                    MaxHeight  = 1.6f,
                    MaxFromYou = Settings.RandomReach[num2],
                    Want       = 250,
            });

            float elapsedTime = 2f * S.RingRadius + 1f * num;
            list.RemoveAll(inputPosition =>
                           {
                               Vector3 val4 = inputPosition - worldPosition;

                               return val4.sqrMagnitude < elapsedTime * elapsedTime;
                           });

            int           count = Settings.RandomRings[num2] + (Mode != 1 ? 1 : 0);
            List<Vector3> list2 = MapSpots.Course(worldPosition, list, count);
            if (list2.Count >= 2)
            {
                RouteData route = Route;
                ClearResult(route);
                route.start = worldPosition;
                Vector3 val2 = list2[0] - worldPosition;
                val2.y = 0f;
                float startYaw;
                if (!(val2.sqrMagnitude > 0.01f))
                {
                    startYaw = HeadYaw;
                }
                else
                {
                    Quaternion val3 = Quaternion.LookRotation(val2);
                    startYaw = val3.eulerAngles.y;
                }

                route.startYaw = startYaw;
                route.hasStart = true;
                route.checkpoints.Clear();
                if (Mode == 1)
                {
                    route.checkpoints.AddRange(list2);
                }
                else
                {
                    for (int num3 = 0; num3 < list2.Count - 1; num3++)
                    {
                        route.checkpoints.Add(list2[num3]);
                    }

                    route.finish    = list2[list2.Count - 1];
                    route.hasFinish = true;
                }

                Routes.Save(Slot);
                ClearState3(null);
                float num4 = MapSpots.Length(worldPosition, list2) + (Mode == 1 ? Vector3.Distance(list2[list2.Count - 1], worldPosition) : 0f);

                return Concat(new string[6]
                {
                        "Random route: ",
                        list2.Count.ToString(),
                        " rings, about ",
                        Mathf.RoundToInt(num4 / num).ToString(),
                        " m",
                        text,
                });
            }

            return "Not enough open space here. Try somewhere more open";
        }

        return "Can't make one right now";
    }

    private bool ClearResult(RouteData inputRouteData)
    {
        if (inputRouteData.best <= 0f && inputRouteData.bestLap <= 0f && inputRouteData.last <= 0f && inputRouteData.lastLap <= 0f)
        {
            return false;
        }

        float num = 0f;
        inputRouteData.lastLap = 0f;
        float bestLap = num;
        num                    = 0f;
        inputRouteData.bestLap = bestLap;
        float last = num;
        num                 = 0f;
        inputRouteData.last = last;
        inputRouteData.best = num;
        inputRouteData.bestSplits.Clear();
        inputRouteData.lastSplits.Clear();
        RemoveState();
        Routes.DeleteGhosts(Slot);
        LastDelta = null;
        LastTime  = -1f;

        return true;
    }

    private void RemoveState()
    {
        string[] array = new string[4] { "best", "last", "bestlap", "lastlap", };
        foreach (string kind in array)
        {
            entriesByKey.Remove(Routes.GhostPath(Slot, kind));
        }

        Watching = false;
    }

    public string ClearRoute()
    {
        RemoveState();
        Routes.Clear(Slot);
        ClearState3(null);
        LastDelta = null;
        LastTime  = -1f;

        return BuildTrainerText6("Route ", (Slot + 1).ToString(), " cleared");
    }

    public string DeleteGhosts()
    {
        RemoveState();
        Routes.DeleteGhosts(Slot);

        return BuildTrainerText6("Ghosts for route ", (Slot + 1).ToString(), " deleted");
    }

    public string GoToStart()
    {
        RouteData route = Route;
        if (!route.hasStart)
        {
            return "Place a start ring first";
        }

        if (!AreEqual(GetInstance2(), null))
        {
            ClearState3(null);
            Watching = false;
            MoveHeadFacing(route.start, route.startYaw);

            return "Moved you to the start";
        }

        return "Can't move you right now";
    }

    public void MoveHead(Vector3 at, Quaternion turned)
    {
        if (coroutine != null)
        {
            StopCoroutine(this, coroutine);
        }

        coroutine = StartCoroutine(this, ComputeTrainerValue4(at, turned));
    }

    private IEnumerator ComputeTrainerValue4(Vector3 inputPosition, Quaternion inputRotation)
    {
        float num  = TrainerCoroutineState.GetTime() + 0.6f;
        bool  flag = true;
        while (!(TrainerCoroutineState.GetTime() >= num))
        {
            GorillaTagger val              = TrainerCoroutineState.GetInstance();
            GTPlayer      capturedGTPlayer = TrainerCoroutineState.GetInstance2();
            if (TrainerCoroutineState.AreEqual(val, null) || TrainerCoroutineState.AreEqual(val.mainCamera, null) || TrainerCoroutineState.AreEqual(capturedGTPlayer, null))
            {
                break;
            }

            if (!flag)
            {
                Vector3 val2 = TrainerCoroutineState.GetPosition(TrainerCoroutineState.GetTransform(val.mainCamera)) - inputPosition;
                if (!(val2.sqrMagnitude > 0.0625f))
                {
                    goto IL_00c2;
                }
            }

            TrainerCoroutineState.SetTeleportTo(capturedGTPlayer, inputPosition, inputRotation, false, true);
            IL_00c2:
            flag = false;

            yield return null;
        }

        coroutine = null;
    }

    public string ResetRun()
    {
        Watching = false;
        if (Mode == 2)
        {
            StopwatchRunning = false;
            elapsedTime5     = 0f;

            return "Stopwatch reset";
        }

        ClearState3(null);
        LastDelta = null;
        LastTime  = -1f;

        return "Run reset";
    }

    public string ToggleStopwatch()
    {
        float num = GetTime();
        if (!StopwatchRunning)
        {
            elapsedTime4     = num;
            StopwatchRunning = true;
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Go);

            return "Stopwatch started";
        }

        elapsedTime5     += num - elapsedTime4;
        StopwatchRunning =  false;
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);

        return BuildTrainerText4("Stopped at ", Clock(elapsedTime5));
    }

    public string Watch()
    {
        if (Watching)
        {
            Watching = false;
            View?.Hide();

            return "Replay stopped";
        }

        if (Mode == 2)
        {
            return "Switch to Route or Laps to watch a run";
        }

        GhostClip ghostClip = CurrentGhostClip;
        if (ghostClip != null && ghostClip.Count >= 2)
        {
            ClearState3(null);
            ghostClip2   = ghostClip;
            elapsedTime6 = GetTime();
            Watching     = true;

            return "Watching your last run";
        }

        return "Finish a run first, then you can watch it";
    }

    public void SetMode(int mode)
    {
        if (mode != Mode)
        {
            ClearState3(null);
            Watching     = false;
            LastDelta    = null;
            LastTime     = -1f;
            S.Mode.Value = mode;
        }
    }

    public void SetSlot(int slot)
    {
        if (slot != Slot)
        {
            ClearState3(null);
            Watching     = false;
            LastDelta    = null;
            LastTime     = -1f;
            S.Slot.Value = slot;
        }
    }

    private string BuildTrainerText(Vector3 inputPosition)
    {
        float num = Vector3.Distance(CurrentVector3, inputPosition);
        if (!(num >= 10f))
        {
            return BuildTrainerText4(num.ToString("0.0"), " m");
        }

        return BuildTrainerText4(num.ToString("0"), " m");
    }

    public static string Clock(float t)
    {
        if (t < 0f)
        {
            t = 0f;
        }

        int num  = Mathf.FloorToInt(t * 100f);
        int num2 = num       / 6000;
        int num3 = num / 100 % 60;
        int num4 = num       % 100;

        return Concat(new string[5]
        {
                num2.ToString(),
                ":",
                num3.ToString("00"),
                ".",
                num4.ToString("00"),
        });
    }

    public static string Delta(float d)
    {
        string capturedDisplayText = d < 0f ? "−" : "+";
        float  num                 = Mathf.Abs(d);

        return BuildTrainerText4(capturedDisplayText, num >= 60f ? Clock(num) : BuildTrainerText4(num.ToString("0.00"), " s"));
    }

    private static void UpdateTrainerState5(bool inputEnabled, float inputValue, float inputValue2)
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

    public void DemoPlace(Vector3 start, Vector3 checkpoint, Vector3 finish)
    {
        RouteData route = Route;
        route.start    = start;
        route.startYaw = HeadYaw;
        route.hasStart = true;
        route.checkpoints.Clear();
        route.checkpoints.Add(checkpoint);
        route.finish    = finish;
        route.hasFinish = true;
        Routes.Save(Slot);
        ClearState3(null);
    }

    private bool CheckTrainerState4() => S.Sounds.Value;

    private void ShowState2(Stats.Report inputReport)
    {
        if (!Packs.Active)
        {
            Card.Show(inputReport, metresPerSecond => S.Speed(metresPerSecond));
        }
    }

    private string BuildTrainerText2(float inputValue) => S.Speed(inputValue);

    private string BuildTrainerText3(float inputValue) => S.Speed(inputValue);

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static string BuildTrainerText4(string inputText, string inputText2) => inputText + inputText2;

    private static void SetLogInfo(ManualLogSource inputLogger, object inputInput) => inputLogger.LogInfo(inputInput);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static float GetTime() => Time.time;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static Vector3 GetAveragedVelocity(GTPlayer inputGTPlayer) => inputGTPlayer.AveragedVelocity;

    private static float GetDeltaTime() => Time.deltaTime;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Transform GetTransform2(Component inputComponent) => inputComponent.transform;

    private static Vector3 GetEulerAngles(Transform inputTransform) => inputTransform.eulerAngles;

    private static string BuildTrainerText5(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static string BuildTrainerText6(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static bool AreEqual2(string inputText, string inputText2) => inputText == inputText2;

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static Vector3 GetForward(Transform inputTransform) => inputTransform.forward;

    private static Random CreateRandom() => new();

    private static void StopCoroutine(MonoBehaviour inputMonoBehaviour, Coroutine inputCoroutine) => inputMonoBehaviour.StopCoroutine(inputCoroutine);

    private static Coroutine StartCoroutine(MonoBehaviour inputMonoBehaviour, IEnumerator inputIEnumerator) => inputMonoBehaviour.StartCoroutine(inputIEnumerator);

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private sealed class TrainerCallbackState
    {

        public string    displayText;
        public GhostClip ghostClip;

        internal bool SaveResult() => ghostClip.Save(displayText);
    }

    private sealed class TrainerCallbackState2
    {

        public float   elapsedTime;
        public Vector3 worldPosition;

        internal bool CheckTrainerState(Vector3 inputPosition)
        {
            Vector3 val = inputPosition - worldPosition;

            return val.sqrMagnitude < elapsedTime * elapsedTime;
        }
    }

    private sealed class TrainerCoroutineState : IEnumerator<object>, IEnumerator, IDisposable
    {

        private float elapsedTime;

        private bool isEnabled;
        private int  selectedIndex;

        public Quaternion targetRotation;

        public Trainer trainer;

        public Vector3 worldPosition;

        public TrainerCoroutineState(int inputIndex) => selectedIndex = inputIndex;

        public object Current { get; private set; }

        object IEnumerator.Current => Current;

        void IDisposable.Dispose() { }

        bool IEnumerator.MoveNext() => MoveNext();

        void IEnumerator.Reset() => throw CreateNotSupportedException();

        private bool MoveNext()
        {
            int     num     = selectedIndex;
            Trainer trainer = this.trainer;
            switch (num)
            {
                case 1:
                    selectedIndex = -1;

                    break;

                default:
                    return false;

                case 0:
                    selectedIndex = -1;
                    elapsedTime   = GetTime() + 0.6f;
                    isEnabled     = true;

                    break;
            }

            if (!(GetTime() >= elapsedTime))
            {
                GorillaTagger val              = GetInstance();
                GTPlayer      capturedGTPlayer = GetInstance2();
                if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null) && !AreEqual(capturedGTPlayer, null))
                {
                    if (!isEnabled)
                    {
                        Vector3 val2 = GetPosition(GetTransform(val.mainCamera)) - worldPosition;
                        if (!(val2.sqrMagnitude > 0.0625f))
                        {
                            goto IL_00c2;
                        }
                    }

                    SetTeleportTo(capturedGTPlayer, worldPosition, targetRotation, false, true);

                    goto IL_00c2;
                }
            }

            trainer.coroutine = null;

            return false;
            IL_00c2:
            isEnabled     = false;
            Current       = null;
            selectedIndex = 1;

            return true;
        }

        internal static float GetTime() => Time.time;

        internal static GorillaTagger GetInstance() => GorillaTagger.Instance;

        internal static GTPlayer GetInstance2() => GTPlayer.Instance;

        internal static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

        internal static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

        internal static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

        internal static void SetTeleportTo(GTPlayer inputGTPlayer, Vector3 inputPosition, Quaternion inputRotation, bool inputEnabled, bool inputEnabled2) => inputGTPlayer.TeleportTo(inputPosition, inputRotation, inputEnabled, inputEnabled2);

        internal static NotSupportedException CreateNotSupportedException() => new();
    }
}