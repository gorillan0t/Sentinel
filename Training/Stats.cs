using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using UnityEngine;

namespace Training;

public sealed class Stats
{

    public const int GraphBars = 48;

    public const int WatchSamples = 100;

    private const float elapsedTime = 0.1f;

    private const float elapsedTime2 = 0.8f;

    private const float elapsedTime3 = 25f;

    private readonly string displayText;

    private readonly float[] floatArray = new float[100];

    private readonly StatsHelper instance = new();

    private readonly List<float> items = new();

    private Action<Report> callback;

    private string displayText2 = "";

    private string displayText3 = "";

    private float elapsedTime4;

    private float elapsedTime5;

    private bool isEnabled;

    private int selectedIndex;

    private int selectedIndex2;

    public Stats(string inputText)
    {
        displayText = Combine2(inputText, "stats.json");
        try
        {
            if (GetExists(displayText))
            {
                instance = JsonUtility.FromJson<StatsHelper>(ReadAllText(displayText)) ?? new StatsHelper();
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildStatsText("Training: stats could not load: ", GetMessage(exception)));
        }

        StatsHelper field = instance;
        if (field.days == null)
        {
            field.days = new List<string>();
        }

        field = instance;
        if (field.daySeconds == null)
        {
            field.daySeconds = new List<float>();
        }

        field = instance;
        if (field.dayBests == null)
        {
            field.dayBests = new List<int>();
        }

        field = instance;
        if (field.dayTop == null)
        {
            field.dayTop = new List<float>();
        }

        field = instance;
        if (field.recent == null)
        {
            field.recent = new List<Report>();
        }

        while (instance.daySeconds.Count < instance.days.Count)
        {
            instance.daySeconds.Add(0f);
        }

        while (instance.dayBests.Count < instance.days.Count)
        {
            instance.dayBests.Add(0);
        }

        while (instance.dayTop.Count < instance.days.Count)
        {
            instance.dayTop.Add(0f);
        }
    }

    public bool RunGoing { get; private set; }

    public float TotalSeconds => instance.totalSeconds;

    public float TopSpeed => instance.topSpeed;

    public float Distance => instance.distance;

    public float AirShare
    {
        get
        {
            if (!(instance.totalSeconds > 1f))
            {
                return 0f;
            }

            return instance.airSeconds / instance.totalSeconds;
        }
    }

    public int Jumps => instance.jumps;

    public int TargetsBroken => instance.targets;

    public int Runs => instance.runs;

    public int Bests => instance.bests;

    public int Survived => instance.survived;

    public int Caught => instance.caught;

    public int Tagged => instance.tagged;

    public int ReportCount => instance.recent.Count;

    public Report Last => ReportAt(0);

    public float TodaySeconds => DaySeconds(0);

    public int TodayBests
    {
        get
        {
            int? num = ComputeStatsValue(GetToString(DateTime.Now));
            if (num.HasValue)
            {
                int valueOrDefault = num.GetValueOrDefault();

                return instance.dayBests[valueOrDefault];
            }

            return 0;
        }
    }

    public float TodayTop
    {
        get
        {
            int? num = ComputeStatsValue(GetToString(DateTime.Now));
            if (num.HasValue)
            {
                int valueOrDefault = num.GetValueOrDefault();

                return instance.dayTop[valueOrDefault];
            }

            return 0f;
        }
    }

    public event Action<Report> Reported
    {

        add
        {
            Action<Report> action = callback;
            Action<Report> action2;
            do
            {
                action2 = action;
                Action<Report> value2 = (Action<Report>)Combine(action2, value);
                action = Interlocked.CompareExchange(ref callback, value2, action2);
            } while ((object)action != action2);
        }

        remove
        {
            Action<Report> action = callback;
            Action<Report> action2;
            do
            {
                action2 = action;
                Action<Report> value2 = (Action<Report>)Remove(action2, value);
                action = Interlocked.CompareExchange(ref callback, value2, action2);
            } while ((object)action != action2);
        }
    }

    public void Tick(float now, float dt, float speed, bool inAir, bool movedByUs, bool counts = true)
    {
        if (movedByUs || dt <= 0f || dt > 0.25f || speed > 25f)
        {
            speed = 0f;
        }

        if (SlowMo.Active || !counts)
        {
            RunGoing = false;
        }

        if ((speed > 0.8f && !SlowMo.Active) & counts)
        {
            int index = AddResult();
            instance.totalSeconds      += dt;
            instance.daySeconds[index] += dt;
            instance.distance          += speed * dt;
            if (inAir)
            {
                instance.airSeconds += dt;
            }

            if (speed > instance.topSpeed)
            {
                instance.topSpeed = speed;
            }

            if (speed > instance.dayTop[index])
            {
                instance.dayTop[index] = speed;
            }

            isEnabled = true;
        }

        if (now >= elapsedTime5)
        {
            elapsedTime5              = now + 0.1f;
            floatArray[selectedIndex] = speed;
            selectedIndex             = (selectedIndex + 1) % 100;
            if (RunGoing)
            {
                items.Add(speed);
                if (inAir)
                {
                    selectedIndex2++;
                }

                if (items.Count > 6000)
                {
                    RunGoing = false;
                }
            }
        }

        if (isEnabled && now >= elapsedTime4)
        {
            elapsedTime4 = now + 20f;
            Save();
        }
    }

    public void BeginRun(string name, string kind)
    {
        RunGoing     = !SlowMo.Active;
        displayText2 = name ?? "";
        displayText3 = kind ?? "";
        items.Clear();
        selectedIndex2 = 0;
    }

    public void CancelRun() => RunGoing = false;

    public Report EndRun(string result, float time, float best, bool newBest, int score = -1, int bestScore = -1, int medal = -1)
    {
        if (!RunGoing)
        {
            return null;
        }

        RunGoing = false;
        Report report = new()
        {
                name      = displayText2,
                kind      = displayText3,
                day       = GetToString(DateTime.Now),
                result    = result ?? "",
                time      = time,
                best      = best,
                newBest   = newBest,
                score     = score,
                bestScore = bestScore,
                medal     = medal,
        };

        int count = items.Count;
        if (count > 0)
        {
            float num = 0f;
            foreach (float item in items)
            {
                num        += item;
                report.top =  Mathf.Max(report.top, item);
            }

            report.average = num            / count;
            report.air     = selectedIndex2 / (float)count;
            report.speeds  = GetCount(items, 48);
        }

        report.tip = GetKind(report, items);
        instance.recent.Insert(0, report);
        if (instance.recent.Count > 12)
        {
            instance.recent.RemoveRange(12, instance.recent.Count - 12);
        }

        instance.runs++;
        if (newBest)
        {
            instance.bests++;
            instance.dayBests[AddResult()]++;
        }

        Save();
        try
        {
            callback?.Invoke(report);
        }
        catch (Exception ex)
        {
            LogWarning(BuildStatsText("Training: ", ex != null ? GetToString2(ex) : null));
        }

        return report;
    }

    private static float[] GetCount(List<float> inputListFloat, int inputIndex)
    {
        float[] array = new float[inputIndex];
        int     count = inputListFloat.Count;
        for (int i = 0; i < inputIndex; i++)
        {
            int   num  = i * count / inputIndex;
            int   num2 = Mathf.Max(num + 1, (i + 1) * count / inputIndex);
            float num3 = 0f;
            int   num4 = 0;
            for (int j = num; j < num2 && j < count; j++)
            {
                num3 += inputListFloat[j];
                num4++;
            }

            array[i] = num4 > 0 ? num3 / num4 : 0f;
        }

        return array;
    }

    private static string GetKind(Report inputReport, List<float> inputListFloat)
    {
        if (AreEqual(inputReport.kind, "tag"))
        {
            if (GetIndexOf(inputReport.name, "away", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (!inputReport.newBest && !StartsWith(inputReport.result, "Survived", StringComparison.OrdinalIgnoreCase))
                {
                    return "They aim where you're going: change direction just before they reach you";
                }

                return "You got away. Try a harder skill or another bot";
            }

            if (!StartsWith(inputReport.result, "Tagged", StringComparison.OrdinalIgnoreCase))
            {
                return "Cut them off: go where they're heading, not where they are";
            }

            return "Caught. Try harder runners, or two at once";
        }

        int count = inputListFloat.Count;
        int num   = 0;
        int num2  = 0;
        int num3  = 0;
        for (int i = 10; i < count; i++)
        {
            if (inputListFloat[i] >= 1.5f)
            {
                num2 = 0;

                continue;
            }

            num3++;
            if (++num2 == 4)
            {
                num++;
            }
        }

        float num4 = count            > 10 ? num3 / (float)(count - 10) : 0f;
        bool  flag = inputReport.time > 0f && inputReport.score < 0;
        if (inputReport.newBest & flag && inputReport.best > 0f)
        {
            return BuildStatsText2("New best by ", (inputReport.best - inputReport.time).ToString("0.00", GetInvariantCulture()), " s. Go again while it's fresh");
        }

        if (!inputReport.newBest)
        {
            if (flag && inputReport.best > 0f && inputReport.time - inputReport.best <= Mathf.Max(0.3f, inputReport.best * 0.05f))
            {
                return BuildStatsText2("Only ", (inputReport.time - inputReport.best).ToString("0.00", GetInvariantCulture()), " s off your best. One clean run beats it");
            }

            if (num >= 2)
            {
                return BuildStatsText2("You nearly stopped ", num.ToString(), " times. Look for where you go next before you land");
            }

            if (num4 <= 0.25f)
            {
                if (AreDifferent(inputReport.kind, "targets") && inputReport.air < 0.3f && inputReport.average < 5f)
                {
                    return "Mostly on the ground. Push off trunks and branches to stay in the air: it's faster";
                }

                if (inputReport.top > 0f && inputReport.top > inputReport.average * 2.2f)
                {
                    return "Good top speed, but you lose it. Keep swinging through the turns";
                }

                if (inputReport.average < 3.5f)
                {
                    return "Bigger swings: reach further forward and push back harder with each arm";
                }

                return "Clean run. Now try it without slowing down anywhere";
            }

            return BuildStatsText(num == 1 ? "You nearly stopped once" : BuildStatsText2("You were slow for ", Mathf.RoundToInt(num4 * 100f).ToString(), "% of it"), ". Look for where you go next before you land");
        }

        return "New best. Go again while it's fresh";
    }

    public void AddJump()
    {
        if (!SlowMo.Active)
        {
            instance.jumps++;
            isEnabled = true;
        }
    }

    public void AddTarget()
    {
        if (!SlowMo.Active)
        {
            instance.targets++;
            isEnabled = true;
        }
    }

    public void AddRound(bool survived)
    {
        if (!SlowMo.Active)
        {
            if (survived)
            {
                instance.survived++;
            }

            isEnabled = true;
        }
    }

    public void AddCatch()
    {
        if (!SlowMo.Active)
        {
            instance.caught++;
            isEnabled = true;
        }
    }

    public void AddTagged()
    {
        if (!SlowMo.Active)
        {
            instance.tagged++;
            isEnabled = true;
        }
    }

    public Report ReportAt(int i)
    {
        if (i >= 0 && i < instance.recent.Count)
        {
            return instance.recent[i];
        }

        return null;
    }

    public float DaySeconds(int daysAgo)
    {
        int? num = ComputeStatsValue(GetToString(DateTime.Now.AddDays(-daysAgo)));
        if (num.HasValue)
        {
            int valueOrDefault = num.GetValueOrDefault();

            return instance.daySeconds[valueOrDefault];
        }

        return 0f;
    }

    public int BestsSince(int days)
    {
        int num = 0;
        for (int i = 0; i < days; i++)
        {
            int? num2 = ComputeStatsValue(GetToString(DateTime.Now.AddDays(-i)));
            if (num2.HasValue)
            {
                int valueOrDefault = num2.GetValueOrDefault();
                num += instance.dayBests[valueOrDefault];
            }
        }

        return num;
    }

    public static string DayName(int daysAgo)
    {
        if (daysAgo != 0)
        {
            return GetToUpperInvariant(DateTime.Now.AddDays(-daysAgo).ToString("ddd", GetInvariantCulture()));
        }

        return "TODAY";
    }

    public float WatchSpeed(int i) => floatArray[((selectedIndex - 1 - i) % 100 + 100) % 100];

    public static string Duration(float seconds)
    {
        int num = Mathf.FloorToInt(seconds);
        if (num < 60)
        {
            return BuildStatsText(num.ToString(), " s");
        }

        int num2 = num / 60;
        if (num2 < 60)
        {
            return BuildStatsText(num2.ToString(), " min");
        }

        return BuildStatsText3((num2 / 60).ToString(), " h ", (num2 % 60).ToString("00"), " min");
    }

    private static string GetToString(DateTime inputDateTime) => inputDateTime.ToString("yyyy-MM-dd", GetInvariantCulture());

    private int? ComputeStatsValue(string inputText)
    {
        int num = instance.days.LastIndexOf(inputText);
        if (num < 0)
        {
            return null;
        }

        return num;
    }

    private int AddResult()
    {
        string text  = GetToString(DateTime.Now);
        int    count = instance.days.Count;
        if (count <= 0 || !AreEqual(instance.days[count - 1], text))
        {
            instance.days.Add(text);
            instance.daySeconds.Add(0f);
            instance.dayBests.Add(0);
            instance.dayTop.Add(0f);
            if (instance.days.Count > 60)
            {
                instance.days.RemoveAt(0);
                instance.daySeconds.RemoveAt(0);
                instance.dayBests.RemoveAt(0);
                instance.dayTop.RemoveAt(0);
            }

            return instance.days.Count - 1;
        }

        return count - 1;
    }

    public void Save()
    {
        isEnabled = false;
        try
        {
            WriteAllText(displayText, GetToJson(instance, true));
        }
        catch (Exception exception)
        {
            LogWarning(BuildStatsText("Training: stats could not save: ", GetMessage(exception)));
        }
    }

    private static Delegate Combine(Delegate inputDelegate, Delegate inputDelegate2) => Delegate.Combine(inputDelegate, inputDelegate2);

    private static Delegate Remove(Delegate inputDelegate, Delegate inputDelegate2) => Delegate.Remove(inputDelegate, inputDelegate2);

    private static string Combine2(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static string ReadAllText(string inputText) => File.ReadAllText(inputText);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildStatsText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static string GetToString2(object inputInput) => inputInput.ToString();

    private static bool AreEqual(string inputText, string inputText2) => inputText == inputText2;

    private static int GetIndexOf(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.IndexOf(inputText2, inputStringComparison);

    private static bool StartsWith(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.StartsWith(inputText2, inputStringComparison);

    private static CultureInfo GetInvariantCulture() => CultureInfo.InvariantCulture;

    private static string BuildStatsText2(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static bool AreDifferent(string inputText, string inputText2) => inputText != inputText2;

    private static string GetToUpperInvariant(string inputText) => inputText.ToUpperInvariant();

    private static string BuildStatsText3(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static string GetToJson(object inputInput, bool inputEnabled) => JsonUtility.ToJson(inputInput, inputEnabled);

    private static void WriteAllText(string inputText, string inputText2) => File.WriteAllText(inputText, inputText2);

    [Serializable]
    public sealed class Report
    {
        public string name = "";

        public string kind = "";

        public string day = "";

        public string result = "";

        public string tip = "";

        public float time = -1f;

        public float best = -1f;

        public int score = -1;

        public int bestScore = -1;

        public bool newBest;

        public int medal = -1;

        public float top;

        public float average;

        public float air;

        public float[] speeds = new float[0];
    }

    [Serializable]
    private sealed class StatsHelper
    {
        public float totalSeconds;

        public float topSpeed;

        public float distance;

        public float airSeconds;

        public int jumps;

        public int targets;

        public int runs;

        public int bests;

        public int survived;

        public int caught;

        public int tagged;

        public List<string> days = new();

        public List<float> daySeconds = new();

        public List<int> dayBests = new();

        public List<float> dayTop = new();

        public List<Report> recent = new();
    }
}