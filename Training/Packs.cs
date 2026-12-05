using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Training;

public sealed class Packs
{
    public enum Kind
    {
        Targets,
        Tag,
        Lava,
        Jump,
        Beat,
    }

    public enum Phase
    {
        Off,
        Intro,
        Countdown,
        Playing,
        Outro,
        Done,
    }

    public const int None = 0;

    public const int Bronze = 1;

    public const int Silver = 2;

    public const int Gold = 3;

    public const int Unscored = 4;

    private const float elapsedTime = 3f;

    private const float elapsedTime2 = 3.2f;

    private const float elapsedTime3 = 5f;

    private const float elapsedTime4 = 3f;

    private const float elapsedTime5 = 5f;

    private const float elapsedTime6 = 0.85f;

    private const float elapsedTime7 = 0.6f;

    private const float elapsedTime8 = 0.3f;

    private const int selectedIndex = 0;

    private const int selectedIndex2 = 1;

    private const int selectedIndex3 = 2;

    private const int selectedIndex4 = 0;

    private const int selectedIndex5 = 1;

    private const int selectedIndex6 = 2;

    private const int selectedIndex7 = 0;

    private const int selectedIndex8 = 1;

    private const int selectedIndex9 = 2;

    private const int selectedIndex10 = 3;

    public static readonly Color GoldColour = new(1f, 0.82f, 0.3f);

    public static readonly Color SilverColour = new(0.8f, 0.85f, 0.9f);

    public static readonly Color BronzeColour = new(0.85f, 0.55f, 0.3f);

    public static readonly Pack[] All = new Pack[6]
    {
            new()
            {
                    Id    = "warmup",
                    Name  = "Warm-up",
                    Blurb = "Rhythm, reflexes, a few targets and an easy chase",
                    Steps = new Step[4]
                    {
                            CreateStep8("Swing beat", 100, 30f),
                            CreateStep2("Reaction", 6, 1, 350f, 450f, 600f),
                            CreateStep("Big targets", 6, 2, 0, 12f, 20f, 35f),
                            CreateStep5("Easy chase", 0, 1, 30f, 20f, 10f),
                    },
            },
            new()
            {
                    Id    = "speed",
                    Name  = "Speed",
                    Blurb = "A target rush, far targets, a quick catch and a long jump",
                    Steps = new Step[4]
                    {
                            CreateStep3("Target rush", 1, 1, 25f, 15f, 8f),
                            CreateStep("Far targets", 8, 1, 2, 30f, 45f, 70f),
                            CreateStep6("Quick catch", 1, 1, 60f, 20f, 35f),
                            GetName("Long jump", 45f, 5f, 3.5f, 2f),
                    },
            },
            new()
            {
                    Id    = "precision",
                    Name  = "Precision",
                    Blurb = "Small targets and clean hands",
                    Steps = new Step[3]
                    {
                            CreateStep("Small targets", 10, 0, 0, 25f, 40f, 60f),
                            CreateStep2("Small reaction", 10, 0, 400f, 500f, 650f),
                            CreateStep("Moving, one at a time", 8, 0, 0, 30f, 45f, 70f, true, true),
                    },
            },
            new()
            {
                    Id    = "escape",
                    Name  = "Escape artist",
                    Blurb = "Get away from faster and faster chasers",
                    Steps = new Step[3]
                    {
                            CreateStep5("Normal chaser", 1, 1, 30f, 20f, 10f),
                            CreateStep5("Hard chaser",   2, 1, 60f, 40f, 20f),
                            CreateStep5("Two pros",      3, 2, 60f, 35f, 15f),
                    },
            },
            new()
            {
                    Id    = "hunter",
                    Name  = "Hunter",
                    Blurb = "Catch runners that cut sideways and climb",
                    Steps = new Step[3]
                    {
                            CreateStep6("Easy runner",        0, 1, 60f,  10f, 20f),
                            CreateStep6("Two runners",        1, 2, 60f,  25f, 40f),
                            CreateStep6("Three hard runners", 2, 3, 120f, 50f, 80f),
                    },
            },
            new()
            {
                    Id    = "endurance",
                    Name  = "Endurance",
                    Blurb = "Endless targets, a lava floor and a long chase",
                    Steps = new Step[3]
                    {
                            CreateStep4("Endless targets", 1, 1, 30f, 18f, 8f),
                            CreateStep7("Floor is lava", 45f, 2f, 5f),
                            CreateStep5("Long chase", 1, 2, 120f, 70f, 30f),
                    },
            },
    };

    private static readonly string[] stringArray = new string[3] { "small", "", "big", };

    private static readonly string[] stringArray2 = new string[3] { "close", "", "far", };

    private static readonly string[] stringArray3 = new string[4] { "an easy", "a normal", "a hard", "a pro", };

    private readonly Banner instance = new();

    private readonly TargetRecords targetRecords;

    private readonly Trainer trainer;

    private float elapsedTime10;

    private float elapsedTime9;

    private float[] floatArray;

    private int[] intArray;

    private DateTime lastUpdatedAt;

    private Pack pack;

    private int selectedIndex12 = -1;

    private int selectedIndex13;

    private int selectedIndex14 = -1;

    private string[] stringArray4;

    static Packs() { }

    public Packs(Trainer inputTrainer, string inputText)
    {
        trainer       = inputTrainer;
        targetRecords = new TargetRecords(inputText, "packs.json");
    }

    public Pack Today
    {
        get
        {
            DateTime date = DateTime.Now.Date;
            if (pack == null || lastUpdatedAt != date)
            {
                pack          = MakeDaily(date);
                lastUpdatedAt = date;
            }

            return pack;
        }
    }

    public static int DailyIndex => All.Length;

    public int TodayMedal => GetResult(DateTime.Now.Date);

    public int Streak
    {
        get
        {
            DateTime capturedLastUpdatedAt = DateTime.Now.Date;
            if (GetResult(capturedLastUpdatedAt) < 1)
            {
                capturedLastUpdatedAt = capturedLastUpdatedAt.AddDays(-1.0);
            }

            int num = 0;
            while (num < 3650 && GetResult(capturedLastUpdatedAt) >= 1 && GetResult(capturedLastUpdatedAt) <= 3)
            {
                num++;
                capturedLastUpdatedAt = capturedLastUpdatedAt.AddDays(-1.0);
            }

            return num;
        }
    }

    public Phase State { get; private set; }

    public bool Active => State != Phase.Off;

    public bool Running
    {
        get
        {
            if (State != Phase.Off)
            {
                return State != Phase.Done;
            }

            return false;
        }
    }

    public Pack Current { get; private set; }

    public int StepIndex { get; private set; }

    public int Overall { get; private set; } = -1;

    public bool NewBest { get; private set; }

    public float Shorten { get; set; } = 1f;

    private Settings CurrentSettings => trainer.S;

    public string Progress
    {
        get
        {
            if (Active && Current != null)
            {
                if (State == Phase.Done)
                {
                    return BuildPacksText4(Current.Name, " finished · ", GetToLowerInvariant(MedalName(Overall)));
                }

                Step step = Current.Steps[StepIndex];

                return Concat(new string[7]
                {
                        Current.Name,
                        " · step ",
                        (StepIndex + 1).ToString(),
                        " of ",
                        Current.Steps.Length.ToString(),
                        " · ",
                        GetToLowerInvariant(step.Name),
                });
            }

            return "Each step gives a medal. A pack needs 85% of the points for gold, 60% for silver, 30% for bronze. Today's challenge is new every day";
        }
    }

    public string BannerText => instance.Text;

    private static TargetGame.Setup CreateTargetGame(int inputIndex, int inputIndex2, int inputIndex3, int inputIndex4, bool inputEnabled = false, bool inputEnabled2 = false, int inputIndex5 = 10) =>
            new()
            {
                    Mode   = inputIndex,
                    Count  = inputIndex2,
                    Radius = Settings.TargetSizes[inputIndex3],
                    Reach  = Settings.TargetAreas[inputIndex4],
                    Moving = inputEnabled,
                    Chain  = inputEnabled2,
                    Rounds = inputIndex5,
                    Quiet  = true,
            };

    private static Step CreateStep(string inputText, int inputIndex, int inputIndex2, int inputIndex3, float inputValue, float inputValue2, float inputValue3, bool inputEnabled = false, bool inputEnabled2 = false) =>
            new()
            {
                    Name    = inputText,
                    Kind    = Kind.Targets,
                    Lower   = true,
                    Gold    = inputValue,
                    Silver  = inputValue2,
                    Bronze  = inputValue3,
                    Targets = CreateTargetGame(0, inputIndex, inputIndex2, inputIndex3, inputEnabled, inputEnabled2),
                    Goal    = BuildPacksText2("Break all ", inputIndex.ToString(), " · gold under ", GetToString(inputValue)),
            };

    private static Step CreateStep2(string inputText, int inputIndex, int inputIndex2, float inputValue, float inputValue2, float inputValue3) =>
            new()
            {
                    Name    = inputText,
                    Kind    = Kind.Targets,
                    Lower   = true,
                    Gold    = inputValue,
                    Silver  = inputValue2,
                    Bronze  = inputValue3,
                    Targets = CreateTargetGame(3, 1, inputIndex2, 0, false, false, inputIndex),
                    Goal    = BuildPacksText2(inputIndex.ToString(), " rounds within reach · gold under ", inputValue.ToString(), " ms"),
            };

    private static Step CreateStep3(string inputText, int inputIndex, int inputIndex2, float inputValue, float inputValue2, float inputValue3) =>
            new()
            {
                    Name    = inputText,
                    Kind    = Kind.Targets,
                    Gold    = inputValue,
                    Silver  = inputValue2,
                    Bronze  = inputValue3,
                    Targets = CreateTargetGame(1, 3, inputIndex, inputIndex2),
                    Goal    = BuildPacksText3("As many as you can in 60 s · gold ", inputValue.ToString()),
            };

    private static Step CreateStep4(string inputText, int inputIndex, int inputIndex2, float inputValue, float inputValue2, float inputValue3) =>
            new()
            {
                    Name    = inputText,
                    Kind    = Kind.Targets,
                    Gold    = inputValue,
                    Silver  = inputValue2,
                    Bronze  = inputValue3,
                    Targets = CreateTargetGame(2, 3, inputIndex, inputIndex2),
                    Goal    = BuildPacksText3("Miss 3 and it's over · gold ", inputValue.ToString()),
            };

    private static Step CreateStep5(string inputText, int inputIndex, int inputIndex2, float inputValue, float inputValue2, float inputValue3) =>
            new()
            {
                    Name   = inputText,
                    Kind   = Kind.Tag,
                    Gold   = inputValue,
                    Silver = inputValue2,
                    Bronze = inputValue3,
                    Tag = new TagGame.Setup
                    {
                            Role  = 0,
                            Skill = inputIndex,
                            Bots  = inputIndex2,
                            Round = inputValue,
                            Quiet = true,
                    },
                    Goal = BuildPacksText3("Don't get tagged for ", GetToString(inputValue)),
            };

    private static Step CreateStep6(string inputText, int inputIndex, int inputIndex2, float inputValue, float inputValue2, float inputValue3) =>
            new()
            {
                    Name   = inputText,
                    Kind   = Kind.Tag,
                    Lower  = true,
                    Gold   = inputValue2,
                    Silver = inputValue3,
                    Bronze = inputValue,
                    Tag = new TagGame.Setup
                    {
                            Role  = 1,
                            Skill = inputIndex,
                            Bots  = inputIndex2,
                            Round = inputValue,
                            Quiet = true,
                    },
                    Goal = BuildPacksText4(inputIndex2 == 1 ? "Tag it" : BuildPacksText3("Tag all ", inputIndex2.ToString()), " · gold under ", GetToString(inputValue2)),
            };

    private static Step CreateStep7(string inputText, float inputValue, float inputValue2, float inputValue3) =>
            new()
            {
                    Name    = inputText,
                    Kind    = Kind.Lava,
                    Lower   = true,
                    Seconds = inputValue,
                    Gold    = 0f,
                    Silver  = inputValue2,
                    Bronze  = inputValue3,
                    Goal    = BuildPacksText4("Stay off the floor for ", GetToString(inputValue), " · gold with no touches"),
            };

    private static Step GetName(string inputText, float inputValue, float inputValue2, float inputValue3, float inputValue4)
    {
        Step step = new();
        step.Name    = inputText;
        step.Kind    = Kind.Jump;
        step.Seconds = inputValue;
        step.Gold    = inputValue2;
        step.Silver  = inputValue3;
        step.Bronze  = inputValue4;
        step.Goal = Concat(new string[5]
        {
                "Your longest jump in ",
                GetToString(inputValue),
                " · gold ",
                inputValue2.ToString("0.#"),
                " m",
        });

        return step;
    }

    private static Step CreateStep8(string inputText, int inputIndex, float inputValue) =>
            new()
            {
                    Name    = inputText,
                    Kind    = Kind.Beat,
                    Seconds = inputValue,
                    Bpm     = inputIndex,
                    Goal    = BuildPacksText3("Swing your arms on the beat for ", GetToString(inputValue)),
            };

    private static string GetToString(float inputValue)
    {
        if (inputValue >= 60f && inputValue % 60f == 0f)
        {
            return BuildPacksText3((inputValue / 60f).ToString(), " min");
        }

        return BuildPacksText3(inputValue.ToString("0"), " s");
    }

    public static Pack MakeDaily(DateTime day)
    {
        Random     capturedRandom = CreateRandom(day.Year * 1000 + day.DayOfYear);
        List<Step> list           = new();
        int        num            = GetNext(capturedRandom, 4);
        list.Add(ComputePacksValue(capturedRandom, num));
        list.Add(GetRound(capturedRandom));
        switch (GetNext(capturedRandom, 3))
        {
            case 0:
            {
                float capturedElapsedTime = 30f + 15f * GetNext(capturedRandom, 2);
                list.Add(CreateStep7("Floor is lava", capturedElapsedTime, 2f, 5f));

                break;
            }

            case 1:
            {
                float capturedElapsedTime2 = 30f + 15f * GetNext(capturedRandom, 2);
                list.Add(GetName("Long jump", capturedElapsedTime2, 5f, 3.5f, 2f));

                break;
            }

            default:
                list.Add(ComputePacksValue(capturedRandom, (num + 1 + GetNext(capturedRandom, 3)) % 4));

                break;
        }

        for (int num2 = list.Count - 1; num2 > 0; num2--)
        {
            int  index = GetNext(capturedRandom, num2 + 1);
            Step value = list[num2];
            list[num2]  = list[index];
            list[index] = value;
        }

        return new Pack
        {
                Id    = BuildPacksText3("daily-", day.ToString("yyyyMMdd", GetInvariantCulture())),
                Name  = "Daily challenge",
                Blurb = day.ToString("ddd d MMM", GetInvariantCulture()),
                Steps = list.ToArray(),
        };
    }

    private static Step ComputePacksValue(Random inputRandom, int inputIndex)
    {
        PacksData capturedPacksData = default;
        capturedPacksData.selectedIndex  = GetNext(inputRandom, 3);
        capturedPacksData.selectedIndex2 = GetNext(inputRandom, 3);
        switch (inputIndex)
        {
            default:
            {
                float[] array6 = new float[3];
                array6 = new[] { 0.75f, 1f, 1.25f, };
                float num8 = array6[capturedPacksData.selectedIndex];

                return CreateStep4(GetToUpperInvariant(GetTrim(BuildPacksText3(stringArray[capturedPacksData.selectedIndex], " endless targets"))), capturedPacksData.selectedIndex, 1, Mathf.Round(30f * num8), Mathf.Round(18f * num8), Mathf.Round(8f * num8));
            }

            case 0:
            {
                int     num4 = 6 + GetNext(inputRandom, 5);
                bool    flag2;
                bool    flag   = !(flag2 = GetNext(inputRandom, 4) == 0) && GetNext(inputRandom, 3) == 0;
                float[] array4 = new float[3];
                array4 = new[] { 1.60000002f, 2.5999999f, 3.79999995f, };
                float   num5   = array4[capturedPacksData.selectedIndex2];
                float[] array5 = new float[3];
                array5 = new[] { 1.25f, 1f, 0.850000024f, };
                float  num6                = num5 * array5[capturedPacksData.selectedIndex] * (flag2 ? 1.25f : 1f);
                float  num7                = Mathf.Round(num4 * num6);
                string capturedDisplayText = BuildPacksText2(num4.ToString(), " ", BuildPacksText(flag2 ? "moving targets" : "targets", ref capturedPacksData), flag ? ", one at a time" : "");

                return CreateStep(BuildPacksText3(char.ToUpperInvariant(ComputePacksValue3(capturedDisplayText, 0)).ToString(), GetSubstring(capturedDisplayText, 1)), num4, capturedPacksData.selectedIndex, capturedPacksData.selectedIndex2, num7, Mathf.Round(num7 * 1.6f), Mathf.Round(num7 * 2.6f), flag2, flag);
            }

            case 1:
            {
                float[] array2 = new float[3];
                array2 = new[] { 26f, 22f, 16f, };
                float   num2   = array2[capturedPacksData.selectedIndex2];
                float[] array3 = new float[3];
                array3 = new[] { 0.850000024f, 1f, 1.14999998f, };
                float num3 = Mathf.Round(num2 * array3[capturedPacksData.selectedIndex]);

                return CreateStep3(GetToUpperInvariant(BuildPacksText("target rush", ref capturedPacksData)), capturedPacksData.selectedIndex, capturedPacksData.selectedIndex2, num3, Mathf.Round(num3 * 0.6f), Mathf.Round(num3 * 0.33f));
            }

            case 2:
            {
                int     capturedSelectedIndex = 6 + GetNext(inputRandom, 5);
                float[] array                 = new float[3];
                array = new[] { 430f, 380f, 340f, };
                float num = array[capturedPacksData.selectedIndex];

                return CreateStep2(GetToUpperInvariant(GetTrim(BuildPacksText3(stringArray[capturedPacksData.selectedIndex], " reaction"))), capturedSelectedIndex, capturedPacksData.selectedIndex, num, num + 100f, num + 250f);
            }
        }
    }

    private static Step GetRound(Random inputRandom)
    {
        if (GetNext(inputRandom, 2) == 0)
        {
            int    num                 = 1 + GetNext(inputRandom, 3);
            int    num2                = num == 3 ? 1 : 1 + GetNext(inputRandom, 2);
            float  num3                = 30f + 15f * GetNext(inputRandom,        3);
            string capturedDisplayText = num2 == 1 ? BuildPacksText3(stringArray3[num], " chaser") : BuildPacksText4("two ", Clamp(num), " chasers");

            return CreateStep5(GetToUpperInvariant(BuildPacksText3("Get away from ", capturedDisplayText)), num, num2, num3, Mathf.Round(num3 * 0.6f), Mathf.Round(num3 * 0.3f));
        }

        int    num4                 = GetNext(inputRandom, 3);
        int    num5                 = 1   + GetNext(inputRandom, 2);
        float  num6                 = 10f + 8f * (num5 - 1) + 6f * num4;
        string capturedDisplayText2 = num5 == 1 ? BuildPacksText3(stringArray3[num4], " runner") : BuildPacksText4("two ", Clamp(num4), " runners");

        return CreateStep6(GetToUpperInvariant(BuildPacksText3("Catch ", capturedDisplayText2)), num4, num5, 60f, num6, Mathf.Round(num6 * 1.8f));
    }

    private static string Clamp(int inputIndex)
    {
        string[] array = new string[4];
        array[0] = "easy";
        array[1] = "normal";
        array[2] = "hard";
        array[3] = "pro";

        return array[Mathf.Clamp(inputIndex, 0, 3)];
    }

    private static string GetToUpperInvariant(string inputText)
    {
        if (!GetIsNullOrEmpty(inputText))
        {
            return BuildPacksText3(char.ToUpperInvariant(ComputePacksValue3(inputText, 0)).ToString(), GetSubstring(inputText, 1));
        }

        return inputText;
    }

    private Pack ComputePacksValue2(int inputIndex)
    {
        if (inputIndex != All.Length)
        {
            if (inputIndex >= 0 && inputIndex < All.Length)
            {
                return All[inputIndex];
            }

            return null;
        }

        return Today;
    }

    private int GetResult(DateTime inputDateTime) => Mathf.RoundToInt(targetRecords.Get(BuildPacksText3("best-daily-", inputDateTime.ToString("yyyyMMdd", GetInvariantCulture())))) - 1;

    public (int Gold, int Silver, int Bronze) MedalCounts(IEnumerable<int> others)
    {
        PacksData2 capturedPacksData2 = default;
        capturedPacksData2.selectedIndex  = 0;
        capturedPacksData2.selectedIndex2 = 0;
        capturedPacksData2.selectedIndex3 = 0;
        for (int i = 0; i < All.Length; i++)
        {
            UpdatePacksState6(BestMedal(i), ref capturedPacksData2);
        }

        IEnumerator<KeyValuePair<string, float>> enumerator = targetRecords.Entries().GetEnumerator();
        try
        {
            while (MoveNext(enumerator))
            {
                KeyValuePair<string, float> current = enumerator.Current;
                if (StartsWith(current.Key, "best-daily-", StringComparison.Ordinal))
                {
                    UpdatePacksState6(Mathf.RoundToInt(current.Value) - 1, ref capturedPacksData2);
                }
            }
        }
        finally
        {
            if (enumerator != null)
            {
                Dispose2(enumerator);
            }
        }

        if (others != null)
        {
            IEnumerator<int> enumerator2 = others.GetEnumerator();
            try
            {
                while (MoveNext(enumerator2))
                {
                    UpdatePacksState6(enumerator2.Current, ref capturedPacksData2);
                }
            }
            finally
            {
                if (enumerator2 != null)
                {
                    Dispose2(enumerator2);
                }
            }
        }

        return (Gold: capturedPacksData2.selectedIndex, Silver: capturedPacksData2.selectedIndex2, Bronze: capturedPacksData2.selectedIndex3);
    }

    public void Dispose() => instance.Dispose();

    public int IndexOf(Pack p)
    {
        if (p != null && p == pack)
        {
            return DailyIndex;
        }

        return Array.IndexOf(All, p);
    }

    public string Start(int index, int onlyStep = -1)
    {
        if (ComputePacksValue2(index) == null)
        {
            return "No such pack";
        }

        Stop(null);
        Current         = ComputePacksValue2(index);
        selectedIndex14 = index;
        int num = Current.Steps.Length;
        selectedIndex12 = onlyStep < 0 || onlyStep >= num ? -1 : onlyStep;
        intArray        = new int[num];
        floatArray      = new float[num];
        stringArray4    = new string[num];
        for (int i = 0; i < num; i++)
        {
            intArray[i]   = -1;
            floatArray[i] = -1f;
        }

        Overall   = -1;
        NewBest   = false;
        StepIndex = selectedIndex12 >= 0 ? selectedIndex12 : 0;
        ShowState(GetTime());

        return null;
    }

    public void Stop(string why)
    {
        if (Running && Current != null)
        {
            Step obj = Current.Steps[StepIndex];
            if (obj.Kind == Kind.Targets)
            {
                trainer.Targets.Stop(null);
            }

            if (obj.Kind == Kind.Tag)
            {
                trainer.Tag.Stop(null);
            }
        }

        trainer.Drills.EndChallenges();
        instance.Hide();
        State = Phase.Off;
    }

    public string StopByUser()
    {
        if (!Running)
        {
            return "No pack running";
        }

        string name = Current.Name;
        Stop(null);

        return BuildPacksText3(name, " stopped");
    }

    private void ShowState(float inputValue)
    {
        Step step = Current.Steps[StepIndex];
        State        = Phase.Intro;
        elapsedTime9 = inputValue + 3f;
        string capturedDisplayText = selectedIndex12 >= 0 ? "" : BuildPacksText2((StepIndex + 1).ToString(), "/", Current.Steps.Length.ToString(), "  ");
        instance.Show(BuildPacksText2(capturedDisplayText, step.Name, "\n", step.Goal), 3f);
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Split);
        if (step.Kind == Kind.Lava)
        {
            trainer.Say("Start on the floor: the lava goes just above it", Color.white);
        }
    }

    public void Tick(float now, Transform head, float scale)
    {
        instance.Tick(head, scale);
        if (State == Phase.Off || Current == null)
        {
            return;
        }

        Step step = Current.Steps[StepIndex];
        switch (State)
        {
            case Phase.Intro:
                if (now >= elapsedTime9)
                {
                    StartState(step, now, head, scale);
                }

                break;

            case Phase.Countdown:
            {
                int num = Mathf.CeilToInt(elapsedTime9 - now);
                if (num != selectedIndex13 && num > 0)
                {
                    selectedIndex13 = num;
                    instance.Show(step.Kind == Kind.Lava ? BuildPacksText3("Get off the floor\n", num.ToString()) : num.ToString(), 0.95f, step.Kind == Kind.Lava ? PracticeTheme.themeColor4 : null);
                    PracticeTheme.AddComponent(PracticeTheme.Sfx.Armed);
                }

                if (now >= elapsedTime9)
                {
                    ShowState2(step, now);
                }

                break;
            }

            case Phase.Playing:
                UpdatePacksState2(step, now);

                break;

            case Phase.Outro:
                if (now >= elapsedTime9)
                {
                    UpdatePacksState4(now);
                }

                break;

            case Phase.Done:
                if (now >= elapsedTime9)
                {
                    State = Phase.Off;
                }

                break;
        }
    }

    private void StartState(Step inputStep, float inputValue, Transform inputTransform, float inputValue2)
    {
        switch (inputStep.Kind)
        {
            default:
                UpdatePacksState(inputValue, 3f);

                break;

            case Kind.Targets:
            {
                string capturedDisplayText = trainer.Targets.Start(inputTransform, inputValue2, inputStep.Targets);
                if (trainer.Targets.Active)
                {
                    State = Phase.Playing;
                }
                else
                {
                    UpdatePacksState3(capturedDisplayText, inputValue);
                }

                break;
            }

            case Kind.Tag:
            {
                TagGame.Setup setup = new()
                {
                        Role  = inputStep.Tag.Role,
                        Skill = inputStep.Tag.Skill,
                        Bots  = inputStep.Tag.Bots,
                        Round = inputStep.Tag.Round * Shorten,
                        Moves = CurrentSettings.TagMoves.Value,
                        Warn  = CurrentSettings.TagWarn.Value,
                        Quiet = true,
                };

                string capturedDisplayText2 = trainer.Tag.Start(inputTransform, inputValue2, setup);
                if (!trainer.Tag.Active)
                {
                    UpdatePacksState3(capturedDisplayText2, inputValue);
                }
                else
                {
                    State = Phase.Playing;
                }

                break;
            }

            case Kind.Lava:
                trainer.Drills.StartLavaChallenge(Drills.LineUnder(GetPosition(inputTransform), inputValue2, 40f), inputValue + 5f);
                UpdatePacksState(inputValue, 5f);

                break;
        }
    }

    private void UpdatePacksState(float inputValue, float inputValue2)
    {
        State           = Phase.Countdown;
        elapsedTime9    = inputValue + inputValue2;
        selectedIndex13 = 0;
    }

    private void ShowState2(Step inputStep, float inputValue)
    {
        State         = Phase.Playing;
        elapsedTime10 = inputValue + inputStep.Seconds * Shorten;
        instance.Show(inputStep.Kind == Kind.Beat ? "Swing" : "Go", 0.6f);
        PracticeTheme.AddComponent(PracticeTheme.Sfx.Go);
        if (inputStep.Kind == Kind.Jump)
        {
            trainer.Drills.StartJumpChallenge();
        }

        if (inputStep.Kind == Kind.Beat)
        {
            trainer.Drills.BeatOverride = inputStep.Bpm;
        }
    }

    private void UpdatePacksState2(Step inputStep, float inputValue)
    {
        switch (inputStep.Kind)
        {
            case Kind.Tag:
            {
                TagGame tag = trainer.Tag;
                if (tag.State == TagGame.Phase.Done)
                {
                    float capturedElapsedTime;
                    if (tag.Role != 0)
                    {
                        if (tag.Won)
                        {
                            capturedElapsedTime = tag.Result;
                        }
                        else
                        {
                            capturedElapsedTime = tag.TaggedCount > 0 ? inputStep.Tag.Round * Shorten : -1f;
                        }
                    }
                    else
                    {
                        capturedElapsedTime = tag.Result;
                    }

                    HideBannerState(inputStep, inputValue, capturedElapsedTime, tag.ResultText);
                }
                else if (tag.State == TagGame.Phase.Off)
                {
                    HideBannerState(inputStep, inputValue, -1f, "Stopped");
                }

                return;
            }

            case Kind.Targets:
            {
                TargetGame targets = trainer.Targets;
                if (targets.State == TargetGame.Phase.Done)
                {
                    HideBannerState(inputStep, inputValue, targets.Result < 0f ? -1f : targets.Result, targets.ResultText);
                }
                else if (targets.State == TargetGame.Phase.Off)
                {
                    HideBannerState(inputStep, inputValue, -1f, targets.Note ?? "Stopped");
                }

                return;
            }
        }

        if (inputValue >= elapsedTime10)
        {
            Drills drills = trainer.Drills;
            float capturedElapsedTime2 = inputStep.Kind switch
                                         {
                                                 Kind.Jump => drills.ChallengeJump > 0f ? drills.ChallengeJump : -1f,
                                                 Kind.Lava => drills.LavaTouches,
                                                 var _     => 0f,
                                         };

            string capturedDisplayText = inputStep.Kind switch
                                         {
                                                 Kind.Jump => drills.ChallengeJump > 0f ? BuildPacksText4("Longest ", drills.ChallengeJump.ToString("0.0"), " m") : "No jumps",
                                                 Kind.Lava => drills.LavaTouches   == 0 ? "No touches" : BuildPacksText3(drills.LavaTouches.ToString(), drills.LavaTouches == 1 ? " touch" : " touches"),
                                                 var _     => "Warmed up",
                                         };

            drills.EndChallenges();
            HideBannerState(inputStep, inputValue, capturedElapsedTime2, capturedDisplayText);
        }
    }

    private void UpdatePacksState3(string inputText, float inputValue)
    {
        trainer.Say(inputText ?? "Couldn't start this step", PracticeTheme.themeColor4);
        HideBannerState(Current.Steps[StepIndex], inputValue, -1f, "Skipped");
    }

    private void HideBannerState(Step inputStep, float inputValue, float inputValue2, string inputText)
    {
        int num = MedalFor(inputStep, inputValue2, inputStep.Kind == Kind.Tag ? Shorten : 1f);
        intArray[StepIndex]     = num;
        floatArray[StepIndex]   = inputValue2;
        stringArray4[StepIndex] = inputText;
        trainer.Targets.HideBanner();
        trainer.Tag.HideBanner();
        instance.Show(BuildPacksText4(MedalName(num), "\n", inputText), 3.2f, MedalColour(num));
        PracticeTheme.AddComponent(num switch
                                   {
                                           0     => PracticeTheme.Sfx.Nope,
                                           3     => PracticeTheme.Sfx.Best,
                                           var _ => PracticeTheme.Sfx.Finish,
                                   });

        UpdatePacksState5(0.5f, 0.1f);
        State        = Phase.Outro;
        elapsedTime9 = inputValue + 3.2f;
    }

    private void UpdatePacksState4(float inputValue)
    {
        if (selectedIndex12 >= 0)
        {
            State = Phase.Off;

            return;
        }

        StepIndex++;
        if (StepIndex >= Current.Steps.Length)
        {
            StepIndex = Current.Steps.Length - 1;
            SetState(inputValue);
        }
        else
        {
            ShowState(inputValue);
        }
    }

    private void SetState(float inputValue)
    {
        bool flag = !SlowMo.Active;
        int  num  = 0;
        int  num2 = 0;
        for (int i = 0; i < Current.Steps.Length; i++)
        {
            if (Current.Steps[i].Scored)
            {
                num2 += 3;
                num  += Mathf.Max(0, intArray[i]);
                if (flag)
                {
                    targetRecords.Set(BuildPacksText2("last-", Current.Id, "-", i.ToString()), intArray[i] + 1);
                }
            }
        }

        for (int j = 0; j < Current.Steps.Length; j++)
        {
            if (flag && !Current.Steps[j].Scored)
            {
                targetRecords.Set(BuildPacksText2("last-", Current.Id, "-", j.ToString()), 5f);
            }
        }

        Overall = GetValue8499f(num, num2);
        int num3 = BestMedal(selectedIndex14);
        NewBest = flag && Overall > num3;
        if (flag && (NewBest || num3 < 0))
        {
            targetRecords.Set(BuildPacksText3("best-", Current.Id), Mathf.Max(Overall, num3) + 1);
        }

        Banner field               = instance;
        string name                = Current.Name;
        string capturedDisplayText = MedalName(Overall);
        string capturedDisplayText2;
        if (flag)
        {
            capturedDisplayText2 = !NewBest || num3 < 0 ? Concat(new string[5]
            {
                    "\n",
                    num.ToString(),
                    " of ",
                    num2.ToString(),
                    " points",
            }) : "\nNew best";
        }
        else
        {
            capturedDisplayText2 = "\nSlow motion, not saved";
        }

        field.Show(BuildPacksText2(name, " ", capturedDisplayText, capturedDisplayText2), 5f, MedalColour(Overall));
        PracticeTheme.AddComponent(Overall >= 2 || NewBest ? PracticeTheme.Sfx.Best : PracticeTheme.Sfx.Finish);
        UpdatePacksState5(0.6f, 0.15f);
        State        = Phase.Done;
        elapsedTime9 = inputValue + 5f;
    }

    private static int GetValue8499f(int inputIndex, int inputIndex2)
    {
        if (inputIndex2 <= 0)
        {
            return 4;
        }

        float num = inputIndex / (float)inputIndex2;
        if (!(num < 0.8499f))
        {
            return 3;
        }

        if (!(num < 0.5999f))
        {
            return 2;
        }

        return num >= 0.29990003f ? 1 : 0;
    }

    public static int MedalFor(Step s, float value, float scale = 1f)
    {
        if (!s.Scored)
        {
            return 4;
        }

        if (value >= 0f)
        {
            float num  = s.Gold   * scale;
            float num2 = s.Silver * scale;
            float num3 = s.Bronze * scale;
            if (s.Lower)
            {
                if (!(value <= num + 0.01f))
                {
                    if (!(value > num2 + 0.01f))
                    {
                        return 2;
                    }

                    return value <= num3 + 0.01f ? 1 : 0;
                }

                return 3;
            }

            if (!(value < num - 0.01f))
            {
                return 3;
            }

            if (!(value < num2 - 0.01f))
            {
                return 2;
            }

            return value >= num3 - 0.01f ? 1 : 0;
        }

        return 0;
    }

    private static void UpdatePacksState5(float inputValue, float inputValue2)
    {
        try
        {
            if (!AreEqual(GetInstance(), null))
            {
                StartVibration(GetInstance(), true,  inputValue, inputValue2);
                StartVibration(GetInstance(), false, inputValue, inputValue2);
            }
        }
        catch (Exception) { }
    }

    public static string MedalName(int medal) =>
            medal switch
            {
                    1     => "Bronze",
                    2     => "Silver",
                    3     => "Gold",
                    4     => "Done",
                    var _ => "No medal",
            };

    public static Color MedalColour(int medal) =>
            medal switch
            {
                    1     => BronzeColour,
                    2     => SilverColour,
                    3     => GoldColour,
                    4     => Color.white,
                    var _ => PracticeTheme.themeColor4,
            };

    public int BestMedal(int index)
    {
        Pack pack = ComputePacksValue2(index);
        if (pack == null)
        {
            return -1;
        }

        return Mathf.RoundToInt(targetRecords.Get(BuildPacksText3("best-", pack.Id))) - 1;
    }

    public int LastMedal(int index, int i)
    {
        Pack pack = ComputePacksValue2(index);
        if (pack != null && i >= 0 && i < pack.Steps.Length)
        {
            if (Active && Current == pack && selectedIndex12 < 0)
            {
                return intArray[i];
            }

            return Mathf.RoundToInt(targetRecords.Get(BuildPacksText2("last-", pack.Id, "-", i.ToString()))) - 1;
        }

        return -1;
    }

    public string BestText(int index)
    {
        int num = BestMedal(index);
        if (num >= 0)
        {
            if (num != 0)
            {
                return BuildPacksText3("Best ", MedalName(num));
            }

            return "No medal yet";
        }

        return "Not done yet";
    }

    public bool IsRunning(int index)
    {
        if (Running && Current != null)
        {
            return Current == ComputePacksValue2(index);
        }

        return false;
    }

    public bool OnWrist(float now)
    {
        if (State != Phase.Off && Current != null)
        {
            if (State == Phase.Playing)
            {
                Kind kind = Current.Steps[StepIndex].Kind;
                if (kind == Kind.Targets)
                {
                    return false;
                }

                return kind != Kind.Tag;
            }

            return true;
        }

        return false;
    }

    public (string Title, string Clock, string Line, Color Tint) Wrist(float now)
    {
        Step step = Current.Steps[StepIndex];
        string item = Concat(new string[5]
        {
                Current.Name,
                " ",
                (StepIndex + 1).ToString(),
                "/",
                Current.Steps.Length.ToString(),
        });

        Drills drills = trainer.Drills;
        switch (State)
        {
            default:
                return (Title: Current.Name, Clock: MedalName(Overall), Line: NewBest ? "New best" : "Pack finished", Tint: MedalColour(Overall));

            case Phase.Intro:
                return (Title: item, Clock: "—", Line: step.Goal, Tint: Color.white);

            case Phase.Countdown:
                return (Title: item, Clock: Trainer.Clock(step.Seconds * Shorten), Line: step.Kind == Kind.Lava ? "Get off the floor" : step.Goal, Tint: step.Kind == Kind.Lava ? PracticeTheme.themeColor4 : Color.white);

            case Phase.Playing:
            {
                string item2 = Trainer.Clock(Mathf.Max(0f, elapsedTime10 - now));

                return step.Kind switch
                       {
                               Kind.Jump => (Title: item, Clock: item2, Line: drills.ChallengeJump > 0f ? Concat(new string[5]
                                                {
                                                        "Longest ",
                                                        drills.ChallengeJump.ToString("0.0"),
                                                        " m · gold ",
                                                        step.Gold.ToString("0.#"),
                                                        " m",
                                                }) : "Jump as far as you can", Tint: Color.white),
                               Kind.Lava => (Title: item, Clock: item2, Line: drills.LavaTouches == 0 ? "No touches yet" : BuildPacksText3(drills.LavaTouches.ToString(), drills.LavaTouches == 1 ? " touch" : " touches"), Tint: drills.LavaTouches == 0 ? PracticeTheme.themeColor3 : PracticeTheme.themeColor4),
                               var _     => (Title: item, Clock: item2, Line: BuildPacksText3(step.Bpm.ToString(), " bpm · swing on each tick"), Tint: Color.white),
                       };
            }

            case Phase.Outro:
                return (Title: item, Clock: stringArray4[StepIndex] ?? "", Line: MedalName(intArray[StepIndex]), Tint: MedalColour(intArray[StepIndex]));
        }
    }

    public int MedalAt(int i)
    {
        if (intArray != null && i >= 0 && i < intArray.Length)
        {
            return intArray[i];
        }

        return -1;
    }

    public float ValueAt(int i)
    {
        if (floatArray != null && i >= 0 && i < floatArray.Length)
        {
            return floatArray[i];
        }

        return -1f;
    }

    private static string BuildPacksText(string inputText, ref PacksData inputPacksData)
    {
        string[] array = new string[5];
        array[0] = stringArray[inputPacksData.selectedIndex];
        array[1] = " ";
        array[2] = stringArray2[inputPacksData.selectedIndex2];
        array[3] = " ";
        array[4] = inputText;

        return GetReplace(GetTrim(Concat(array)), "  ", " ");
    }

    private static void UpdatePacksState6(int inputIndex, ref PacksData2 inputPacksData2)
    {
        switch (inputIndex)
        {
            case 3:
                inputPacksData2.selectedIndex++;

                break;

            case 2:
                inputPacksData2.selectedIndex2++;

                break;

            case 1:
                inputPacksData2.selectedIndex3++;

                break;
        }
    }

    private static string BuildPacksText2(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static string BuildPacksText3(string inputText, string inputText2) => inputText + inputText2;

    private static string BuildPacksText4(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static Random CreateRandom(int inputIndex) => new(inputIndex);

    private static int GetNext(Random inputRandom, int inputIndex) => inputRandom.Next(inputIndex);

    private static CultureInfo GetInvariantCulture() => CultureInfo.InvariantCulture;

    private static void InitializeArray(Array inputArray, RuntimeFieldHandle inputRuntimeFieldHandle) => RuntimeHelpers.InitializeArray(inputArray, inputRuntimeFieldHandle);

    private static char ComputePacksValue3(string inputText, int inputIndex) => inputText[inputIndex];

    private static string GetSubstring(string inputText, int inputIndex) => inputText.Substring(inputIndex);

    private static string GetTrim(string inputText) => inputText.Trim();

    private static bool GetIsNullOrEmpty(string inputText) => string.IsNullOrEmpty(inputText);

    private static bool StartsWith(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.StartsWith(inputText2, inputStringComparison);

    private static bool MoveNext(IEnumerator inputIEnumerator) => inputIEnumerator.MoveNext();

    private static void Dispose2(IDisposable inputIDisposable) => inputIDisposable.Dispose();

    private static float GetTime() => Time.time;

    private static Vector3 GetPosition(Transform inputTransform) => inputTransform.position;

    private static GorillaTagger GetInstance() => GorillaTagger.Instance;

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static void StartVibration(GorillaTagger inputGorillaTagger, bool inputEnabled, float inputValue, float inputValue2) => inputGorillaTagger.StartVibration(inputEnabled, inputValue, inputValue2);

    private static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();

    private static string GetReplace(string inputText, string inputText2, string inputText3) => inputText.Replace(inputText2, inputText3);

    public sealed class Step
    {

        public int Bpm;

        public float Bronze;

        public string Goal;

        public float Gold;

        public Kind Kind;

        public bool   Lower;
        public string Name;

        public float Seconds;

        public float Silver;

        public TagGame.Setup Tag;

        public TargetGame.Setup Targets;

        public bool Scored => Kind != Kind.Beat;
    }

    public sealed class Pack
    {

        public string Blurb;

        public string Id;

        public string Name;

        public Step[] Steps;

        public string Summary => GetJoin(" · ", Array.ConvertAll(Steps, inputStep => PackCallbackState.GetToLowerInvariant(inputStep.Name)));

        internal static string GetJoin(string inputText, string[] inputStringArray) => string.Join(inputText, inputStringArray);

        [Serializable]
        private sealed class PackCallbackState
        {
            public static readonly PackCallbackState instance = new();

            public static Converter<Step, string> converterStepString;

            internal string BuildPackText(Step inputStep) => GetToLowerInvariant(inputStep.Name);

            internal static string GetToLowerInvariant(string inputText) => inputText.ToLowerInvariant();
        }
    }

    [StructLayout(LayoutKind.Auto)]
    private struct PacksData
    {
        public int selectedIndex;

        public int selectedIndex2;
    }

    [StructLayout(LayoutKind.Auto)]
    private struct PacksData2
    {
        public int selectedIndex;

        public int selectedIndex2;

        public int selectedIndex3;
    }
}