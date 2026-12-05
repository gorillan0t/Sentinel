using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public sealed class TagGame
{
    public enum Phase
    {
        Off,
        Countdown,
        Playing,
        Done,
    }

    private const float elapsedTime = 3f;

    private const float elapsedTime2 = 6f;

    private const float elapsedTime3 = 0.3f;

    private const float elapsedTime4 = 0.1f;

    private const float elapsedTime5 = 9.81f;

    private const float elapsedTime6 = 0.55f;

    private const float elapsedTime7 = 1.3f;

    private const float elapsedTime8 = 0.45f;

    private static readonly float[] floatArray;

    private static readonly float[] floatArray2;

    private static readonly float[] floatArray3;

    private static readonly float[] floatArray4;

    private static readonly float[] floatArray5;

    private static readonly float[] floatArray6;

    private static readonly float[] floatArray7;

    private static readonly float[] floatArray8;

    private static readonly string[] stringArray;

    private static readonly Color[] colorArray;

    private readonly Banner instance = new();

    private readonly List<TagGameHelper> items = new();

    private readonly List<(Vector3 Head, float Ground)> items2 = new();

    private readonly List<Vector3> items3 = new();

    private readonly List<BotBody> items4 = new();

    private readonly Random random = CreateRandom();

    private readonly TargetRecords targetRecords;

    private readonly Trainer trainer;

    private BotMoves botMoves;

    private BotRig botRig;

    private string displayText;

    private float elapsedTime10;

    private float elapsedTime11;

    private float elapsedTime12;

    private float elapsedTime13;

    private float elapsedTime14;

    private float elapsedTime15;

    private float elapsedTime16;

    private float elapsedTime17 = 1f;

    private float elapsedTime18;

    private float elapsedTime19;

    private float elapsedTime20;

    private float elapsedTime9;

    private GhostSource ghostSource;

    private bool isEnabled2;

    private bool isEnabled3;

    private Material material;

    private Material material2;

    private Quaternion[] quaternionArray;

    private int selectedIndex;

    private int selectedIndex2;

    private Vector3[] vector3Array;

    private Vector3 worldPosition;

    static TagGame()
    {
        float[] array = new float[4];
        array      = new[] { 2.5999999f, 3.79999995f, 5.19999981f, 6.80000019f, };
        floatArray = array;
        float[] array2 = new float[4];
        array2      = new[] { 0f, 0.150000006f, 0.349999994f, 0.5f, };
        floatArray2 = array2;
        float[] array3 = new float[4];
        array3      = new[] { 2.20000005f, 3f, 3.79999995f, 4.5999999f, };
        floatArray3 = array3;
        floatArray4 = new float[4] { 0f, 0f, 1.6f, 1.9f, };
        float[] array4 = new float[4];
        array4      = new[] { 1.60000002f, 2.20000005f, 2.79999995f, 3.5999999f, };
        floatArray5 = array4;
        float[] array5 = new float[4];
        array5      = new[] { 3.20000005f, 4.19999981f, 5f, 5.80000019f, };
        floatArray6 = array5;
        float[] array6 = new float[4];
        array6      = new[] { 3f, 4.5f, 5.5f, 6.5f, };
        floatArray7 = array6;
        float[] array7 = new float[4];
        array7      = new[] { 1.5f, 3f, 4f, 5f, };
        floatArray8 = array7;
        stringArray = new string[4] { "Easy", "Normal", "Hard", "Pro", };
        colorArray = new Color[12]
        {
                new(0.85f, 0.12f, 0.12f),
                new(0.2f, 0.42f, 0.95f),
                new(0.22f, 0.75f, 0.3f),
                new(0.58f, 0.3f, 0.9f),
                new(1f, 0.5f, 0.78f),
                new(0.98f, 0.85f, 0.2f),
                new(0.2f, 0.85f, 0.9f),
                new(0.13f, 0.13f, 0.15f),
                new(0.92f, 0.92f, 0.94f),
                new(0.45f, 0.29f, 0.16f),
                new(0.55f, 0.95f, 0.2f),
                new(0.12f, 0.16f, 0.45f),
        };
    }

    public TagGame(Trainer inputTrainer, string inputText)
    {
        trainer       = inputTrainer;
        targetRecords = new TargetRecords(inputText, "tag.json");
    }

    public int TimesTagged { get; private set; }

    public bool Endless { get; private set; }

    public Phase State { get; private set; }

    public int Role { get; private set; }

    public int Count => items.Count;

    public int TaggedCount { get; private set; }

    public float Result { get; private set; }

    public bool Won { get; private set; }

    public bool NewBest { get; private set; }

    public float Nearest { get; private set; } = -1f;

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

    public int MoveFrames
    {
        get
        {
            if (botMoves == null)
            {
                return 0;
            }

            return botMoves.Frames;
        }
    }

    public bool Animated
    {
        get
        {
            if (botRig == null)
            {
                if (botMoves == null)
                {
                    return false;
                }

                return botMoves.Frames > 1;
            }

            return true;
        }
    }

    public string TagInfo { get; private set; } = "";

    public Vector3? DemoHand { get; set; }

    public float SpeedScale { get; set; } = 1f;

    public float? RoundOverride { get; set; }

    private Settings CurrentSettings => trainer.S;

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

    public string Note { get; private set; }

    private float CurrentValue => (floatArray6[selectedIndex2] * floatArray6[selectedIndex2] / 19.62f - 0.3f) * elapsedTime17;

    public string ResultText
    {
        get
        {
            if (Role == 0)
            {
                if (Won)
                {
                    return BuildTagGameText2("Survived ", Trainer.Clock(Result));
                }

                return BuildTagGameText2("Tagged after ", Trainer.Clock(Result));
            }

            if (Won)
            {
                return BuildTagGameText2(Count == 1 ? "Tagged it in " : "Tagged them all in ", Trainer.Clock(Result));
            }

            return Concat(new string[5]
            {
                    "Time's up · ",
                    TaggedCount.ToString(),
                    " of ",
                    Count.ToString(),
                    " tagged",
            });
        }
    }

    public string BestText
    {
        get
        {
            if (CurrentSettings.TagEndless)
            {
                return "No end: free play, no best kept";
            }

            float num = targetRecords.Get(BuildTagGameText());
            if (num > 0f)
            {
                if (CurrentSettings.TagRole.Value != 0)
                {
                    return Trainer.Clock(num);
                }

                if (!(num < CurrentSettings.TagRoundSeconds - 0.01f))
                {
                    return "Survived it all";
                }

                return BuildTagGameText2("Lasted ", Trainer.Clock(num));
            }

            return "None yet";
        }
    }

    public string SkillHelp => CurrentSettings.TagSkill.Value switch
                               {
                                       0     => "About 2.6 m/s, small hops, no tricks",
                                       1     => "About 3.8 m/s. Chasers lunge and jump up at you",
                                       2     => "About 5.2 m/s. Chasers aim ahead of you and climb, runners cut sideways",
                                       var _ => "About 6.8 m/s, big leaps. Every trick, and runners climb away",
                               };

    public string WristTitle
    {
        get
        {
            if (!Endless)
            {
                if (Role == 0)
                {
                    return "Tag · get away";
                }

                return "Tag · catch them";
            }

            if (Role == 0)
            {
                return "Chasers";
            }

            return "Runners";
        }
    }

    public int ShownBodies => items4.FindAll(inputBotBody => inputBotBody.Visible).Count;

    public int PullUpCount { get; private set; }

    private bool CheckTagGameState(Vector3 inputPosition)
    {
        foreach (Vector3 item in items3)
        {
            if (!(Vector3.Distance(CreateVector3(item), CreateVector3(inputPosition)) >= 1.5f * elapsedTime17))
            {
                return true;
            }
        }

        return false;
    }

    public Setup FromSettings() =>
            new()
            {
                    Role    = CurrentSettings.TagRole.Value,
                    Skill   = CurrentSettings.TagSkill.Value,
                    Bots    = CurrentSettings.TagBots.Value,
                    Round   = RoundOverride ?? CurrentSettings.TagRoundSeconds,
                    Moves   = CurrentSettings.TagMoves.Value,
                    Warn    = CurrentSettings.TagWarn.Value,
                    Endless = CurrentSettings.TagEndless && !RoundOverride.HasValue,
            };

    public void Dispose()
    {
        instance.Dispose();
        foreach (BotBody item in items4)
        {
            item.Dispose();
        }
    }

    public string Start(Transform head, float playerScale, Setup setup = null)
    {
        Stop(null);
        GhostSource source = trainer.Source;
        if (source != null)
        {
            bool flag = setup == null;
            if (setup == null)
            {
                setup = FromSettings();
            }

            elapsedTime17  = playerScale;
            Role           = setup.Role;
            selectedIndex2 = Mathf.Clamp(setup.Skill, 0, 3);
            elapsedTime14  = floatArray[selectedIndex2] * elapsedTime17;
            elapsedTime15  = floatArray2[selectedIndex2];
            elapsedTime13  = setup.Round;
            isEnabled2     = setup.Warn;
            isEnabled3     = setup.Quiet;
            Endless        = setup.Endless;
            displayText    = !flag || Endless ? null : BuildTagGameText();
            int           num       = Mathf.Clamp(setup.Bots, 1, 4);
            bool          isEnabled = Role == 0;
            List<Vector3> list      = TargetPlaces.Around(GetPosition(head), num, isEnabled ? 14f : 9f, 0.3f * elapsedTime17, elapsedTime17, random, null, isEnabled ? 6f : 3f);
            if (list.Count < num)
            {
                list = TargetPlaces.Around(GetPosition(head), num, isEnabled ? 14f : 9f, 0.3f * elapsedTime17, elapsedTime17, random, null, 2.5f);
            }

            if (list.Count < num)
            {
                list = TargetPlaces.Around(GetPosition(head), num, 24f, 0.3f * elapsedTime17, elapsedTime17, random, null, 2f);
            }

            if (list.Count < num)
            {
                List<Vector3> list2 = MapSpots.Find(GetPosition(head), elapsedTime17, random, new MapSpots.Options
                {
                        Clearance  = 0.5f,
                        MinHeight  = 0.5f,
                        MaxHeight  = 1.2f,
                        MaxFromYou = 35f,
                        Want       = 80,
                });

                list2.RemoveAll(val3 =>
                                {
                                    return Vector3.Distance(val3, TagGameCallbackState2.GetPosition(head)) < (isEnabled ? 6f : 3f) * elapsedTime17;
                                });

                list2.Sort((val3, val4) =>
                           {
                               return Vector3.Distance(val3, TagGameCallbackState2.GetPosition(head)).CompareTo(Vector3.Distance(val4, TagGameCallbackState2.GetPosition(head)));
                           });

                List<Vector3> list3 = new(list);
                foreach (Vector3 item in list2)
                {
                    if (list3.Count >= num)
                    {
                        break;
                    }

                    bool flag2 = true;
                    foreach (Vector3 item2 in list3)
                    {
                        flag2 &= Vector3.Distance(item, item2) > 1.5f * elapsedTime17;
                    }

                    if (flag2)
                    {
                        list3.Add(item);
                    }
                }

                list = list3;
            }

            if (list.Count != 0)
            {
                UpdateTagGameState(source);
                botMoves = setup.Moves ? BotMoves.FromClip(trainer.FindMovesClip()) : null;
                if (botMoves != null && !botMoves.Lively(source))
                {
                    botMoves = null;
                }

                if (botMoves == null)
                {
                    if (botRig == null || ghostSource != source)
                    {
                        botRig      = BotRig.From(source);
                        ghostSource = source;
                    }

                    if (botRig == null)
                    {
                        botMoves = BotMoves.FromPose(source);
                    }
                    else
                    {
                        vector3Array    = new Vector3[botRig.Bones];
                        quaternionArray = new Quaternion[botRig.Bones];
                    }
                }

                while (items4.Count < list.Count)
                {
                    items4.Add(new BotBody(source, BuildTagGameText2("Training bot ", (items4.Count + 1).ToString())));
                }

                List<Color> list4 = new(colorArray);
                for (int num2 = list4.Count - 1; num2 > 0; num2--)
                {
                    int         num3   = GetNext(random, num2 + 1);
                    List<Color> list5  = list4;
                    int         index  = num2;
                    int         index2 = num3;
                    Color       value  = list4[num3];
                    Color       value2 = list4[num2];
                    list5[index]  = value;
                    list4[index2] = value2;
                }

                int        capturedSelectedIndex = SelectedIndex;
                RaycastHit capturedRaycastHit    = default;
                for (int num4 = 0; num4 < list.Count; num4++)
                {
                    Vector3 val = list[num4];
                    bool    flag3;
                    if (flag3 = GetRaycast(val, Vector3.down, ref capturedRaycastHit, 8f * elapsedTime17, capturedSelectedIndex, (QueryTriggerInteraction)1) && capturedRaycastHit.normal.y > 0.45f)
                    {
                        val.y = capturedRaycastHit.point.y + 0.55f * elapsedTime17;
                    }

                    Quaternion val2 = Quaternion.LookRotation(GetY(GetPosition(head) - val));
                    float      y    = val2.eulerAngles.y;
                    items.Add(new TagGameHelper
                    {
                            worldPosition  = val,
                            elapsedTime30  = val.y,
                            elapsedTime4   = y,
                            elapsedTime5   = y,
                            botBody        = items4[num4],
                            elapsedTime8   = (float)GetNextDouble(random) * 10f,
                            worldPosition5 = val,
                            isEnabled3     = flag3,
                            elapsedTime21  = flag3 ? 0.55f : 3f,
                            elapsedTime18  = GetTime() + 3f + (float)GetNextDouble(random),
                            elapsedTime23  = num4 == 0 ? 0f : (num4 % 2 == 1 ? 1f : -1f) * (1f + 0.5f * ((num4 - 1) / 2)),
                    });

                    items4[num4].SetColour(list4[num4 % list4.Count]);
                    items[items.Count - 1].instance.Style = BotRig.Style.Pick(random);
                }

                worldPosition = GetPosition(head);
                items2.Clear();
                items3.Clear();
                elapsedTime9  = 0f;
                TagInfo       = "";
                TaggedCount   = 0;
                Result        = 0f;
                NewBest       = false;
                isEnabled     = false;
                Nearest       = -1f;
                TimesTagged   = 0;
                elapsedTime20 = 0f;
                elapsedTime18 = 0f;
                State         = Phase.Countdown;
                elapsedTime10 = GetTime() + (Endless ? 1.2f : 3f);
                selectedIndex = 0;
                if (Endless)
                {
                    instance.Show(Role == 0 ? "Here they come" : "Go get them", 1.1f);
                }

                Note = list.Count < num ? BuildTagGameText3("Only found room for ", list.Count.ToString(), list.Count == 1 ? " bot" : " bots") : null;

                return Note;
            }

            return "No room for bots here. Try somewhere more open";
        }

        return "Can't start right now";
    }

    private void UpdateTagGameState(GhostSource inputGhostSource)
    {
        if (!AreDifferent(material, null))
        {
            material  = GetSkin(inputGhostSource, new Color(1f,    0.42f, 0.12f));
            material2 = GetSkin(inputGhostSource, new Color(0.86f, 0.9f,  0.95f));
        }
    }

    private static Material GetSkin(GhostSource inputGhostSource, Color inputColor)
    {
        Material val = !AreDifferent(inputGhostSource.Skin, null) || !AreDifferent(GetSharedMaterial(inputGhostSource.Skin), null) ? PracticeUiResources.Add2(inputColor, 2000) : CreateMaterial(GetSharedMaterial(inputGhostSource.Skin));
        if (GetHasProperty(val, "_BaseColor"))
        {
            SetColor(val, "_BaseColor", inputColor);
        }

        if (GetHasProperty(val, "_Color"))
        {
            SetColor(val, "_Color", inputColor);
        }

        SetName(val, "Training bot");

        return val;
    }

    public void Stop(string why)
    {
        if (State == Phase.Playing && !Endless)
        {
            trainer.Stats.CancelRun();
        }

        State = Phase.Off;
        foreach (TagGameHelper item in items)
        {
            item.botBody.Hide();
        }

        items.Clear();
        instance.Hide();
        Nearest = -1f;
    }

    public string StopByUser()
    {
        if (!Active)
        {
            return "No tag round running";
        }

        float  num = GetTime();
        string result;
        if (!Endless || State != Phase.Playing)
        {
            result = "Tag round stopped";
        }
        else
        {
            result = Role == 0 ? Concat(new string[5]
            {
                    "Done · tagged ",
                    TimesTagged.ToString(),
                    TimesTagged == 1 ? " time" : " times",
                    " · longest away ",
                    Trainer.Clock(Mathf.Max(elapsedTime20, num - elapsedTime19)),
            }) : BuildTagGameText2("Done · caught ", TaggedCount.ToString());
        }

        Stop(null);

        return result;
    }

    public void Tick(float now, Transform head, Transform left, Transform right, Vector3 playerVelocity)
    {
        instance.Tick(head, elapsedTime17);
        if (State == Phase.Countdown)
        {
            int num = Mathf.CeilToInt(elapsedTime10 - now);
            if (!Endless && num != selectedIndex && num > 0)
            {
                selectedIndex = num;
                instance.Show(num.ToString(), 0.95f);
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Armed);
            }

            foreach (TagGameHelper item in items)
            {
                float      field = item.elapsedTime4;
                Quaternion val   = Quaternion.LookRotation(GetY(GetPosition(head) - item.worldPosition));
                item.elapsedTime4 = Mathf.MoveTowardsAngle(field, val.eulerAngles.y, 360f * GetDeltaTime());
            }

            if (now >= elapsedTime10)
            {
                State         = Phase.Playing;
                elapsedTime11 = elapsedTime19 = now;
                if (!Endless)
                {
                    trainer.Stats.BeginRun(WristTitle, "tag");
                }

                if (!Endless)
                {
                    instance.Show(Role == 0 ? "Run" : "Go", 0.6f);
                }

                PracticeTheme.AddComponent(PracticeTheme.Sfx.Go);
            }
        }
        else if (State == Phase.Playing)
        {
            RunEncoder(now, head, left, right, playerVelocity);
        }

        ShowPoseState(now, GetPosition(head));
    }

    private void RunEncoder(float inputValue, Transform inputTransform, Transform inputTransform2, Transform inputTransform3, Vector3 inputPosition)
    {
        float capturedElapsedTime = Mathf.Min(GetDeltaTime(), 0.05f);
        bool  flag;
        if ((flag = Role == 0) && inputValue >= elapsedTime9)
        {
            elapsedTime9 = inputValue + 0.15f;
            float      num                = float.NaN;
            RaycastHit capturedRaycastHit = default;
            if (GetRaycast(GetPosition(inputTransform), Vector3.down, ref capturedRaycastHit, 6f * elapsedTime17, SelectedIndex, (QueryTriggerInteraction)1) && capturedRaycastHit.normal.y > 0.45f && GetPosition(inputTransform).y - capturedRaycastHit.point.y < 1.9f * elapsedTime17)
            {
                num = capturedRaycastHit.point.y;
            }

            RaycastHit capturedRaycastHit2 = default;
            if (GetSphereCast(GetPosition(inputTransform), 0.3f * elapsedTime17, Vector3.down, ref capturedRaycastHit2, 6f * elapsedTime17, SelectedIndex, (QueryTriggerInteraction)1) && capturedRaycastHit2.normal.y > 0.45f && GetPosition(inputTransform).y - capturedRaycastHit2.point.y < 1.9f * elapsedTime17 && (float.IsNaN(num) || capturedRaycastHit2.point.y > num))
            {
                num = capturedRaycastHit2.point.y;
            }

            items2.Add((GetPosition(inputTransform), num));
            if (items2.Count > 170)
            {
                items2.RemoveAt(0);
            }
        }

        bool capturedIsEnabled = GetQueriesHitBackfaces();
        SetQueriesHitBackfaces(true);
        try
        {
            foreach (TagGameHelper item in items)
            {
                if (!item.isEnabled2)
                {
                    if (inputValue >= item.elapsedTime7)
                    {
                        Clamp01State(item, inputValue, GetPosition(inputTransform), inputPosition);
                    }

                    MoveTowardsState(item, inputValue, capturedElapsedTime, GetPosition(inputTransform));
                }
            }

            UpdateTagGameState3();
        }
        finally
        {
            SetQueriesHitBackfaces(capturedIsEnabled);
        }

        Nearest = -1f;
        bool flag2 = false;
        foreach (TagGameHelper item2 in items)
        {
            if (!item2.isEnabled2)
            {
                float num2 = Vector3.Distance(item2.worldPosition, GetPosition(inputTransform));
                if (Nearest < 0f || num2 < Nearest)
                {
                    Nearest = num2;
                }

                if (!flag2 && inputValue >= elapsedTime18 && CheckTagGameState3(item2, GetPosition(inputTransform)))
                {
                    flag2 = true;
                    Vector3  val   = GetPosition(inputTransform) - item2.worldPosition;
                    string[] array = new string[5] { "tagged from ", null, null, null, null, };
                    Vector2  val2  = new(val.x, val.z);
                    array[1] = val2.magnitude.ToString("0.0");
                    array[2] = " m away, ";
                    array[3] = val.y.ToString("0.0");
                    array[4] = " m below your head";
                    TagInfo  = Concat(array);
                }
            }
        }

        float num3 = inputValue - elapsedTime11;
        if (flag)
        {
            if (flag2 && Endless)
            {
                TimesTagged++;
                trainer.Stats.AddTagged();
                elapsedTime20 = Mathf.Max(elapsedTime20, inputValue - elapsedTime19);
                elapsedTime19 = inputValue;
                instance.Show(BuildTagGameText2("Tagged · ", TimesTagged.ToString()), 1.1f, PracticeTheme.themeColor4);
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Nope);
                UpdateTagGameState7(true,  0.8f, 0.2f);
                UpdateTagGameState7(false, 0.8f, 0.2f);
                foreach (TagGameHelper item3 in items)
                {
                    if (Vector3.Distance(item3.worldPosition, GetPosition(inputTransform)) < 6f * elapsedTime17)
                    {
                        UpdateTagGameState2(item3, GetPosition(inputTransform));
                    }
                }

                elapsedTime18 = inputValue + 2f;
                flag2         = false;
            }

            if (flag2)
            {
                UpdateTagGameState6(num3, inputValue);

                return;
            }

            if (isEnabled2 && Nearest >= 0f && Nearest < 2.5f * elapsedTime17 && inputValue >= elapsedTime16)
            {
                float num4 = 1f                  - Nearest / (2.5f * elapsedTime17);
                UpdateTagGameState7(true,  0.15f + 0.45f   * num4, 0.04f);
                UpdateTagGameState7(false, 0.15f + 0.45f   * num4, 0.04f);
                elapsedTime16 = inputValue + Mathf.Lerp(0.5f, 0.15f, num4);
            }

            if (!Endless && num3 >= elapsedTime13)
            {
                UpdateTagGameState5(elapsedTime13, inputValue);
            }

            return;
        }

        float capturedElapsedTime2 = 0.55f * elapsedTime17;
        foreach (TagGameHelper item4 in items)
        {
            if (item4.isEnabled2)
            {
                continue;
            }

            Vector3 capturedWorldPosition = item4.worldPosition - Vector3.up * 0.35f * elapsedTime17;
            if (GetSqrMagnitude(inputTransform2, item4.worldPosition, capturedWorldPosition, capturedElapsedTime2) || GetSqrMagnitude(inputTransform3, item4.worldPosition, capturedWorldPosition, capturedElapsedTime2) || CheckTagGameState4(item4.worldPosition, capturedWorldPosition, capturedElapsedTime2))
            {
                TaggedCount++;
                trainer.Stats.AddCatch();
                PracticeTheme.AddComponent(PracticeTheme.Sfx.Pop);
                UpdateTagGameState7(true,  0.6f, 0.06f);
                UpdateTagGameState7(false, 0.6f, 0.06f);
                if (Endless)
                {
                    UpdateTagGameState2(item4, GetPosition(inputTransform));

                    continue;
                }

                item4.isEnabled2 = true;
                item4.botBody.Hide();
            }
        }

        if (!Endless)
        {
            if (TaggedCount >= items.Count)
            {
                UpdateTagGameState5(num3, inputValue);
            }
            else if (num3 >= elapsedTime13)
            {
                UpdateTagGameState6(num3, inputValue);
            }
        }
    }

    private void UpdateTagGameState2(TagGameHelper inputTagGameHelper, Vector3 inputPosition, Vector3? inputVector3 = null)
    {
        List<Vector3> list = TargetPlaces.Around(inputPosition, !inputVector3.HasValue ? 1 : 8, 18f, 0.3f * elapsedTime17, elapsedTime17, random, null, 12f);
        if (list.Count == 0)
        {
            list = TargetPlaces.Around(inputPosition, 1, 12f, 0.3f * elapsedTime17, elapsedTime17, random, null, 6f);
        }

        if (list.Count == 0)
        {
            return;
        }

        Vector3 val = list[0];
        if (inputVector3.HasValue)
        {
            foreach (Vector3 item in list)
            {
                if (Vector3.Distance(CreateVector3(item), CreateVector3(inputVector3.Value)) > Vector3.Distance(CreateVector3(val), CreateVector3(inputVector3.Value)))
                {
                    val = item;
                }
            }
        }

        bool       field;
        RaycastHit capturedRaycastHit = default;
        if (field = GetRaycast(val, Vector3.down, ref capturedRaycastHit, 8f * elapsedTime17, SelectedIndex, (QueryTriggerInteraction)1) && capturedRaycastHit.normal.y > 0.45f)
        {
            val.y = capturedRaycastHit.point.y + 0.55f * elapsedTime17;
        }

        inputTagGameHelper.worldPosition    = inputTagGameHelper.worldPosition5 = val;
        inputTagGameHelper.worldPosition2   = Vector3.zero;
        inputTagGameHelper.isEnabled3       = field;
        inputTagGameHelper.isEnabled4       = false;
        inputTagGameHelper.isEnabled        = false;
        inputTagGameHelper.elapsedTime3     = 0f;
        inputTagGameHelper.elapsedTime2     = -1f;
        inputTagGameHelper.optionalPosition = null;
        inputTagGameHelper.elapsedTime9     = 0f;
        Quaternion val2                                                   = Quaternion.LookRotation(GetY(inputPosition - val));
        inputTagGameHelper.elapsedTime4 = inputTagGameHelper.elapsedTime5 = val2.eulerAngles.y;
    }

    private bool CheckTagGameState2(TagGameHelper inputTagGameHelper, Vector3 inputPosition, float inputValue)
    {
        float num  = ComputeTagGameValue(inputPosition);
        float num2 = inputTagGameHelper.worldPosition.y - Mathf.Min(inputTagGameHelper.elapsedTime21, 1.5f) * elapsedTime17;
        if (inputTagGameHelper.elapsedTime3 > inputValue)
        {
            if (inputTagGameHelper.isEnabled3 && num2 > num - 0.5f * elapsedTime17)
            {
                inputTagGameHelper.elapsedTime3 = 0f;
            }

            return inputTagGameHelper.elapsedTime3 > inputValue;
        }

        float num3 = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(inputPosition));
        if (!(inputPosition.y - inputTagGameHelper.worldPosition.y > 1.5f * elapsedTime17) || !(num - num2 > 0.9f * elapsedTime17) || !(num3 < 7f * elapsedTime17))
        {
            if (num3 > 9f * elapsedTime17)
            {
                inputTagGameHelper.elapsedTime2 = -1f;
            }

            return false;
        }

        if (inputTagGameHelper.elapsedTime2 < 0f)
        {
            inputTagGameHelper.elapsedTime2 = inputValue;
        }

        if (inputValue - inputTagGameHelper.elapsedTime2 >= 0.3f)
        {
            if (inputValue - inputTagGameHelper.elapsedTime3 > 3f)
            {
                inputTagGameHelper.elapsedTime28 = inputValue;
            }

            inputTagGameHelper.elapsedTime3 = inputValue + 15f;
            inputTagGameHelper.elapsedTime2 = -1f;

            return true;
        }

        return false;
    }

    private bool Clamp01Result(TagGameHelper inputTagGameHelper, Vector3 inputPosition, float inputValue, bool inputEnabled = false)
    {
        float num  = inputPosition.y - inputTagGameHelper.worldPosition.y;
        float num2 = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(inputPosition));
        float num3 = inputTagGameHelper.elapsedTime3 > inputValue ? Mathf.Clamp01((inputValue - inputTagGameHelper.elapsedTime28 - 1f) / 3f) : 0f;
        float num4 = floatArray7[selectedIndex2] + floatArray8[selectedIndex2] * num3;
        if (inputEnabled && inputValue - inputTagGameHelper.elapsedTime28 < 2f)
        {
            num4 = Mathf.Min(num4, CurrentValue / elapsedTime17 + 1.3f + 0.6f);
        }

        if (num < 1f * elapsedTime17 || num > num4 * elapsedTime17 || num2 > (3.5f + num3) * elapsedTime17)
        {
            return false;
        }

        float      num5               = ComputeTagGameValue(inputPosition);
        int        num6               = SelectedIndex;
        Vector3    val                = GetY(inputTagGameHelper.worldPosition - inputPosition);
        float[]    array              = new float[3] { 0.7f, 0.35f, 0f, };
        int        num7               = 0;
        RaycastHit capturedRaycastHit = default;
        Vector3    val3;
        while (true)
        {
            if (num7 < array.Length)
            {
                float   num8 = array[num7];
                Vector3 val2 = new Vector3(inputPosition.x, num5, inputPosition.z) + val * num8 * elapsedTime17;
                if ((GetRaycast(val2 + Vector3.up * 1f * elapsedTime17, Vector3.down, ref capturedRaycastHit, 2f * elapsedTime17, num6, (QueryTriggerInteraction)1) || GetSphereCast(val2 + Vector3.up * 1f * elapsedTime17, 0.3f * elapsedTime17, Vector3.down, ref capturedRaycastHit, 2f * elapsedTime17, num6, (QueryTriggerInteraction)1)) && !(capturedRaycastHit.normal.y < 0.6f) && !(Mathf.Abs(capturedRaycastHit.point.y - num5) > 0.6f * elapsedTime17))
                {
                    val3 = capturedRaycastHit.point + Vector3.up * 0.55f * elapsedTime17;
                    if (!GetCheckSphere(val3, 0.3f * elapsedTime17 * 0.7f, num6, (QueryTriggerInteraction)1))
                    {
                        break;
                    }
                }

                num7++;

                continue;
            }

            return false;
        }

        inputTagGameHelper.isEnabled = true;
        PullUpCount++;
        inputTagGameHelper.displayText     = "pull-up";
        inputTagGameHelper.worldPosition9  = inputTagGameHelper.worldPosition;
        inputTagGameHelper.worldPosition10 = val3;
        inputTagGameHelper.elapsedTime29   = inputValue;
        inputTagGameHelper.isEnabled4      = false;
        inputTagGameHelper.isEnabled3      = false;
        inputTagGameHelper.worldPosition2  = Vector3.zero;
        inputTagGameHelper.worldPosition6  = -val;

        return true;
    }

    private float ComputeTagGameValue(Vector3 inputPosition)
    {
        int num = items2.Count - 1;
        while (num >= 0 && num >= items2.Count - 14)
        {
            if (float.IsNaN(items2[num].Ground))
            {
                num--;

                continue;
            }

            return items2[num].Ground;
        }

        return inputPosition.y - 1.2f * elapsedTime17;
    }

    private bool CheckTagGameState3(TagGameHelper inputTagGameHelper, Vector3 inputPosition)
    {
        Vector3 val = inputPosition - inputTagGameHelper.worldPosition;
        if (val.sqrMagnitude < 1f * elapsedTime17 * elapsedTime17)
        {
            return true;
        }

        Vector2 val2 = new(val.x, val.z);
        if (val2.magnitude < 0.9f * elapsedTime17 && val.y > -0.4f * elapsedTime17)
        {
            return val.y < 1.3f * elapsedTime17;
        }

        return false;
    }

    private static bool GetSqrMagnitude(Transform inputTransform, Vector3 inputPosition, Vector3 inputPosition2, float inputValue)
    {
        if (AreDifferent(inputTransform, null))
        {
            Vector3 val = GetPosition(inputTransform) - inputPosition;
            if (!(val.sqrMagnitude <= inputValue * inputValue))
            {
                val = GetPosition(inputTransform) - inputPosition2;

                return val.sqrMagnitude <= inputValue * inputValue;
            }

            return true;
        }

        return false;
    }

    private bool CheckTagGameState4(Vector3 inputPosition, Vector3 inputPosition2, float inputValue)
    {
        if (DemoHand.HasValue)
        {
            Vector3 val = DemoHand.Value - inputPosition;
            if (!(val.sqrMagnitude > inputValue * inputValue))
            {
                return true;
            }

            val = DemoHand.Value - inputPosition2;

            return val.sqrMagnitude <= inputValue * inputValue;
        }

        return false;
    }

    private void Clamp01State(TagGameHelper inputTagGameHelper, float inputValue, Vector3 inputPosition, Vector3 inputPosition2)
    {
        inputTagGameHelper.elapsedTime7 = inputValue + 0.1f;
        if (inputValue >= inputTagGameHelper.elapsedTime13)
        {
            if (Vector3.Distance(inputTagGameHelper.worldPosition, inputPosition) > 2f * elapsedTime17 && Vector3.Distance(inputTagGameHelper.worldPosition, inputTagGameHelper.worldPosition5) < 0.3f * elapsedTime17)
            {
                inputTagGameHelper.elapsedTime14  = inputValue + 0.8f;
                inputTagGameHelper.worldPosition4 = GetY(GetInsideUnitSphere());
                inputTagGameHelper.isEnabled5     = true;
            }

            inputTagGameHelper.worldPosition5 = inputTagGameHelper.worldPosition;
            inputTagGameHelper.elapsedTime13  = inputValue + 1.5f;
        }

        bool flag = false;
        inputTagGameHelper.worldPosition7 = inputPosition;
        Vector3 val;
        if (inputValue < inputTagGameHelper.elapsedTime14)
        {
            val = inputTagGameHelper.worldPosition4;
        }
        else if (Role != 0)
        {
            Vector3 val2 = GetY(inputTagGameHelper.worldPosition - inputPosition);
            val = val2;
            Vector3 val3 = CreateVector3(worldPosition - inputTagGameHelper.worldPosition);
            float   num  = val3.magnitude - 18f * elapsedTime17;
            if (num > -6f * elapsedTime17)
            {
                val += val3.normalized * Mathf.Clamp01((num + 6f * elapsedTime17) / (6f * elapsedTime17)) * 1.5f;
            }

            if (selectedIndex2 >= 2 && inputValue >= inputTagGameHelper.elapsedTime12)
            {
                inputTagGameHelper.worldPosition4 = Vector3.Cross(Vector3.up, val2) * (GetNextDouble(random) < 0.5 ? -1f : 1f);
                inputTagGameHelper.elapsedTime11  = inputValue + 0.4f;
                inputTagGameHelper.elapsedTime12  = inputValue + Mathf.Lerp(1f, 2f, (float)GetNextDouble(random));
            }

            if (inputValue < inputTagGameHelper.elapsedTime11)
            {
                val += inputTagGameHelper.worldPosition4 * 1.2f;
            }
        }
        else
        {
            Vector3 val4 = inputPosition + inputPosition2 * elapsedTime15;
            Vector3 val5 = val4;
            bool    flag2;
            if ((flag2 = CheckTagGameState2(inputTagGameHelper, inputPosition, inputValue)) && inputTagGameHelper.isEnabled3 && !inputTagGameHelper.isEnabled && inputValue - inputTagGameHelper.elapsedTime28 > 1f && Clamp01Result(inputTagGameHelper, inputPosition, inputValue, true))
            {
                return;
            }

            if (flag2)
            {
                if (inputValue >= inputTagGameHelper.elapsedTime26)
                {
                    if (inputTagGameHelper.elapsedTime26 > 0f && !inputTagGameHelper.isEnabled4 && Vector3.Distance(inputTagGameHelper.worldPosition, inputTagGameHelper.worldPosition8) < 0.6f * elapsedTime17)
                    {
                        inputTagGameHelper.elapsedTime27 = inputValue + 4f;
                    }

                    inputTagGameHelper.elapsedTime26  = inputValue + 1.5f;
                    inputTagGameHelper.worldPosition8 = inputTagGameHelper.worldPosition;
                }

                Vector3? val6                  = inputValue < inputTagGameHelper.elapsedTime27 ? null : ComputeTagGameValue2(inputTagGameHelper);
                Vector3  capturedWorldPosition = inputPosition;
                bool     flag3                 = !val6.HasValue;
                if (val6.HasValue && val6.Value.y - inputTagGameHelper.worldPosition.y > CurrentValue + 0.2f * elapsedTime17 && Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(val6.Value)) < 4f * elapsedTime17)
                {
                    flag3                 = true;
                    capturedWorldPosition = val6.Value + Vector3.up * 0.6f * elapsedTime17;
                }

                if (flag3)
                {
                    if (inputValue >= inputTagGameHelper.elapsedTime)
                    {
                        inputTagGameHelper.optionalPosition = AddResult(inputTagGameHelper.worldPosition, capturedWorldPosition, inputTagGameHelper);
                        inputTagGameHelper.elapsedTime      = inputValue + 1f;
                    }

                    if (inputTagGameHelper.optionalPosition.HasValue)
                    {
                        val5 = inputTagGameHelper.optionalPosition.Value;
                    }
                    else if (val6.HasValue)
                    {
                        val5 = val6.Value;
                    }
                }
                else
                {
                    val5 = val6.Value;
                }

                flag = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(val5)) < 1.6f * elapsedTime17;
            }
            else if (items.Count > 1 && inputTagGameHelper.elapsedTime23 != 0f)
            {
                float num2 = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(inputPosition));
                if (num2 > 3f * elapsedTime17)
                {
                    Vector3 val7 = Vector3.Cross(Vector3.up, GetY(inputPosition - inputTagGameHelper.worldPosition));
                    val5 = val4 + val7 * inputTagGameHelper.elapsedTime23 * Mathf.Min(4f * elapsedTime17, num2 * 0.35f);
                }
            }

            inputTagGameHelper.worldPosition7 = val5;
            val                               = GetY(val5 - inputTagGameHelper.worldPosition);
            float num3 = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(inputPosition));
            if (!flag2 && selectedIndex2 >= 1 && num3 < 3.5f * elapsedTime17 && inputValue >= inputTagGameHelper.elapsedTime10 && inputTagGameHelper.isEnabled3)
            {
                inputTagGameHelper.elapsedTime9  = inputValue + 0.45f;
                inputTagGameHelper.elapsedTime10 = inputValue + 2.2f;
                inputTagGameHelper.isEnabled5    = true;
            }
        }

        val.y = 0f;
        Vector3 val8 = val.sqrMagnitude > 0.0001f ? val.normalized : Vector3.zero;
        inputTagGameHelper.worldPosition3 = flag ? val8 : ComputeTagGameValue3(inputTagGameHelper.worldPosition, val8);
    }

    private Vector3? ComputeTagGameValue2(TagGameHelper inputTagGameHelper)
    {
        if (items2.Count < 2)
        {
            return null;
        }

        float num  = inputTagGameHelper.worldPosition.y - Mathf.Min(inputTagGameHelper.elapsedTime21, 1.5f) * elapsedTime17;
        int   num2 = -1;
        int   num3 = items2.Count - 1;
        while (num3 >= 0 && num2 < 0)
        {
            if (!float.IsNaN(items2[num3].Ground) && Mathf.Abs(items2[num3].Ground - num) < 0.8f * elapsedTime17)
            {
                num2 = num3;
            }

            num3--;
        }

        if (num2 >= 0)
        {
            if (Vector3.Distance(CreateVector3(CreateVector32(num2)), CreateVector3(inputTagGameHelper.worldPosition)) <= 3f * elapsedTime17)
            {
                for (int i = num2 + 1; i < items2.Count; i++)
                {
                    if (!float.IsNaN(items2[i].Ground) && !(Vector3.Distance(CreateVector32(i), inputTagGameHelper.worldPosition) <= 1.2f * elapsedTime17))
                    {
                        return CreateVector32(i);
                    }
                }

                return null;
            }

            return CreateVector32(num2);
        }

        return null;
    }

    private Vector3? AddResult(Vector3 inputPosition, Vector3 inputPosition2, TagGameHelper inputTagGameHelper = null)
    {
        int      num                 = SelectedIndex;
        float    capturedElapsedTime = 0.25f * elapsedTime17;
        float    num2                = Mathf.Min(ComputeTagGameValue(inputPosition2), inputPosition2.y - 1.1f * elapsedTime17);
        Vector3? result              = null;
        float    num3                = float.PositiveInfinity;
        List<Vector3> list = new()
                { inputPosition, };

        RaycastHit capturedRaycastHit = default;
        for (int i = 0; i < 8; i++)
        {
            Vector3 val = new Vector3(inputPosition2.x, inputPosition.y, inputPosition2.z) + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 3.5f * elapsedTime17;
            if (!GetCheckSphere(val, capturedElapsedTime, num, (QueryTriggerInteraction)1) && GetRaycast(val, Vector3.down, ref capturedRaycastHit, 2.5f * elapsedTime17, num, (QueryTriggerInteraction)1))
            {
                list.Add(new Vector3(val.x, capturedRaycastHit.point.y + 0.55f * elapsedTime17, val.z));
            }
        }

        RaycastHit capturedRaycastHit2 = default;
        RaycastHit capturedRaycastHit3 = default;
        RaycastHit capturedRaycastHit4 = default;
        RaycastHit capturedRaycastHit5 = default;
        foreach (Vector3 item in list)
        {
            float num4 = Mathf.Max(0.5f * elapsedTime17, inputPosition2.y - item.y - 0.4f * elapsedTime17);
            for (int j = 0; j < 24; j++)
            {
                Vector3 capturedWorldPosition = Quaternion.Euler(0f, j * 15f, 0f) * Vector3.forward;
                if (!GetSphereCast(item, capturedElapsedTime, capturedWorldPosition, ref capturedRaycastHit2, 12f * elapsedTime17, num, (QueryTriggerInteraction)1) || Mathf.Abs(capturedRaycastHit2.normal.y) > 0.5f)
                {
                    continue;
                }

                Vector3 val2 = GetY(capturedRaycastHit2.normal);
                Vector3 val3 = new Vector3(capturedRaycastHit2.point.x, item.y, capturedRaycastHit2.point.z) + val2 * 0.35f * elapsedTime17;
                if (CheckTagGameState(val3))
                {
                    continue;
                }

                bool  flag;
                float num5  = (flag = Vector3.Distance(CreateVector3(capturedRaycastHit2.point), CreateVector3(inputPosition2)) < 3f * elapsedTime17 && num2 - item.y > 0.8f * elapsedTime17) ? num2 - 0.3f * elapsedTime17 - item.y : num4;
                bool  flag2 = num5 > 0.3f * elapsedTime17;
                for (float num6 = 1f * elapsedTime17; num6 <= num5 + 0.01f & flag2; num6 += 1f * elapsedTime17)
                {
                    flag2 = GetSphereCast(capturedRaycastHit2.point + val2 * 0.6f * elapsedTime17 + Vector3.up * Mathf.Min(num6, num5), capturedElapsedTime, -val2, ref capturedRaycastHit3, 1.4f * elapsedTime17, num, (QueryTriggerInteraction)1) && Mathf.Abs(capturedRaycastHit3.normal.y) < 0.6f;
                }

                if (!flag2)
                {
                    continue;
                }

                if (flag)
                {
                    if (GetSphereCast(capturedRaycastHit2.point + val2 * 0.6f * elapsedTime17, capturedElapsedTime, Vector3.up, ref capturedRaycastHit4, num5, num, (QueryTriggerInteraction)1) && capturedRaycastHit4.distance < num5 - 0.6f * elapsedTime17)
                    {
                        continue;
                    }
                }
                else if (GetSphereCast(capturedRaycastHit2.point + val2 * 0.6f * elapsedTime17, capturedElapsedTime, Vector3.up, ref capturedRaycastHit5, num4, num, (QueryTriggerInteraction)1) || GetLinecast(capturedRaycastHit2.point + val2 * 0.6f * elapsedTime17 + Vector3.up * num4, inputPosition2, num, (QueryTriggerInteraction)1))
                {
                    continue;
                }

                float num7 = Vector3.Distance(inputPosition, val3) + 1.5f * Vector3.Distance(CreateVector3(capturedRaycastHit2.point), CreateVector3(inputPosition2));
                if (inputTagGameHelper != null)
                {
                    foreach (TagGameHelper item2 in items)
                    {
                        if (item2 != inputTagGameHelper && item2.optionalPosition.HasValue && Vector3.Distance(CreateVector3(item2.optionalPosition.Value), CreateVector3(val3)) < 2f * elapsedTime17)
                        {
                            num7 += 6f * elapsedTime17;
                        }
                    }
                }

                if (num7 < num3)
                {
                    num3   = num7;
                    result = val3;
                }
            }
        }

        return result;
    }

    private Vector3 ComputeTagGameValue3(Vector3 inputPosition, Vector3 inputPosition2)
    {
        if (inputPosition2 == Vector3.zero)
        {
            return Vector3.zero;
        }

        int        capturedSelectedIndex = SelectedIndex;
        float      num                   = 1.5f * elapsedTime17;
        float      capturedElapsedTime   = 0.3f * elapsedTime17;
        RaycastHit capturedRaycastHit    = default;
        if (GetSphereCast(inputPosition, capturedElapsedTime, inputPosition2, ref capturedRaycastHit, num, capturedSelectedIndex, (QueryTriggerInteraction)1) && capturedRaycastHit.normal.y <= 0.45f)
        {
            Vector3    result              = Vector3.zero;
            float      num2                = float.NegativeInfinity;
            float      num3                = Mathf.Atan2(inputPosition2.x, inputPosition2.z) * 57.29578f;
            RaycastHit capturedRaycastHit2 = default;
            for (int i = 0; i < 16; i++)
            {
                Vector3 val  = Quaternion.Euler(0f, num3 + i * 22.5f, 0f) * Vector3.forward;
                float   num4 = GetSphereCast(inputPosition, capturedElapsedTime, val, ref capturedRaycastHit2, num, capturedSelectedIndex, (QueryTriggerInteraction)1) && capturedRaycastHit2.normal.y <= 0.45f ? capturedRaycastHit2.distance : num;
                if (!(num4 < 0.4f * elapsedTime17))
                {
                    float num5 = Vector3.Dot(val, inputPosition2) + 0.6f * num4 / num;
                    if (num5 > num2)
                    {
                        num2   = num5;
                        result = val;
                    }
                }
            }

            return result;
        }

        return inputPosition2;
    }

    private void MoveTowardsState(TagGameHelper inputTagGameHelper, float inputValue, float inputValue2, Vector3 inputPosition)
    {
        int   num   = SelectedIndex;
        float num2  = 0.3f  * elapsedTime17;
        float num3  = 0.55f * elapsedTime17;
        float num4  = 9.81f * elapsedTime17;
        bool  flag  = Role       == 0;
        bool  flag2 = SpeedScale <= 0f;
        if (!inputTagGameHelper.isEnabled && GetCheckSphere(inputTagGameHelper.worldPosition, num2 * 0.8f, num, (QueryTriggerInteraction)1))
        {
            Vector3? val = null;
            for (float num5 = 0.25f; !(num5 > 1.25f); num5 += 0.25f)
            {
                if (val.HasValue)
                {
                    break;
                }

                for (int i = 0; i < 10; i++)
                {
                    if (val.HasValue)
                    {
                        break;
                    }

                    Vector3 val2 = i switch
                                   {
                                           9     => Vector3.up                        * num5 * 1.6f,
                                           8     => Vector3.up                        * num5,
                                           var _ => Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * num5,
                                   };

                    if (!GetCheckSphere(inputTagGameHelper.worldPosition + val2 * elapsedTime17, num2 * 0.8f, num, (QueryTriggerInteraction)1))
                    {
                        val = inputTagGameHelper.worldPosition + val2 * elapsedTime17;
                    }
                }
            }

            if (val.HasValue)
            {
                if (val.Value.y > inputTagGameHelper.worldPosition.y + 0.1f * elapsedTime17)
                {
                    inputTagGameHelper.displayText = "pushed up out of something";
                }

                inputTagGameHelper.worldPosition = val.Value;
            }
        }

        Vector3 field = inputTagGameHelper.worldPosition;
        if (inputTagGameHelper.isEnabled3 || inputTagGameHelper.isEnabled4 || inputTagGameHelper.isEnabled)
        {
            inputTagGameHelper.elapsedTime30 = inputTagGameHelper.worldPosition.y;
        }

        Vector3 val4;
        float   num7;
        float   num8;
        bool    flag4;
        float   num11;
        float   num12;
        float   num10;
        if (!inputTagGameHelper.isEnabled)
        {
            float   num6 = elapsedTime14                     * SpeedScale * (inputValue < inputTagGameHelper.elapsedTime9 ? 1.6f : 1f);
            Vector3 val3 = inputTagGameHelper.worldPosition3 * num6;
            val4 = new Vector3(inputTagGameHelper.worldPosition2.x, 0f, inputTagGameHelper.worldPosition2.z);
            num7 = inputPosition.y - inputTagGameHelper.worldPosition.y;
            num8 = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(inputPosition));
            float      num9               = 99f;
            bool       flag3              = false;
            RaycastHit capturedRaycastHit = default;
            if (GetRaycast(inputTagGameHelper.worldPosition, Vector3.down, ref capturedRaycastHit, 8f * elapsedTime17, num, (QueryTriggerInteraction)1))
            {
                num9  = capturedRaycastHit.distance;
                flag3 = capturedRaycastHit.normal.y > 0.45f;
            }

            RaycastHit capturedRaycastHit2 = default;
            if (GetSphereCast(inputTagGameHelper.worldPosition, num2 * 0.6f, Vector3.down, ref capturedRaycastHit2, 8f * elapsedTime17, num, (QueryTriggerInteraction)1) && capturedRaycastHit2.distance + num2 * 0.6f < num9)
            {
                num9  = capturedRaycastHit2.distance + num2 * 0.6f;
                flag3 = capturedRaycastHit2.normal.y > 0.45f;
            }

            RaycastHit capturedRaycastHit3 = default;
            if (GetSphereCast(inputTagGameHelper.worldPosition + Vector3.up * 0.1f * elapsedTime17, num2 * 0.95f, Vector3.down, ref capturedRaycastHit3, 1f * elapsedTime17, num, (QueryTriggerInteraction)1) && capturedRaycastHit3.normal.y > 0.45f && capturedRaycastHit3.distance - 0.1f * elapsedTime17 + num2 * 0.95f < num9)
            {
                num9  = capturedRaycastHit3.distance - 0.1f * elapsedTime17 + num2 * 0.95f;
                flag3 = true;
            }

            flag4                            = num9 < 98f;
            inputTagGameHelper.elapsedTime21 = Mathf.Min(num9 / elapsedTime17, 3f);
            bool flag5 = flag3 && !inputTagGameHelper.isEnabled4 && (inputTagGameHelper.isEnabled3 ? inputTagGameHelper.worldPosition2.y <= 1.5f * elapsedTime17 : inputTagGameHelper.worldPosition2.y <= 0.5f * elapsedTime17) && num9 <= num3 + (inputTagGameHelper.isEnabled3 ? 0.45f : 0.1f) * elapsedTime17;
            if (!inputTagGameHelper.isEnabled4)
            {
                if (flag5)
                {
                    if (!inputTagGameHelper.isEnabled3)
                    {
                        inputTagGameHelper.elapsedTime16 = inputValue;
                    }

                    inputTagGameHelper.isEnabled3      = true;
                    inputTagGameHelper.elapsedTime22   = -1f;
                    val4                               = inputTagGameHelper.worldPosition2 = Vector3.MoveTowards(val4, val3, 18f * elapsedTime17 * inputValue2);
                    inputTagGameHelper.worldPosition.y = Mathf.MoveTowards(inputTagGameHelper.worldPosition.y, inputTagGameHelper.worldPosition.y - num9 + num3, 6f * elapsedTime17 * inputValue2);
                    if (!flag2 && inputValue >= inputTagGameHelper.elapsedTime17)
                    {
                        num10 = 0f;
                        num11 = inputTagGameHelper.worldPosition7.y - inputTagGameHelper.worldPosition.y;
                        num12 = Vector3.Distance(CreateVector3(inputTagGameHelper.worldPosition), CreateVector3(inputTagGameHelper.worldPosition7));
                        RaycastHit capturedRaycastHit4 = default;
                        if (inputTagGameHelper.worldPosition3 != Vector3.zero && GetSphereCast(inputTagGameHelper.worldPosition, num2 * 0.8f, inputTagGameHelper.worldPosition3, ref capturedRaycastHit4, 0.9f * elapsedTime17, num, (QueryTriggerInteraction)1) && Mathf.Abs(capturedRaycastHit4.normal.y) < 0.4f)
                        {
                            bool num13;
                            if (!flag)
                            {
                                if (selectedIndex2 < 3)
                                {
                                    goto IL_0656;
                                }

                                num13 = Vector3.Distance(inputTagGameHelper.worldPosition, inputPosition) < 3f * elapsedTime17;
                            }
                            else
                            {
                                num13 = inputTagGameHelper.elapsedTime3 > inputValue;
                            }

                            if (num13)
                            {
                                inputTagGameHelper.isEnabled4     = true;
                                inputTagGameHelper.isEnabled3     = false;
                                inputTagGameHelper.elapsedTime19  = inputValue;
                                inputTagGameHelper.elapsedTime24  = inputValue + 0.8f;
                                inputTagGameHelper.elapsedTime25  = inputTagGameHelper.worldPosition.y;
                                inputTagGameHelper.worldPosition6 = GetY(capturedRaycastHit4.normal);
                                inputTagGameHelper.elapsedTime20  = flag ? inputPosition.y - 0.2f * elapsedTime17 : inputTagGameHelper.worldPosition.y + 3f * elapsedTime17;
                                inputTagGameHelper.elapsedTime17  = inputValue + 1f;
                            }
                        }

                        goto IL_0656;
                    }
                }
                else
                {
                    if (flag && !flag2 && inputTagGameHelper.elapsedTime3 > inputValue && inputTagGameHelper.worldPosition2.y < 1f * elapsedTime17 && inputTagGameHelper.worldPosition2.y > -3f * elapsedTime17 && Clamp01Result(inputTagGameHelper, inputPosition, inputValue))
                    {
                        return;
                    }

                    if (inputTagGameHelper.isEnabled3 && inputTagGameHelper.elapsedTime15 < inputValue - 0.05f)
                    {
                        inputTagGameHelper.displayText = "ran off an edge";
                    }

                    if (inputTagGameHelper.isEnabled3 || inputTagGameHelper.elapsedTime22 < 0f)
                    {
                        inputTagGameHelper.elapsedTime30 = inputTagGameHelper.worldPosition.y;
                    }

                    if (inputTagGameHelper.isEnabled3 && inputTagGameHelper.elapsedTime22 < 0f)
                    {
                        inputTagGameHelper.elapsedTime22 = inputValue;
                    }

                    inputTagGameHelper.isEnabled3 = false;
                    if (inputTagGameHelper.elapsedTime22 < 0f)
                    {
                        inputTagGameHelper.elapsedTime22 = inputValue;
                    }

                    inputTagGameHelper.worldPosition2.y = Mathf.Max(inputTagGameHelper.worldPosition2.y - num4 * inputValue2, -25f * elapsedTime17);
                    val4                                = Vector3.MoveTowards(val4, val3, 5f                                       * elapsedTime17 * inputValue2);
                    inputTagGameHelper.worldPosition2   = new Vector3(val4.x, inputTagGameHelper.worldPosition2.y, val4.z);
                }
            }
            else
            {
                RaycastHit capturedRaycastHit5 = default;
                bool       flag6               = GetSphereCast(inputTagGameHelper.worldPosition, num2 * 0.8f, -inputTagGameHelper.worldPosition6, ref capturedRaycastHit5, 1f * elapsedTime17, num, (QueryTriggerInteraction)1) && Mathf.Abs(capturedRaycastHit5.normal.y) < 0.5f;
                bool       flag7               = flag                                                                                                                                                                           && !GetLinecast(inputTagGameHelper.worldPosition, inputPosition, num, (QueryTriggerInteraction)1);
                if (flag)
                {
                    inputTagGameHelper.elapsedTime20 = Mathf.Max(inputTagGameHelper.elapsedTime20, inputPosition.y - 0.4f * elapsedTime17);
                }

                bool flag8 = inputTagGameHelper.worldPosition.y >= inputTagGameHelper.elapsedTime20;
                if ((flag & flag8 && !flag7) & flag6 && inputTagGameHelper.worldPosition.y < inputPosition.y + 2.5f * elapsedTime17)
                {
                    flag8                            = false;
                    inputTagGameHelper.elapsedTime20 = inputTagGameHelper.worldPosition.y + 0.6f * elapsedTime17;
                }

                bool flag9 = false;
                if (inputValue >= inputTagGameHelper.elapsedTime24)
                {
                    flag9                            = inputTagGameHelper.worldPosition.y - inputTagGameHelper.elapsedTime25 < 0.15f * elapsedTime17;
                    inputTagGameHelper.elapsedTime24 = inputValue + 0.6f;
                    inputTagGameHelper.elapsedTime25 = inputTagGameHelper.worldPosition.y;
                }

                if (flag && !flag2 && (flag9 || !flag6) && !flag7 && Clamp01Result(inputTagGameHelper, inputPosition, inputValue))
                {
                    return;
                }

                if (!((!flag6 | flag8 | flag9 || inputValue - inputTagGameHelper.elapsedTime19 > 8f) | flag2))
                {
                    inputTagGameHelper.worldPosition6 = GetY(capturedRaycastHit5.normal);
                    inputTagGameHelper.worldPosition2 = Vector3.up * floatArray5[selectedIndex2] * elapsedTime17 - inputTagGameHelper.worldPosition6 * 0.4f * elapsedTime17;
                }
                else
                {
                    inputTagGameHelper.isEnabled4    = false;
                    inputTagGameHelper.elapsedTime15 = inputValue;
                    if (flag && !flag7 && inputTagGameHelper.worldPosition.y < inputPosition.y - 1.2f * elapsedTime17)
                    {
                        items3.Add(inputTagGameHelper.worldPosition);
                        inputTagGameHelper.optionalPosition = null;
                        inputTagGameHelper.elapsedTime      = 0f;
                    }

                    if (!flag2)
                    {
                        if (flag & flag7 && Vector3.Distance(inputTagGameHelper.worldPosition, inputPosition) < 9f * elapsedTime17)
                        {
                            Vector3 val5  = inputPosition - Vector3.up * 0.3f * elapsedTime17 - inputTagGameHelper.worldPosition;
                            Vector3 val6  = CreateVector3(val5);
                            float   num14 = Mathf.Clamp(val6.magnitude / (6f * elapsedTime17), 0.35f, 0.9f);
                            inputTagGameHelper.worldPosition2 = Vector3.ClampMagnitude(val5 / num14 + Vector3.up * 0.5f * num4 * num14, 11f * elapsedTime17);
                            inputTagGameHelper.displayText    = "leap from a climb";
                        }
                        else
                        {
                            Vector3 capturedWorldPosition;
                            if (flag6)
                            {
                                capturedWorldPosition = flag ? GetY(inputPosition - inputTagGameHelper.worldPosition) : inputTagGameHelper.worldPosition6;
                            }
                            else
                            {
                                capturedWorldPosition = -inputTagGameHelper.worldPosition6;
                            }

                            inputTagGameHelper.worldPosition2 = GetY(capturedWorldPosition) * 2.5f * elapsedTime17 + Vector3.up * 3.2f * elapsedTime17;
                            inputTagGameHelper.displayText    = !flag6 ? "over the top of a climb" : "off a climb";
                        }
                    }
                    else
                    {
                        inputTagGameHelper.worldPosition2 = Vector3.zero;
                    }
                }
            }

            goto IL_0e41;
        }

        float   num15 = 0.45f + Mathf.Max(0f, (inputTagGameHelper.worldPosition10.y - inputTagGameHelper.worldPosition9.y) / elapsedTime17 - 1.5f) / 7f;
        float   num16 = Mathf.Clamp01((inputValue                                                                                          - inputTagGameHelper.elapsedTime29) / num15);
        float   num17 = Mathf.Clamp01(num16                                                                                                                                    * 1.6f);
        float   num18 = Mathf.Clamp01((num16 - 0.35f)                                                                                                                          / 0.65f);
        Vector3 val7  = new(Mathf.Lerp(inputTagGameHelper.worldPosition9.x, inputTagGameHelper.worldPosition10.x, num18), Mathf.Lerp(inputTagGameHelper.worldPosition9.y, inputTagGameHelper.worldPosition10.y + 0.25f * elapsedTime17, num17), Mathf.Lerp(inputTagGameHelper.worldPosition9.z, inputTagGameHelper.worldPosition10.z, num18));
        if (num16 >= 1f)
        {
            val7                             = inputTagGameHelper.worldPosition10;
            inputTagGameHelper.isEnabled     = false;
            inputTagGameHelper.isEnabled3    = true;
            inputTagGameHelper.elapsedTime16 = inputValue;
            inputTagGameHelper.elapsedTime3  = 0f;
        }

        inputTagGameHelper.worldPosition2 = (val7 - inputTagGameHelper.worldPosition) / Mathf.Max(inputValue2, 0.001f);
        inputTagGameHelper.worldPosition  = val7;
        Vector3    val8 = CreateVector3(inputPosition - inputTagGameHelper.worldPosition);
        Quaternion val9;
        if (val8.sqrMagnitude > 0.01f)
        {
            float field2 = inputTagGameHelper.elapsedTime4;
            val9                            = Quaternion.LookRotation(val8);
            inputTagGameHelper.elapsedTime4 = Mathf.MoveTowardsAngle(field2, val9.eulerAngles.y, 400f * inputValue2);
        }

        inputTagGameHelper.elapsedTime6 =  Mathf.DeltaAngle(inputTagGameHelper.elapsedTime5, inputTagGameHelper.elapsedTime4) / Mathf.Max(inputValue2, 0.001f);
        inputTagGameHelper.elapsedTime5 =  inputTagGameHelper.elapsedTime4;
        inputTagGameHelper.elapsedTime8 += inputValue2;

        return;
        IL_0e41:
        Vector3    val10               = inputTagGameHelper.worldPosition2 * inputValue2;
        float      magnitude           = val10.magnitude;
        RaycastHit capturedRaycastHit6 = default;
        if (magnitude > 1E-05f)
        {
            RaycastHit capturedRaycastHit7 = default;
            if (GetSphereCast(inputTagGameHelper.worldPosition, num2, val10 / magnitude, ref capturedRaycastHit7, magnitude + 0.02f, num, (QueryTriggerInteraction)1))
            {
                if (capturedRaycastHit7.normal.y > 0.45f && inputTagGameHelper.worldPosition2.y < 0f)
                {
                    inputTagGameHelper.worldPosition2.y = 0f;
                }

                val10                             = Vector3.ProjectOnPlane(val10,                             capturedRaycastHit7.normal);
                inputTagGameHelper.worldPosition2 = Vector3.ProjectOnPlane(inputTagGameHelper.worldPosition2, capturedRaycastHit7.normal);
                magnitude                         = val10.magnitude;
                if (magnitude > 1E-05f && GetSphereCast(inputTagGameHelper.worldPosition, num2, val10 / magnitude, ref capturedRaycastHit6, magnitude + 0.02f, num, (QueryTriggerInteraction)1))
                {
                    val10 = Vector3.zero;
                }
            }

            inputTagGameHelper.worldPosition += val10;
        }

        if (inputTagGameHelper.isEnabled3 && inputTagGameHelper.worldPosition2.y > 0f)
        {
            inputTagGameHelper.worldPosition2.y = 0f;
        }

        RaycastHit capturedRaycastHit8 = default;
        if (GetRaycast(inputTagGameHelper.worldPosition + Vector3.up * 0.2f * elapsedTime17, Vector3.down, ref capturedRaycastHit8, num3 + 0.2f * elapsedTime17, num, (QueryTriggerInteraction)1) && capturedRaycastHit8.normal.y > 0.45f)
        {
            float num19 = capturedRaycastHit8.point.y + num3 * 0.75f;
            if (inputTagGameHelper.worldPosition.y < num19 && !GetSphereCast(inputTagGameHelper.worldPosition, num2 * 0.8f, Vector3.up, ref capturedRaycastHit6, num19 - inputTagGameHelper.worldPosition.y, num, (QueryTriggerInteraction)1))
            {
                inputTagGameHelper.worldPosition.y = num19;
                if (inputTagGameHelper.worldPosition2.y < 0f)
                {
                    inputTagGameHelper.worldPosition2.y = 0f;
                }
            }
        }

        if (GetCheckSphere(inputTagGameHelper.worldPosition, num2 * 0.8f, num, (QueryTriggerInteraction)1))
        {
            inputTagGameHelper.worldPosition  = field;
            inputTagGameHelper.worldPosition2 = new Vector3(0f, Mathf.Min(0f, inputTagGameHelper.worldPosition2.y), 0f);
        }

        if (!flag4 && inputTagGameHelper.elapsedTime22 >= 0f && inputValue - inputTagGameHelper.elapsedTime22 > 3f)
        {
            List<Vector3> list = TargetPlaces.Around(worldPosition, 1, 8f, num2, elapsedTime17, random, null, 2f);
            inputTagGameHelper.worldPosition  = list.Count > 0 ? list[0] : worldPosition;
            inputTagGameHelper.worldPosition2 = Vector3.zero;
            inputTagGameHelper.elapsedTime22  = -1f;
        }

        Vector3 val11;
        if (inputTagGameHelper.isEnabled4)
        {
            val11 = -inputTagGameHelper.worldPosition6;
        }
        else
        {
            val11 = flag && Vector3.Distance(inputTagGameHelper.worldPosition, inputPosition) < 3f * elapsedTime17 ? inputPosition - inputTagGameHelper.worldPosition : new Vector3(inputTagGameHelper.worldPosition2.x, 0f, inputTagGameHelper.worldPosition2.z);
        }

        val11.y = 0f;
        if (val11.sqrMagnitude > 0.01f * elapsedTime17 * elapsedTime17)
        {
            float field3 = inputTagGameHelper.elapsedTime4;
            val9                            = Quaternion.LookRotation(val11);
            inputTagGameHelper.elapsedTime4 = Mathf.MoveTowardsAngle(field3, val9.eulerAngles.y, 400f * inputValue2);
        }

        inputTagGameHelper.elapsedTime6 = Mathf.DeltaAngle(inputTagGameHelper.elapsedTime5, inputTagGameHelper.elapsedTime4) / Mathf.Max(inputValue2, 0.001f);
        inputTagGameHelper.elapsedTime5 = inputTagGameHelper.elapsedTime4;
        float num20 = botMoves != null && botMoves.Speed > 0.2f ? botMoves.Speed * elapsedTime17 : 2f * elapsedTime17;
        inputTagGameHelper.elapsedTime8 += inputValue2 * Mathf.Clamp(inputTagGameHelper.worldPosition2.magnitude / num20, 0.3f, 2f);

        return;
        IL_0656:
        if (!inputTagGameHelper.isEnabled4)
        {
            float num21 = 0.5f;
            if (flag && num11 > 0.9f * elapsedTime17 && num12 < 3f * elapsedTime17 && inputTagGameHelper.elapsedTime3 > inputValue)
            {
                float num22 = Mathf.Min(Mathf.Sqrt(19.62f                * (num11 / elapsedTime17 + 0.3f)), floatArray6[selectedIndex2]);
                float num23 = Mathf.Clamp(num12 / elapsedTime17 / (num22 / 9.81f * 1.6f), 0f, 6f);
                inputTagGameHelper.worldPosition2 = GetY(inputTagGameHelper.worldPosition7 - inputTagGameHelper.worldPosition) * num23 * elapsedTime17 + Vector3.up * num22 * elapsedTime17;
                inputTagGameHelper.isEnabled3     = false;
                inputTagGameHelper.elapsedTime15  = inputValue;
                inputTagGameHelper.elapsedTime17  = inputValue + 0.6f;
                inputTagGameHelper.displayText    = "jump up your way";
            }
            else if (flag && num7 > 1.3f * elapsedTime17 && num8 < 1.8f * elapsedTime17 && num7 < (1.3f + floatArray3[selectedIndex2] * floatArray3[selectedIndex2] / 19.62f + 0.3f) * elapsedTime17)
            {
                num10                          = Mathf.Sqrt(19.62f * (num7 / elapsedTime17 - 1.3f + 0.4f));
                num21                          = 1f;
                inputTagGameHelper.displayText = "leap up to tag";
            }
            else if (inputTagGameHelper.isEnabled5)
            {
                num10                          = selectedIndex2 >= 2 || inputValue < inputTagGameHelper.elapsedTime14 ? 1.8f : 0f;
                inputTagGameHelper.displayText = inputValue < inputTagGameHelper.elapsedTime14 ? "getting unstuck" : "lunge";
            }
            else if (!CheckTagGameState5(inputTagGameHelper, num))
            {
                if (floatArray4[selectedIndex2] > 0f && val4.magnitude > 3f * elapsedTime17 && inputValue >= inputTagGameHelper.elapsedTime18)
                {
                    num10                            = floatArray4[selectedIndex2];
                    inputTagGameHelper.elapsedTime18 = inputValue + Mathf.Lerp(1.8f, 3f, (float)GetNextDouble(random)) - 0.2f * selectedIndex2;
                    inputTagGameHelper.displayText   = "bound";
                }
            }
            else
            {
                num10                          = 3.6f;
                inputTagGameHelper.displayText = "over a step";
            }

            num10 = Mathf.Min(num10, floatArray3[selectedIndex2]);
            if (num10 > 0f)
            {
                inputTagGameHelper.worldPosition2.y = num10 * elapsedTime17;
                inputTagGameHelper.isEnabled3       = false;
                inputTagGameHelper.elapsedTime15    = inputValue;
                inputTagGameHelper.elapsedTime17    = inputValue + num21;
            }

            inputTagGameHelper.isEnabled5 = false;
        }

        goto IL_0e41;
    }

    private bool CheckTagGameState5(TagGameHelper inputTagGameHelper, int inputIndex)
    {
        if (inputTagGameHelper.worldPosition3 == Vector3.zero)
        {
            return false;
        }

        float      num                    = 0.3f * elapsedTime17 * 0.7f;
        float      capturedElapsedTime    = 0.7f * elapsedTime17;
        Vector3    capturedWorldPosition  = inputTagGameHelper.worldPosition - Vector3.up * 0.3f * elapsedTime17;
        Vector3    capturedWorldPosition2 = inputTagGameHelper.worldPosition + Vector3.up * 0.8f * elapsedTime17;
        RaycastHit capturedRaycastHit     = default;
        RaycastHit capturedRaycastHit2    = default;
        if (GetSphereCast(capturedWorldPosition, num, inputTagGameHelper.worldPosition3, ref capturedRaycastHit, capturedElapsedTime, inputIndex, (QueryTriggerInteraction)1) && !(capturedRaycastHit.normal.y >= 0.5f) && !GetSphereCast(capturedWorldPosition2, num, inputTagGameHelper.worldPosition3, ref capturedRaycastHit2, capturedElapsedTime, inputIndex, (QueryTriggerInteraction)1))
        {
            RaycastHit capturedRaycastHit3 = default;
            if (GetRaycast(inputTagGameHelper.worldPosition + inputTagGameHelper.worldPosition3 * (capturedRaycastHit.distance + num + 0.3f * elapsedTime17) + Vector3.up * 1f * elapsedTime17, Vector3.down, ref capturedRaycastHit3, 2.5f * elapsedTime17, inputIndex, (QueryTriggerInteraction)1) && capturedRaycastHit3.normal.y >= 0.7f)
            {
                float num2 = capturedRaycastHit3.point.y - (inputTagGameHelper.worldPosition.y - 0.55f * elapsedTime17);
                float num3 = floatArray3[selectedIndex2]                                               * floatArray3[selectedIndex2] / 19.62f * elapsedTime17 + 0.15f * elapsedTime17;
                if (num2 <= 0.15f * elapsedTime17)
                {
                    return false;
                }

                return num2 < num3;
            }

            return false;
        }

        return false;
    }

    private void UpdateTagGameState3()
    {
        float num = 0.9f * elapsedTime17;
        for (int i = 0; i < items.Count; i++)
        {
            for (int j = i + 1; j < items.Count; j++)
            {
                if (!items[i].isEnabled2 && !items[j].isEnabled2)
                {
                    Vector3 val       = CreateVector3(items[j].worldPosition - items[i].worldPosition);
                    float   magnitude = val.magnitude;
                    if (!(magnitude >= num) && !(magnitude < 0.0001f))
                    {
                        Vector3 val2 = val / magnitude * (num - magnitude) * 0.25f;
                        UpdateTagGameState4(items[i], -val2);
                        UpdateTagGameState4(items[j], val2);
                    }
                }
            }
        }
    }

    private void UpdateTagGameState4(TagGameHelper inputTagGameHelper, Vector3 inputPosition)
    {
        float      magnitude          = inputPosition.magnitude;
        RaycastHit capturedRaycastHit = default;
        if (!(magnitude < 1E-05f) && !GetSphereCast(inputTagGameHelper.worldPosition, 0.3f * elapsedTime17, inputPosition / magnitude, ref capturedRaycastHit, magnitude + 0.02f, SelectedIndex, (QueryTriggerInteraction)1) && !GetCheckSphere(inputTagGameHelper.worldPosition + inputPosition, 0.3f * elapsedTime17 * 0.8f, SelectedIndex, (QueryTriggerInteraction)1))
        {
            inputTagGameHelper.worldPosition += inputPosition;
        }
    }

    private void ShowPoseState(float inputValue, Vector3 inputPosition)
    {
        if (!Active)
        {
            return;
        }

        bool  flag = Role == 0;
        float dt   = Mathf.Min(GetDeltaTime(), 0.05f);
        foreach (TagGameHelper item in items)
        {
            if (!item.isEnabled2)
            {
                Material skin = flag ? material : material2;
                if (botRig != null && botMoves == null)
                {
                    Quaternion val       = Quaternion.Inverse(Quaternion.Euler(0f, item.elapsedTime4, 0f));
                    Vector3    value     = val * (inputPosition - item.worldPosition) / elapsedTime17;
                    float      magnitude = value.magnitude;
                    BotRig.Input i = new()
                    {
                            Velocity  = val * item.worldPosition2 / elapsedTime17,
                            Ground    = item.isEnabled3 ? 0.55f : item.elapsedTime21,
                            Grounded  = item.isEnabled3,
                            Climbing  = item.isEnabled4,
                            Wall      = val * -item.worldPosition6,
                            SinceJump = inputValue - item.elapsedTime15,
                            SinceLand = inputValue - item.elapsedTime16,
                            Look      = flag || magnitude < 6f ? value : null,
                            Focus     = flag ? magnitude < 6f : magnitude < 3f,
                            Reach     = !flag || State != Phase.Playing || magnitude >= 1.8f ? null : value,
                            TurnRate  = item.elapsedTime6,
                    };

                    botRig.Pose(item.instance, i, dt, vector3Array, quaternionArray, out Vector3 facePos, out Quaternion faceRot);
                    item.botBody.ShowPose(item.worldPosition, item.elapsedTime4, elapsedTime17, vector3Array, quaternionArray, facePos, faceRot, skin);
                }
                else
                {
                    item.botBody.Show(botMoves, item.elapsedTime8, item.worldPosition, item.elapsedTime4, elapsedTime17, skin);
                }
            }
        }
    }

    private void UpdateTagGameState5(float inputValue, float inputValue2)
    {
        Won = true;
        HideState(inputValue, inputValue2);
    }

    private void UpdateTagGameState6(float inputValue, float inputValue2)
    {
        Won = false;
        HideState(inputValue, inputValue2);
    }

    private void HideState(float inputValue, float inputValue2)
    {
        State         = Phase.Done;
        elapsedTime12 = inputValue2;
        Result        = inputValue;
        Nearest       = -1f;
        bool flag = Role == 0;
        foreach (TagGameHelper item in items)
        {
            item.botBody.Hide();
        }

        if (flag)
        {
            trainer.Stats.AddRound(Won);
            if (!Won)
            {
                trainer.Stats.AddTagged();
            }
        }

        if (!isEnabled3)
        {
            float num = targetRecords.Get(displayText);
            NewBest = !SlowMo.Active && (flag ? inputValue > num + 0.001f : Won && (num <= 0f || inputValue < num));
            if (NewBest)
            {
                targetRecords.Set(displayText, inputValue);
            }

            trainer.Stats.EndRun(ResultText, -1f, -1f, NewBest && num > 0f);
            Banner field      = instance;
            string resultText = ResultText;
            string capturedDisplayText;
            if (NewBest)
            {
                capturedDisplayText = "   New best";
            }
            else
            {
                capturedDisplayText = SlowMo.Active ? "   Slow motion" : "";
            }

            field.Show(BuildTagGameText2(resultText, capturedDisplayText), 4f);
            if (!flag || Won)
            {
                PracticeTheme.AddComponent(NewBest ? PracticeTheme.Sfx.Best : PracticeTheme.Sfx.Finish);

                return;
            }

            PracticeTheme.AddComponent(PracticeTheme.Sfx.Nope);
            UpdateTagGameState7(true,  0.9f, 0.25f);
            UpdateTagGameState7(false, 0.9f, 0.25f);
        }
        else
        {
            trainer.Stats.EndRun(ResultText, -1f, -1f, false);
        }
    }

    private static void UpdateTagGameState7(bool inputEnabled, float inputValue, float inputValue2)
    {
        try
        {
            if (AreDifferent(GetInstance2(), null))
            {
                StartVibration(GetInstance2(), inputEnabled, inputValue, inputValue2);
            }
        }
        catch (Exception) { }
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

    private static Vector3 CreateVector3(Vector3 inputPosition) => new(inputPosition.x, 0f, inputPosition.z);

    private string BuildTagGameText()
    {
        string[] array = new string[7];
        array[0] = CurrentSettings.TagRole.Value == 0 ? "chased-" : "chasing-";
        array[1] = "skill";
        array[2] = CurrentSettings.TagSkill.Value.ToString();
        array[3] = "-bots";
        array[4] = CurrentSettings.TagBots.Value.ToString();
        array[5] = "-round";
        array[6] = CurrentSettings.TagRound.Value.ToString();

        return Concat(array);
    }

    public string Describe()
    {
        int    value = CurrentSettings.TagBots.Value;
        string text;
        if (CurrentSettings.TagRole.Value != 0)
        {
            text = value == 1 ? "You chase 1 bot" : BuildTagGameText3("You chase ", value.ToString(), " bots");
        }
        else
        {
            text = value == 1 ? "1 bot chases you" : BuildTagGameText2(value.ToString(), " bots chase you");
        }

        return Concat(new string[5]
        {
                text,
                " · ",
                GetToLowerInvariant(stringArray[Mathf.Clamp(CurrentSettings.TagSkill.Value, 0, 3)]),
                " · ",
                CurrentSettings.TagEndless ? "no end" : BuildTagGameText2(GetReplace(Trainer.Clock(CurrentSettings.TagRoundSeconds), ".00", ""), " round"),
        });
    }

    public bool OnWrist(float now)
    {
        if (!Active)
        {
            if (State != Phase.Done)
            {
                return false;
            }

            return now - elapsedTime12 < 6f;
        }

        return true;
    }

    public string Clock(float now)
    {
        if (Endless)
        {
            if (State != Phase.Playing)
            {
                return Trainer.Clock(0f);
            }

            return Trainer.Clock(now - (Role == 0 ? elapsedTime19 : elapsedTime11));
        }

        if (State != Phase.Done)
        {
            if (State != Phase.Countdown)
            {
                return Trainer.Clock(Mathf.Max(0f, elapsedTime13 - (now - elapsedTime11)));
            }

            return Trainer.Clock(elapsedTime13);
        }

        return Trainer.Clock(Result);
    }

    public (string, Color) Line(float now)
    {
        if (State == Phase.Countdown)
        {
            return (Note ?? (Role == 0 ? "Get ready to run" : "Get ready"), Color.white);
        }

        if (State != Phase.Done)
        {
            string text = Nearest >= 0f ? BuildTagGameText2(Nearest.ToString(Nearest < 10f ? "0.0" : "0"), " m") : "—";
            if (!Endless)
            {
                if (Role != 0)
                {
                    return (Concat(new string[5]
                               {
                                       TaggedCount.ToString(),
                                       " of ",
                                       Count.ToString(),
                                       " tagged · nearest ",
                                       text,
                               }), Color.white);
                }

                return (BuildTagGameText2("Nearest bot ", text), !(Nearest >= 0f) || Nearest >= 2.5f * elapsedTime17 ? Color.white : PracticeTheme.themeColor4);
            }

            if (Role != 0)
            {
                return (BuildTagGameText4("Caught ", TaggedCount.ToString(), " · nearest ", text), Color.white);
            }

            return (BuildTagGameText4("Tagged ", TimesTagged.ToString(), " · nearest ", text), !(Nearest >= 0f) || Nearest >= 2.5f * elapsedTime17 ? Color.white : PracticeTheme.themeColor4);
        }

        if (!NewBest)
        {
            string item = !Won ? Role == 0 ? "Tagged" : "Time's up" : Role == 0 ? "You got away" : "All tagged";

            return (item, Won ? PracticeTheme.themeColor3 : PracticeTheme.themeColor4);
        }

        return ("New best", PracticeTheme.themeColor3);
    }

    public void HideBanner() => instance.Hide();

    public List<(float Height, bool Grounded, bool Climbing)> BotStates()
    {
        List<(float, bool, bool)> list = new();
        foreach (TagGameHelper item in items)
        {
            if (!item.isEnabled2)
            {
                list.Add((item.elapsedTime21 * elapsedTime17, item.isEnabled3, item.isEnabled4 || item.isEnabled));
            }
        }

        return list;
    }

    public List<(string Why, bool Falling, float Rise)> BotWhy()
    {
        List<(string, bool, float)> list = new();
        foreach (TagGameHelper item in items)
        {
            if (!item.isEnabled2)
            {
                list.Add((item.displayText, item.worldPosition2.y < -0.5f * elapsedTime17, (item.worldPosition.y - item.elapsedTime30) / elapsedTime17));
            }
        }

        return list;
    }

    public void SendAllBack(Vector3 you, Vector3 avoid)
    {
        foreach (TagGameHelper item in items)
        {
            UpdateTagGameState2(item, you, avoid);
        }
    }

    public string Explain(Vector3 you)
    {
        if (items.Count == 0)
        {
            return "no bot";
        }

        TagGameHelper @class = items[0];
        float         num    = GetTime();
        string[] array = new string[16]
        {
                "at ",
                @class.worldPosition.ToString("F1"),
                " (",
                (you.y - @class.worldPosition.y).ToString("0.0"),
                " m below you, ",
                Vector3.Distance(CreateVector3(@class.worldPosition), CreateVector3(you)).ToString("0.0"),
                " m across), ",
                @class.isEnabled ? "pulling up" : @class.isEnabled4 ? BuildTagGameText2("climbing to ", @class.elapsedTime20.ToString("0.0")) : @class.isEnabled3 ? "on the ground" : BuildTagGameText3("in the air (", @class.displayText, ")"),
                @class.elapsedTime3 > num ? ", finding a way up" : "",
                ", goal ",
                @class.worldPosition7.ToString("F1"),
                null,
                null,
                null,
                null,
                null,
        };

        string text;
        if (!@class.optionalPosition.HasValue)
        {
            text = ", no climb spot";
        }
        else
        {
            Vector3 value = @class.optionalPosition.Value;
            text = BuildTagGameText2(", climb spot ", value.ToString("F1"));
        }

        array[11] = text;
        array[12] = ", way up ";
        Vector3? val = ComputeTagGameValue2(@class);
        string   text2;
        if (val.HasValue)
        {
            Vector3 valueOrDefault = val.GetValueOrDefault();
            text2 = valueOrDefault.ToString("F1");
        }
        else
        {
            text2 = "none";
        }

        array[13] = text2;
        array[14] = ", your ground ";
        array[15] = ComputeTagGameValue(you).ToString("0.0");

        return Concat(array);
    }

    public List<Vector3> BotSpots()
    {
        List<Vector3> list = new();
        foreach (TagGameHelper item in items)
        {
            if (!item.isEnabled2)
            {
                list.Add(item.worldPosition);
            }
        }

        return list;
    }

    public List<(Color? Colour, string Style, float HeadDown)> BotLooks()
    {
        List<(Color?, string, float)> list = new();
        foreach (TagGameHelper item in items)
        {
            if (!item.isEnabled2)
            {
                list.Add((item.botBody.Colour, item.instance.Style != null ? item.instance.Style.Name : "", item.instance.LookPitch + 0.2f * item.instance.Lean));
            }
        }

        return list;
    }

    private Vector3 CreateVector32(int inputIndex) => new(items2[inputIndex].Head.x, items2[inputIndex].Ground + 0.55f * elapsedTime17, items2[inputIndex].Head.z);

    private static GTPlayer GetInstance() => GTPlayer.Instance;

    private static bool AreDifferent(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject != inputUnityObject2;

    private static Random CreateRandom() => new();

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static string BuildTagGameText2(string inputText, string inputText2) => inputText + inputText2;

    private static int GetNext(Random inputRandom, int inputIndex) => inputRandom.Next(inputIndex);

    private static bool GetRaycast(Vector3 inputPosition, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Raycast(inputPosition, inputPosition2, out inputRaycastHit, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static double GetNextDouble(Random inputRandom) => inputRandom.NextDouble();

    private static float GetTime() => Time.time;

    private static string BuildTagGameText3(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static Material GetSharedMaterial(Renderer inputRenderer) => inputRenderer.sharedMaterial;

    private static Material CreateMaterial(Material inputMaterial) => new(inputMaterial);

    private static bool GetHasProperty(Material inputMaterial, string inputText) => inputMaterial.HasProperty(inputText);

    private static void SetColor(Material inputMaterial, string inputText, Color inputColor) => inputMaterial.SetColor(inputText, inputColor);

    private static void SetName(Object inputUnityObject, string inputText) => inputUnityObject.name = inputText;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static float GetDeltaTime() => Time.deltaTime;

    private static bool GetSphereCast(Vector3 inputPosition, float inputValue, Vector3 inputPosition2, ref RaycastHit inputRaycastHit, float inputValue2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.SphereCast(inputPosition, inputValue, inputPosition2, out inputRaycastHit, inputValue2, inputIndex, inputQueryTriggerInteraction);

    private static bool GetQueriesHitBackfaces() => Physics.queriesHitBackfaces;

    private static void SetQueriesHitBackfaces(bool inputEnabled) => Physics.queriesHitBackfaces = inputEnabled;

    private static bool GetCheckSphere(Vector3 inputPosition, float inputValue, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.CheckSphere(inputPosition, inputValue, inputIndex, inputQueryTriggerInteraction);

    private static Vector3 GetInsideUnitSphere() => UnityEngine.Random.insideUnitSphere;

    private static bool GetLinecast(Vector3 inputPosition, Vector3 inputPosition2, int inputIndex, QueryTriggerInteraction inputQueryTriggerInteraction) => Physics.Linecast(inputPosition, inputPosition2, inputIndex, inputQueryTriggerInteraction);

    private static GorillaTagger GetInstance2() => GorillaTagger.Instance;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();

    private static string GetReplace(string inputText, string inputText2, string inputText3) => inputText.Replace(inputText2, inputText3);

    private static string BuildTagGameText4(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);

    private sealed class TagGameHelper
    {

        public readonly BotRig.Motion instance = new();

        public BotBody botBody;

        public string displayText = "";

        public float elapsedTime;

        public float elapsedTime10;

        public float elapsedTime11;

        public float elapsedTime12;

        public float elapsedTime13;

        public float elapsedTime14;

        public float elapsedTime15 = -10f;

        public float elapsedTime16 = -10f;

        public float elapsedTime17;

        public float elapsedTime18;

        public float elapsedTime19;

        public float elapsedTime2 = -1f;

        public float elapsedTime20;

        public float elapsedTime21 = 0.55f;

        public float elapsedTime22 = -1f;

        public float elapsedTime23;

        public float elapsedTime24;

        public float elapsedTime25;

        public float elapsedTime26;

        public float elapsedTime27;

        public float elapsedTime28;

        public float elapsedTime29;

        public float elapsedTime3;

        public float elapsedTime30;

        public float elapsedTime4;

        public float elapsedTime5;

        public float elapsedTime6;

        public float elapsedTime7;

        public float elapsedTime8;

        public float elapsedTime9;

        public bool isEnabled;

        public bool isEnabled2;

        public bool isEnabled3;

        public bool isEnabled4;

        public bool isEnabled5;

        public Vector3? optionalPosition;
        public Vector3  worldPosition;

        public Vector3 worldPosition10;

        public Vector3 worldPosition2;

        public Vector3 worldPosition3;

        public Vector3 worldPosition4;

        public Vector3 worldPosition5;

        public Vector3 worldPosition6;

        public Vector3 worldPosition7;

        public Vector3 worldPosition8;

        public Vector3 worldPosition9;
    }

    public sealed class Setup
    {

        public int Bots = 1;

        public bool Endless;

        public bool Moves;

        public bool Quiet;
        public int  Role;

        public float Round = 60f;

        public int Skill;

        public bool Warn = true;
    }

    [Serializable]
    private sealed class TagGameCallbackState
    {
        public static readonly TagGameCallbackState instance = new();

        public static Predicate<BotBody> predicateBotBody;

        internal bool GetVisible(BotBody inputBotBody) => inputBotBody.Visible;
    }

    private sealed class TagGameCallbackState2
    {

        public bool isEnabled;

        public TagGame   tagGame;
        public Transform targetTransform;

        internal bool CheckTagGameState(Vector3 inputPosition) => Vector3.Distance(inputPosition, GetPosition(targetTransform)) < (isEnabled ? 6f : 3f) * tagGame.elapsedTime17;

        internal int ComputeTagGameValue(Vector3 inputPosition, Vector3 inputPosition2) => Vector3.Distance(inputPosition, GetPosition(targetTransform)).CompareTo(Vector3.Distance(inputPosition2, GetPosition(targetTransform)));

        internal static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;
    }
}