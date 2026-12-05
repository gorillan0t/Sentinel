using System;
using System.Collections.Generic;
using System.IO;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public sealed class Drills
{

    public const float HoopRadius = 0.9f;

    private const float elapsedTime = 1f;

    private const float elapsedTime2 = 0.45f;

    private const float elapsedTime3 = 1.2f;

    public static Func<int, bool> ShortcutAllowed = inputIndex => !Tablet.IsOut;

    private readonly bool[] boolArray = new bool[2];

    private readonly string displayText;

    private readonly DrillsHelper instance = new();

    private readonly TapDots instance2 = new();

    private readonly Trainer trainer;

    private float elapsedTime10;

    private float elapsedTime11;

    private float elapsedTime4;

    private float elapsedTime5 = -10f;

    private float elapsedTime6;

    private float elapsedTime7;

    private float elapsedTime8;

    private float elapsedTime9;

    private GameObject hostObject;

    private bool isEnabled;

    private bool isEnabled10;

    private bool isEnabled2;

    private bool isEnabled3;

    private bool isEnabled4;

    private bool isEnabled5;

    private bool isEnabled9;

    private Material material;

    private int selectedIndex;

    private Vector3 worldPosition;

    private Vector3 worldPosition2;

    private Vector3 worldPosition3;

    public Drills(Trainer inputTrainer, string inputText)
    {
        trainer     = inputTrainer;
        displayText = Combine(inputText, "drills.json");
        try
        {
            if (GetExists(displayText))
            {
                SetFromJsonOverwrite(ReadAllText(displayText), instance);
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildDrillsText("Training: drills could not load: ", GetMessage(exception)));
        }
    }

    public int Burns { get; private set; }

    public int Beats { get; private set; }

    public bool HoopRunning { get; private set; }

    public int HoopNext { get; private set; }

    public float LastJump { get; private set; }

    public float LastHeight { get; private set; }

    public int DotCount => instance2.Count;

    public int? BeatOverride { get; set; }

    public float? LavaChallenge { get; private set; }

    public int LavaTouches { get; private set; }

    public bool JumpChallenge { get; private set; }

    public float ChallengeJump { get; private set; }

    public bool Grounded { get; private set; } = true;

    public float BestJump => instance.bestJump;

    public float BestHeight => instance.bestHeight;

    public bool? DemoButton { get; set; }

    public Vector3? DemoHandTouch { get; set; }

    public bool? DemoGrounded { get; set; }

    private Settings CurrentSettings => trainer.S;

    private static int SelectedIndex
    {
        get
        {
            if (!AreDifferent(GetInstance2(), null))
            {
                return -1;
            }

            return GetInstance2().locomotionEnabledLayers.value;
        }
    }

    public string SpotInfo
    {
        get
        {
            if (!instance.hasSpot)
            {
                return "Nothing saved yet";
            }

            return BuildDrillsText2("Saved ", GetMainCamera(instance.spot), " from you");
        }
    }

    public string LavaInfo
    {
        get
        {
            if (!instance.hasLava)
            {
                return "Set the lava line first, then switch it on";
            }

            GorillaTagger val                 = GetInstance3();
            float         num                 = !AreDifferent(val, null) || !AreDifferent(val.mainCamera, null) ? 0f : GetPosition(GetTransform(val.mainCamera)).y - instance.lavaY;
            string        capturedDisplayText = num >= 0f ? BuildDrillsText(num.ToString("0.0"), " m below you") : BuildDrillsText((0f - num).ToString("0.0"), " m above you");

            return BuildDrillsText3("Lava line ", capturedDisplayText, Burns > 0 ? BuildDrillsText2(" · burned ", Burns.ToString(), Burns == 1 ? " time" : " times") : "", ". Save your spot off the floor");
        }
    }

    public string HoopInfo
    {
        get
        {
            RouteData route = trainer.Route;
            if (route.hoops.Count == 0)
            {
                return "Add hoops below, then fly through them in order";
            }

            return Concat(new string[5]
            {
                    route.hoops.Count.ToString(),
                    route.hoops.Count == 1 ? " hoop" : " hoops",
                    " on route ",
                    (trainer.Slot + 1).ToString(),
                    route.hoopBest > 0f ? BuildDrillsText(" · best ", Trainer.Clock(route.hoopBest)) : " · no time yet",
            });
        }
    }

    public string JumpInfo
    {
        get
        {
            if (!(instance.bestJump > 0f))
            {
                return "Distance, height and air time after each jump";
            }

            return Concat(new string[5]
            {
                    "Longest ",
                    instance.bestJump.ToString("0.0"),
                    " m, highest ",
                    instance.bestHeight.ToString("0.0"),
                    " m",
            });
        }
    }

    public void StartLavaChallenge(float lineY, float countFrom)
    {
        LavaChallenge = lineY;
        LavaTouches   = 0;
        elapsedTime9  = countFrom;
    }

    public void StartJumpChallenge()
    {
        JumpChallenge = true;
        ChallengeJump = 0f;
        isEnabled3    = false;
    }

    public void EndChallenges()
    {
        LavaChallenge = null;
        JumpChallenge = false;
        BeatOverride  = null;
    }

    private void UpdateDrillsState()
    {
        try
        {
            WriteAllText(displayText, GetToJson(instance, true));
        }
        catch (Exception exception)
        {
            LogWarning(BuildDrillsText("Training: drills could not save: ", GetMessage(exception)));
        }
    }

    public void Dispose()
    {
        instance2.Dispose();
        if (AreDifferent(hostObject, null))
        {
            Destroy(hostObject);
        }
    }

    public void Hide()
    {
        instance2.Clear();
        if (AreDifferent(hostObject, null))
        {
            SetActive(hostObject, false);
        }

        HoopRunning = false;
        isEnabled5  = false;
    }

    public void Tick(float now, GorillaTagger gt, GTPlayer player, float scale, bool busy)
    {
        Transform val = GetTransform(gt.mainCamera);
        SaveHereState(now);
        List<(Vector3, bool)> list = new();
        for (int i = 0; i < 2; i++)
        {
            bool flag = i == 0;
            bool flag2;
            if (flag2 = GetIsHandTouching(player, flag))
            {
                RaycastHit val2 = GetTouchHitInfo(player, flag);
                Vector3    val3 = val2.point;
                if (val3 == Vector3.zero)
                {
                    val3 = GetPosition(flag ? gt.leftHandTransform : gt.rightHandTransform);
                }

                list.Add((val3, flag));
                if (!boolArray[i] && CurrentSettings.HandTaps.Value)
                {
                    instance2.Add(val3, flag);
                }
            }

            boolArray[i] = flag2;
        }

        if (DemoHandTouch.HasValue)
        {
            list.Add((DemoHandTouch.Value, false));
            if (!isEnabled4 && CurrentSettings.HandTaps.Value)
            {
                instance2.Add(DemoHandTouch.Value, false);
            }
        }

        isEnabled4 = DemoHandTouch.HasValue;
        bool capturedIsEnabled = Grounded = DemoGrounded ?? list.Count > 0 || GetBodyCollider(player, scale);
        UpdateDrillsState2(now, val, list, scale);
        UpdateDrillsState3(now, GetPosition(val), capturedIsEnabled, scale);
        UpdateDrillsState4();
        if (busy)
        {
            HoopRunning = false;
        }
        else
        {
            UpdateDrillsState5(now, GetPosition(val), scale);
        }

        AddComponentState(GetPosition(val), scale);
        instance2.Draw(now, GetPosition(val), scale);
    }

    private static bool GetBodyCollider(GTPlayer inputGTPlayer, float inputValue)
    {
        CapsuleCollider bodyCollider = inputGTPlayer.bodyCollider;
        if (AreEqual(bodyCollider, null))
        {
            return false;
        }

        Bounds val = GetBounds(bodyCollider);

        return GetRaycast(val.center, Vector3.down, val.extents.y + 0.08f * inputValue, SelectedIndex, (QueryTriggerInteraction)1);
    }

    public string SaveHere()
    {
        GorillaTagger val = GetInstance3();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            instance.spot    = GetPosition(GetTransform(val.mainCamera));
            instance.spotYaw = trainer.HeadYaw;
            instance.hasSpot = true;
            UpdateDrillsState();

            return "Spot saved here";
        }

        return "Can't save right now";
    }

    public string GoBack()
    {
        if (!instance.hasSpot)
        {
            return "Save a spot first";
        }

        trainer.AbortRun();
        HoopRunning = false;
        isEnabled5  = false;
        trainer.MoveHeadFacing(instance.spot, instance.spotYaw);

        return "Back to your spot";
    }

    private void SaveHereState(float inputValue)
    {
        int quickReturnMode = CurrentSettings.QuickReturnMode;
        if (quickReturnMode != 0 && ShortcutAllowed(quickReturnMode) || DemoButton.HasValue)
        {
            bool flag;
            if ((flag = DemoButton ?? GetInstance(quickReturnMode)) && !isEnabled)
            {
                elapsedTime4 = inputValue;
                isEnabled2   = false;
            }

            if (flag && !isEnabled2 && inputValue - elapsedTime4 >= 1f)
            {
                isEnabled2 = true;
                trainer.Say(SaveHere(), PracticeTheme.themeColor3);
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Split);
                UpdateDrillsState6(false, 0.5f, 0.12f);
            }

            if (!flag && isEnabled && !isEnabled2)
            {
                if ((quickReturnMode == 2 || quickReturnMode == 3) && !DemoButton.HasValue && inputValue - elapsedTime5 > 0.45f)
                {
                    elapsedTime5 = inputValue;
                }
                else
                {
                    elapsedTime5 = -10f;
                    trainer.Say(GoBack(), Color.white);
                    UpdateDrillsState6(false, 0.3f, 0.05f);
                }
            }

            isEnabled = flag;
        }
        else
        {
            isEnabled    = false;
            isEnabled2   = false;
            elapsedTime5 = -10f;
        }
    }

    private static bool GetInstance(int inputIndex)
    {
        ControllerInputPoller instance = ControllerInputPoller.instance;
        if (!AreEqual(instance, null))
        {
            switch (inputIndex)
            {
                case 3:
                    return instance.rightControllerSecondaryButton;

                default:
                {
                    InputDevice rightControllerDevice = instance.rightControllerDevice;
                    bool        flag                  = default;

                    return (rightControllerDevice.isValid && rightControllerDevice.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out flag)) & flag;
                }

                case 2:
                    return instance.rightControllerPrimaryButton;
            }
        }

        return false;
    }

    public string SetLavaHere()
    {
        GorillaTagger val = GetInstance3();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            float scale = AreDifferent(GetInstance2(), null) ? Mathf.Max(0.2f, GetScale(GetInstance2())) : 1f;
            instance.lavaY   = LineUnder(GetPosition(GetTransform(val.mainCamera)), scale);
            instance.hasLava = true;
            UpdateDrillsState();

            return "Lava line set just above the ground under you";
        }

        return "Can't set it right now";
    }

    public static float LineUnder(Vector3 head, float scale, float reach = 4f)
    {
        RaycastHit capturedRaycastHit = default;
        if (!GetRaycast2(head, Vector3.down, ref capturedRaycastHit, reach * scale, SelectedIndex, (QueryTriggerInteraction)1))
        {
            return head.y - 0.5f * scale;
        }

        return capturedRaycastHit.point.y + 0.25f * scale;
    }

    private void UpdateDrillsState2(float inputValue, Transform inputTransform, List<(Vector3 At, bool Left)> inputListVector3AtBoolLeft, float inputValue2)
    {
        bool hasValue;
        if (!(hasValue = LavaChallenge.HasValue) && (!CurrentSettings.Lava.Value || !instance.hasLava) || inputValue < elapsedTime9)
        {
            return;
        }

        float num  = hasValue ? LavaChallenge.Value : instance.lavaY;
        bool  flag = GetPosition(inputTransform).y < num;
        foreach ((Vector3 At, bool Left) item in inputListVector3AtBoolLeft)
        {
            if (item.At.y < num)
            {
                flag = true;
            }
        }

        if (!flag)
        {
            return;
        }

        elapsedTime9 = inputValue + 1.2f;
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Nope);
        UpdateDrillsState6(true,  0.8f, 0.2f);
        UpdateDrillsState6(false, 0.8f, 0.2f);
        if (hasValue)
        {
            LavaTouches++;
            trainer.Say(BuildDrillsText2("Lava! ", LavaTouches.ToString(), LavaTouches == 1 ? " touch" : " touches"), PracticeTheme.themeColor4);

            return;
        }

        Burns++;
        if (!instance.hasSpot)
        {
            trainer.Say("Lava! Save a spot to be sent back", PracticeTheme.themeColor4);

            return;
        }

        GoBack();
        trainer.Say("Lava! Back to your spot", PracticeTheme.themeColor4);
    }

    private void AddComponentState(Vector3 inputPosition, float inputValue)
    {
        bool  num  = LavaChallenge.HasValue || CurrentSettings.Lava.Value && instance.hasLava;
        float num2 = LavaChallenge ?? instance.lavaY;
        if (num)
        {
            if (AreEqual(hostObject, null))
            {
                hostObject = CreateGameObject("Training lava");
                SetDontDestroyOnLoad(hostObject);
                SetSharedMesh(hostObject.AddComponent<MeshFilter>(), PracticeUiResources.mesh2);
                MeshRenderer capturedMeshRenderer = hostObject.AddComponent<MeshRenderer>();
                material = PracticeUiResources.Add2(new Color(1f, 0.38f, 0.1f, 0.22f));
                SetSharedMaterial(capturedMeshRenderer, material);
                SetShadowCastingMode(capturedMeshRenderer, 0);
            }

            if (!GetActiveSelf(hostObject))
            {
                SetActive(hostObject, true);
            }

            SetPosition(GetTransform(hostObject), new Vector3(inputPosition.x, num2, inputPosition.z));
            SetLocalScale(GetTransform(hostObject), new Vector3(25f, 1f, 25f) * inputValue);
            SetColor(material, new Color(1f, 0.38f, 0.1f, 0.18f + 0.05f * Mathf.Sin(GetTime() * 2f)));
        }
        else if (AreDifferent(hostObject, null) && GetActiveSelf(hostObject))
        {
            SetActive(hostObject, false);
        }
    }

    private void UpdateDrillsState3(float inputValue, Vector3 inputPosition, bool inputEnabled, float inputValue2)
    {
        if (inputEnabled)
        {
            if (isEnabled3 && inputValue - elapsedTime6 > 0.35f)
            {
                AddJumpState(inputValue, inputPosition, inputValue2);
            }

            isEnabled3     = false;
            elapsedTime7   = inputValue;
            worldPosition2 = inputPosition;

            return;
        }

        if (!isEnabled3 && inputValue - elapsedTime7 > 0.08f)
        {
            isEnabled3    = true;
            elapsedTime6  = elapsedTime7;
            worldPosition = worldPosition2;
            elapsedTime8  = worldPosition.y;
            isEnabled10   = false;
        }

        if (isEnabled3)
        {
            elapsedTime8 = Mathf.Max(elapsedTime8, inputPosition.y);
            if (trainer.MovingYou)
            {
                isEnabled10 = true;
            }
        }
    }

    private void AddJumpState(float inputValue, Vector3 inputPosition, float inputValue2)
    {
        Vector3 val = inputPosition - worldPosition;
        val.y = 0f;
        float num  = val.magnitude                    / inputValue2;
        float num2 = (elapsedTime8 - worldPosition.y) / inputValue2;
        float num3 = inputValue - elapsedTime6;
        if (num < 0.8f && num2 < 0.4f || trainer.MovingYou || isEnabled10 || num3 <= 0.05f || num / num3 > 20f || num2 / num3 > 20f)
        {
            return;
        }

        LastJump   = num;
        LastHeight = num2;
        trainer.Stats.AddJump();
        if (JumpChallenge && num > ChallengeJump)
        {
            ChallengeJump = num;
        }

        bool flag  = !SlowMo.Active && num  > instance.bestJump;
        bool flag2 = !SlowMo.Active && num2 > instance.bestHeight;
        if (flag)
        {
            instance.bestJump = num;
        }

        if (flag2)
        {
            instance.bestHeight = num2;
        }

        if (flag | flag2)
        {
            UpdateDrillsState();
        }

        if (CurrentSettings.JumpMeter.Value || JumpChallenge)
        {
            string text = Concat(new string[7]
            {
                    "Jump ",
                    num.ToString("0.0"),
                    " m · ",
                    num2.ToString("0.0"),
                    " m up · ",
                    num3.ToString("0.0"),
                    " s",
            });

            if (flag)
            {
                text = BuildDrillsText(text, " · longest");
            }
            else if (flag2)
            {
                text = BuildDrillsText(text, " · highest");
            }

            trainer.Say(text, flag | flag2 ? PracticeTheme.themeColor3 : Color.white);
            if (flag | flag2)
            {
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Split);
            }
        }
    }

    private void UpdateDrillsState4()
    {
        int   num  = BeatOverride ?? CurrentSettings.SwingBpm.Value;
        float num2 = GetUnscaledTime();
        if (num <= 50)
        {
            elapsedTime10 = 0f;

            return;
        }

        if (elapsedTime10 <= 0f)
        {
            elapsedTime10 = num2;
        }

        if (!(num2 < elapsedTime10))
        {
            selectedIndex++;
            Beats++;
            PracticeTheme.AddComponent(selectedIndex % 4 == 1 ? PracticeTheme.Sfx.TickHigh : PracticeTheme.Sfx.Tick);
            UpdateDrillsState6(selectedIndex % 2 == 1, 0.35f, 0.03f);
            elapsedTime10 += 60f / num;
            if (elapsedTime10 < num2)
            {
                elapsedTime10 = num2 + 60f / num;
            }
        }
    }

    public string AddHoop()
    {
        GorillaTagger val = GetInstance3();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            RouteData route = trainer.Route;
            if (route.hoops.Count < 20)
            {
                route.hoops.Add(GetPosition(GetTransform(val.mainCamera)));
                route.hoopYaws.Add(trainer.HeadYaw);
                float hoopBest = 0f;
                route.hoopLast = 0f;
                route.hoopBest = hoopBest;
                trainer.Routes.Save(trainer.Slot);
                HoopRunning = false;

                return BuildDrillsText2("Hoop ", route.hoops.Count.ToString(), " placed, facing where you look");
            }

            return "That's the most hoops a course can have";
        }

        return "Can't place it right now";
    }

    public string MakeRandomHoops()
    {
        GorillaTagger val = GetInstance3();
        if (!AreEqual(val, null) && !AreEqual(val.mainCamera, null))
        {
            float   elapsedTime   = AreDifferent(GetInstance2(), null) ? Mathf.Max(0.2f, GetScale(GetInstance2())) : 1f;
            int     num           = Mathf.Clamp(CurrentSettings.HoopSize.Value, 0, 2);
            Vector3 worldPosition = GetPosition(GetTransform(val.mainCamera));
            List<Vector3> list = MapSpots.Find(worldPosition, elapsedTime, CreateRandom(), new MapSpots.Options
            {
                    Clearance  = 1.1f,
                    MinHeight  = 1.2f,
                    MaxHeight  = 3f,
                    MaxFromYou = Settings.RandomReach[num],
                    Want       = 200,
            });

            list.RemoveAll(inputPosition =>
                           {
                               Vector3 val8 = inputPosition - worldPosition;

                               return val8.sqrMagnitude < 9f * elapsedTime * elapsedTime;
                           });

            List<Vector3> list2 = MapSpots.Course(worldPosition, list, Settings.RandomHoops[num]);
            if (list2.Count < 2)
            {
                return "Not enough open space here. Try somewhere more open";
            }

            RouteData route = trainer.Route;
            route.hoops.Clear();
            route.hoopYaws.Clear();
            Vector3 val2 = worldPosition;
            for (int num2 = 0; num2 < list2.Count; num2++)
            {
                Vector3 val3 = list2[num2];
                Vector3 val4 = GetY(val3 - val2);
                Vector3 val5 = num2 + 1 < list2.Count ? GetY(list2[num2 + 1] - val3) : val4;
                Vector3 val6 = val4 + val5;
                if (val6.sqrMagnitude < 0.01f)
                {
                    val6 = val4;
                }

                route.hoops.Add(val3);
                List<float> hoopYaws = route.hoopYaws;
                Quaternion  val7     = Quaternion.LookRotation(val6);
                hoopYaws.Add(val7.eulerAngles.y);
                val2 = val3;
            }

            float hoopBest = 0f;
            route.hoopLast = 0f;
            route.hoopBest = hoopBest;
            trainer.Routes.Save(trainer.Slot);
            HoopRunning = false;
            isEnabled5  = false;
            float num3 = MapSpots.Length(worldPosition, list2);

            return BuildDrillsText3(list2.Count.ToString(), " hoops, about ", Mathf.RoundToInt(num3 / elapsedTime).ToString(), " m. Fly through hoop 1 to start");
        }

        return "Can't make one right now";
    }

    private static Vector3 GetY(Vector3 inputPosition)
    {
        inputPosition.y = 0f;
        if (!(inputPosition.sqrMagnitude <= 0.0001f))
        {
            return inputPosition.normalized;
        }

        return Vector3.forward;
    }

    public string ClearHoops()
    {
        RouteData route = trainer.Route;
        if (route.hoops.Count == 0)
        {
            return "There are no hoops";
        }

        route.hoops.Clear();
        route.hoopYaws.Clear();
        float hoopBest = 0f;
        route.hoopLast = 0f;
        route.hoopBest = hoopBest;
        trainer.Routes.Save(trainer.Slot);
        HoopRunning = false;

        return "Hoops removed";
    }

    private void UpdateDrillsState5(float inputValue, Vector3 inputPosition, float inputValue2)
    {
        RouteData route = trainer.Route;
        int       num   = Mathf.Min(route.hoops.Count, route.hoopYaws.Count);
        if (!CurrentSettings.Hoops.Value || num == 0)
        {
            HoopRunning = false;
            isEnabled5  = false;

            return;
        }

        if (trainer.MovingYou)
        {
            isEnabled5 = false;

            return;
        }

        if (isEnabled5)
        {
            Vector3 val = inputPosition - worldPosition3;
            if (val.sqrMagnitude < 9f * inputValue2 * inputValue2)
            {
                if (GetHoops(route, 0, worldPosition3, inputPosition, inputValue2))
                {
                    HoopRunning   = true;
                    elapsedTime11 = inputValue;
                    HoopNext      = 1;
                    isEnabled9    = !trainer.Stats.RunGoing || isEnabled9;
                    if (isEnabled9)
                    {
                        trainer.Stats.BeginRun(BuildDrillsText("Hoops · route ", (trainer.Slot + 1).ToString()), "hoops");
                    }

                    PracticeTheme.AddComponent(PracticeTheme.Sfx.Go);
                    if (num == 1)
                    {
                        SaveState(route, 0f);
                    }
                    else
                    {
                        trainer.Say(BuildDrillsText2("Hoop 1 of ", num.ToString(), " · go"), Color.white);
                    }
                }
                else if (HoopRunning && HoopNext < num && GetHoops(route, HoopNext, worldPosition3, inputPosition, inputValue2))
                {
                    HoopNext++;
                    if (HoopNext >= num)
                    {
                        SaveState(route, inputValue - elapsedTime11);
                    }
                    else
                    {
                        PracticeTheme.AddComponent(PracticeTheme.Sfx.Split);
                        trainer.Say(Concat(new string[6]
                        {
                                "Hoop ",
                                HoopNext.ToString(),
                                " of ",
                                num.ToString(),
                                "   ",
                                Trainer.Clock(inputValue - elapsedTime11),
                        }), Color.white);
                    }
                }

                if (HoopRunning && inputValue - elapsedTime11 > 300f)
                {
                    HoopRunning = false;
                }
            }
        }

        worldPosition3 = inputPosition;
        isEnabled5     = true;
    }

    private static bool GetHoops(RouteData inputRouteData, int inputIndex, Vector3 inputPosition, Vector3 inputPosition2, float inputValue)
    {
        Vector3 val  = inputRouteData.hoops[inputIndex];
        Vector3 val2 = Quaternion.Euler(0f, inputRouteData.hoopYaws[inputIndex], 0f) * Vector3.forward;
        float   num  = Vector3.Dot(inputPosition  - val, val2);
        float   num2 = Vector3.Dot(inputPosition2 - val, val2);
        if (num != num2 && num > 0f != num2 > 0f)
        {
            Vector3 val3 = inputPosition + (inputPosition2 - inputPosition) * (num / (num - num2)) - val;

            return val3.sqrMagnitude <= 0.80999994f * inputValue * inputValue;
        }

        return false;
    }

    private void SaveState(RouteData inputRouteData, float inputValue)
    {
        HoopRunning = false;
        if (inputRouteData.hoops.Count < 2)
        {
            return;
        }

        if (SlowMo.Active)
        {
            isEnabled9 = false;
            trainer.Say(BuildDrillsText2("Hoops   ", Trainer.Clock(inputValue), "   slow motion, not saved"), Trainer.TextLo);
            PracticeTheme.AddComponent(PracticeTheme.Sfx.Finish);

            return;
        }

        bool  flag2;
        bool  flag     = (flag2 = inputRouteData.hoopBest <= 0f) || inputValue < inputRouteData.hoopBest;
        float hoopBest = inputRouteData.hoopBest;
        inputRouteData.hoopLast = inputValue;
        if (flag)
        {
            inputRouteData.hoopBest = inputValue;
        }

        trainer.Routes.Save(trainer.Slot);
        if (isEnabled9)
        {
            Stats  stats = trainer.Stats;
            string result;
            if (flag2)
            {
                result = "First run";
            }
            else
            {
                result = flag ? "New best" : "Finished";
            }

            stats.EndRun(result, inputValue, flag2 ? -1f : hoopBest, flag && !flag2);
        }

        isEnabled9 = false;
        string text = BuildDrillsText2("Hoops   ", Trainer.Clock(inputValue), flag2 ? "" : BuildDrillsText("   ", Trainer.Delta(inputValue - hoopBest)));
        trainer.Say(text, flag ? PracticeTheme.themeColor3 : PracticeTheme.GetAbs(inputValue - hoopBest));
        PracticeTheme.AddComponent(flag ? PracticeTheme.Sfx.Best : PracticeTheme.Sfx.Finish);
        UpdateDrillsState6(true,  0.5f, 0.1f);
        UpdateDrillsState6(false, 0.5f, 0.1f);
    }

    public int HoopState(int i)
    {
        if (!HoopRunning)
        {
            return i == 0 ? 1 : 0;
        }

        if (i >= HoopNext)
        {
            return i == HoopNext ? 1 : 0;
        }

        return 2;
    }

    public float HoopClock(float now)
    {
        if (!HoopRunning)
        {
            return 0f;
        }

        return now - elapsedTime11;
    }

    private static void UpdateDrillsState6(bool inputEnabled, float inputValue, float inputValue2)
    {
        try
        {
            if (AreDifferent(GetInstance3(), null))
            {
                StartVibration(GetInstance3(), inputEnabled, inputValue, inputValue2);
            }
        }
        catch (Exception) { }
    }

    private static string GetMainCamera(Vector3 inputPosition)
    {
        GorillaTagger val = GetInstance3();
        float         num = AreDifferent(val, null) && AreDifferent(val.mainCamera, null) ? Vector3.Distance(GetPosition(GetTransform(val.mainCamera)), inputPosition) : 0f;
        if (!(num >= 10f))
        {
            return BuildDrillsText(num.ToString("0.0"), " m");
        }

        return BuildDrillsText(num.ToString("0"), " m");
    }

    private static GTPlayer GetInstance2() => GTPlayer.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static string ReadAllText(string inputText) => File.ReadAllText(inputText);

    private static void SetFromJsonOverwrite(string inputText, object inputInput) => JsonUtility.FromJsonOverwrite(inputText, inputInput);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildDrillsText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static string GetToJson(object inputInput, bool inputEnabled) => JsonUtility.ToJson(inputInput, inputEnabled);

    private static void WriteAllText(string inputText, string inputText2) => File.WriteAllText(inputText, inputText2);

    private static void Destroy(Object inputUnityObject) => Object.Destroy(inputUnityObject);

    private static void SetActive(GameObject inputGameObject, bool inputEnabled) => inputGameObject.SetActive(inputEnabled);

    private static Transform GetTransform(GameObject inputGameObject) => inputGameObject.transform;

    private static bool GetIsHandTouching(GTPlayer inputGTPlayer, bool inputEnabled) => inputGTPlayer.IsHandTouching(inputEnabled);

    private static RaycastHit GetTouchHitInfo(GTPlayer inputGTPlayer, bool inputEnabled) => inputGTPlayer.GetTouchHitInfo(inputEnabled);

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static Bounds GetBounds(Collider inputCollider) => inputCollider.bounds;

    private static bool GetRaycast(Vector3 inputPosition, Vector3 inputPosition2, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static GorillaTagger GetInstance3() => GorillaTagger.Instance;

    private static float GetScale(GTPlayer inputGTPlayer) => inputGTPlayer.scale;

    private static bool GetRaycast2(Vector3 inputPosition, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, out inputRaycastHit, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static string BuildDrillsText2(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static bool GetActiveSelf(GameObject inputGameObject) => inputGameObject.activeSelf;

    private static GameObject CreateGameObject(string inputText) => new(inputText);

    private static void SetDontDestroyOnLoad(Object inputUnityObject) => Object.DontDestroyOnLoad(inputUnityObject);

    private static void SetSharedMesh(MeshFilter inputMeshFilter, Mesh inputMesh) => inputMeshFilter.sharedMesh = inputMesh;

    private static void SetSharedMaterial(Renderer inputRenderer, Material inputMaterial) => inputRenderer.sharedMaterial = inputMaterial;

    private static void SetShadowCastingMode(Renderer inputRenderer, ShadowCastingMode inputShadowCastingMode) => inputRenderer.shadowCastingMode = inputShadowCastingMode;

    private static void SetPosition(Transform inputTransform, Vector3 inputPosition) => inputTransform.position = inputPosition;

    private static void SetLocalScale(Transform inputTransform, Vector3 inputPosition) => inputTransform.localScale = inputPosition;

    private static float GetTime() => Time.time;

    private static void SetColor(Material inputMaterial, Color inputColor) => inputMaterial.color = inputColor;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static float GetUnscaledTime() => Time.unscaledTime;

    private static Random CreateRandom() => new();

    private static string BuildDrillsText3(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    [Serializable]
    private sealed class DrillsHelper
    {
        public bool hasSpot;

        public bool hasLava;

        public Vector3 spot;

        public float spotYaw;

        public float lavaY;

        public float bestJump;

        public float bestHeight;
    }

    [Serializable]
    private sealed class DrillsCallbackState
    {
        public static readonly DrillsCallbackState instance = new();

        internal bool CheckDrillsState(int inputIndex) => !Tablet.IsOut;
    }

    private sealed class DrillsCallbackState2
    {

        public float   elapsedTime;
        public Vector3 worldPosition;

        internal bool CheckDrillsState(Vector3 inputPosition)
        {
            Vector3 val = inputPosition - worldPosition;

            return val.sqrMagnitude < 9f * elapsedTime * elapsedTime;
        }
    }
}