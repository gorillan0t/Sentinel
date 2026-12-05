using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Training;

public sealed class Routes
{
    public const int Count = 3;

    public readonly string Folder;

    private readonly RouteData[] routeDataArray = new RouteData[3];

    public Routes(string inputText)
    {
        Folder = inputText;
        try
        {
            CreateDirectory(inputText);
        }
        catch (Exception exception)
        {
            LogWarning(BuildRoutesText2("Training: can't make ", inputText, ": ", GetMessage(exception)));
        }

        for (int i = 0; i < 3; i++)
        {
            routeDataArray[i] = ComputeRoutesValue(i);
        }
    }

    public RouteData this[int slot] => routeDataArray[Mathf.Clamp(slot, 0, 2)];

    private string BuildRoutesText(int inputIndex) => Combine(Folder, BuildRoutesText3("route", (inputIndex + 1).ToString(), ".json"));

    public string GhostPath(int slot, string kind)
    {
        string   folder = Folder;
        string[] array  = new string[5];
        array[0] = "route";
        array[1] = (slot + 1).ToString();
        array[2] = "-";
        array[3] = kind;
        array[4] = ".ghost";

        return Combine(folder, Concat(array));
    }

    private RouteData ComputeRoutesValue(int inputIndex)
    {
        try
        {
            string capturedDisplayText = BuildRoutesText(inputIndex);
            if (GetExists(capturedDisplayText))
            {
                RouteData routeData = JsonUtility.FromJson<RouteData>(ReadAllText(capturedDisplayText));
                if (routeData != null)
                {
                    RouteData routeData2 = routeData;
                    if (routeData2.checkpoints == null)
                    {
                        routeData2.checkpoints = new List<Vector3>();
                    }

                    routeData2 = routeData;
                    if (routeData2.targets == null)
                    {
                        routeData2.targets = new List<Vector3>();
                    }

                    routeData2 = routeData;
                    if (routeData2.hoops == null)
                    {
                        routeData2.hoops = new List<Vector3>();
                    }

                    routeData2 = routeData;
                    if (routeData2.hoopYaws == null)
                    {
                        routeData2.hoopYaws = new List<float>();
                    }

                    routeData2 = routeData;
                    if (routeData2.bestSplits == null)
                    {
                        routeData2.bestSplits = new List<float>();
                    }

                    routeData2 = routeData;
                    if (routeData2.lastSplits == null)
                    {
                        routeData2.lastSplits = new List<float>();
                    }

                    return routeData;
                }
            }
        }
        catch (Exception exception2)
        {
            LogWarning(BuildRoutesText2("Training: route ", (inputIndex + 1).ToString(), " could not load: ", GetMessage(exception2)));
        }

        return new RouteData();
    }

    public void Save(int slot)
    {
        try
        {
            WriteAllText(BuildRoutesText(slot), GetToJson(this[slot], true));
        }
        catch (Exception exception)
        {
            LogWarning(BuildRoutesText2("Training: route ", (slot + 1).ToString(), " could not save: ", GetMessage(exception)));
        }
    }

    public void Clear(int slot)
    {
        routeDataArray[slot] = new RouteData();
        Save(slot);
        DeleteGhosts(slot);
    }

    public void DeleteGhosts(int slot)
    {
        string[] array = new string[4] { "best", "last", "bestlap", "lastlap", };
        foreach (string kind in array)
        {
            try
            {
                SetDelete(GhostPath(slot, kind));
            }
            catch (Exception) { }
        }
    }

    private static DirectoryInfo CreateDirectory(string inputText) => Directory.CreateDirectory(inputText);

    private static string GetMessage(Exception inputException) => inputException.Message;

    private static string BuildRoutesText2(string inputText, string inputText2, string inputText3, string inputText4) => inputText + inputText2 + inputText3 + inputText4;

    private static void LogWarning(object inputInput) => Debug.LogWarning(inputInput);

    private static string BuildRoutesText3(string inputText, string inputText2, string inputText3) => inputText + inputText2 + inputText3;

    private static string Combine(string inputText, string inputText2) => Path.Combine(inputText, inputText2);

    private static string Concat(string[] inputStringArray) => string.Concat(inputStringArray);

    private static bool GetExists(string inputText) => File.Exists(inputText);

    private static string ReadAllText(string inputText) => File.ReadAllText(inputText);

    private static string GetToJson(object inputInput, bool inputEnabled) => JsonUtility.ToJson(inputInput, inputEnabled);

    private static void WriteAllText(string inputText, string inputText2) => File.WriteAllText(inputText, inputText2);

    private static void SetDelete(string inputText) => File.Delete(inputText);
}