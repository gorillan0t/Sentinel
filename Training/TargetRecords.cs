using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Training;

public sealed class TargetRecords
{

    private readonly string displayText;

    private readonly TargetRecordsHelper instance = new();

    public TargetRecords(string inputText, string inputText2 = "targets.json")
    {
        displayText = Combine(inputText, inputText2);
        try
        {
            if (GetExists(displayText))
            {
                instance = JsonUtility.FromJson<TargetRecordsHelper>(ReadAllText(displayText)) ?? new TargetRecordsHelper();
            }
        }
        catch (Exception exception)
        {
            LogWarning(BuildTargetRecordsText("Training: target records could not load: ", GetMessage(exception)));
        }

        TargetRecordsHelper field = instance;
        if (field.keys == null)
        {
            field.keys = new List<string>();
        }

        field = instance;
        if (field.values == null)
        {
            field.values = new List<float>();
        }
    }

    public float Get(string key)
    {
        int num = instance.keys.IndexOf(key);
        if (num >= 0 && num < instance.values.Count)
        {
            return instance.values[num];
        }

        return 0f;
    }

    public void Set(string key, float value)
    {
        int num = instance.keys.IndexOf(key);
        if (num >= 0 && num < instance.values.Count)
        {
            instance.values[num] = value;
        }
        else
        {
            instance.keys.Add(key);
            instance.values.Add(value);
        }

        UpdateTargetRecordsState();
    }

    public IEnumerable<KeyValuePair<string, float>> Entries()
    {
        for (int i = 0; i < instance.keys.Count && i < instance.values.Count; i++)
        {
            yield return new KeyValuePair<string, float>(instance.keys[i], instance.values[i]);
        }
    }

    public void RemoveContaining(string part)
    {
        bool flag = false;
        for (int num = instance.keys.Count - 1; num >= 0; num--)
        {
            if (GetIndexOf(instance.keys[num], part, StringComparison.Ordinal) >= 0)
            {
                instance.keys.RemoveAt(num);
                if (num < instance.values.Count)
                {
                    instance.values.RemoveAt(num);
                }

                flag = true;
            }
        }

        if (flag)
        {
            UpdateTargetRecordsState();
        }
    }

    private void UpdateTargetRecordsState()
    {
        try
        {
            WriteAllText(displayText, GetToJson(instance, true));
        }
        catch (Exception exception)
        {
            LogWarning(BuildTargetRecordsText("Training: target records could not save: ", GetMessage(exception)));
        }
    }

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static string ReadAllText(string inputText) => File.ReadAllText(inputText);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildTargetRecordsText(string inputText, string inputText2) => inputText + inputText2;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static int GetIndexOf(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.IndexOf(inputText2, inputStringComparison);

    private static string GetToJson(object inputInput, bool inputEnabled) => JsonUtility.ToJson(inputInput, inputEnabled);

    private static void WriteAllText(string inputText, string inputText2) => File.WriteAllText(inputText, inputText2);

    [Serializable]
    private sealed class TargetRecordsHelper
    {
        public List<string> keys = new();

        public List<float> values = new();
    }
}