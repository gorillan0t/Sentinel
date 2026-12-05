using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using GorillaLocomotion;
using Sky;
using UnityEngine;
using Logger = BepInEx.Logging.Logger;

namespace Sentinel;

public sealed class SkyIntegration : MonoBehaviour
{
    private ManualLogSource log;
    private float           nextStartAttempt;
    private GameObject      skyRoot;

    internal static bool Enabled => Cfg.SkyEnabled?.Value == true;

    private void Update()
    {
        if (!Enabled)
        {
            StopSky();

            return;
        }

        if (skyRoot                            != null || Time.unscaledTime < nextStartAttempt ||
            GorillaTagger.Instance?.mainCamera == null || GTPlayer.Instance == null)
        {
            return;
        }

        nextStartAttempt = Time.unscaledTime + 5f;

        try
        {
            log ??= Logger.CreateLogSource("Sentinel Sky");

            string imageFolder = Path.Combine(Paths.ConfigPath, "SentinelSky");
            Directory.CreateDirectory(imageFolder);

            string helpFile = Path.Combine(imageFolder, "Put sky pictures here.txt");
            if (!File.Exists(helpFile))
            {
                File.WriteAllText(helpFile,
                        "Put .png or .jpg pictures here and use F8 to choose a sky.\r\n" +
                        "A panorama that is twice as wide as it is tall works best.\r\n");
            }

            skyRoot = new GameObject("Sentinel Sky");
            skyRoot.transform.SetParent(transform, false);

            string   configPath = Path.Combine(Paths.ConfigPath, "SentinelSky.cfg");
            Settings settings   = new(new ConfigFile(configPath, true));
            Changer  changer    = skyRoot.AddComponent<Changer>();
            changer.Init(settings, imageFolder, log);
            skyRoot.AddComponent<Sky.PcMenu>().Init(changer, settings);
            nextStartAttempt = 0f;
        }
        catch (Exception exception)
        {
            StopSky();
            Debug.LogWarning($"Sentinel sky could not start: {exception.Message}");
        }
    }

    private void OnDisable() => StopSky();

    private void OnDestroy()
    {
        StopSky();

        if (log != null)
        {
            Logger.Sources.Remove(log);
            log = null;
        }
    }

    private void StopSky()
    {
        if (skyRoot == null)
        {
            return;
        }

        Destroy(skyRoot);
        skyRoot = null;
    }
}