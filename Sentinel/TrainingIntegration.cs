using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using GorillaLocomotion;
using Training;
using UnityEngine;
using Logger = BepInEx.Logging.Logger;

namespace Sentinel;

[DefaultExecutionOrder(-100)]
public sealed class TrainingIntegration : MonoBehaviour
{
    private ManualLogSource log;
    private float           nextStartAttempt;
    private GameObject      trainingRoot;

    internal static bool Enabled => Cfg.TrainingEnabled?.Value == true;

    private void Awake()
    {
        log                               = Logger.CreateLogSource("Sentinel Training");
        PracticeLobbyPolicy.valueProvider = () => Enabled;
        Drills.ShortcutAllowed            = ShortcutAllowed;
        PracticeTheme.valueProvider2      = () => Theme.Main;
        PracticeTheme.valueProvider3      = () => Theme.Soft;
        PracticeTheme.valueProvider4      = () => Cfg.Sounds?.Value == true;
    }

    private void Update()
    {
        if (!Enabled || !PracticeLobbyPolicy.GetFalse)
        {
            StopTraining();

            return;
        }

        if (trainingRoot                       != null || Time.unscaledTime < nextStartAttempt ||
            GorillaTagger.Instance?.mainCamera == null || GTPlayer.Instance == null)
        {
            return;
        }

        nextStartAttempt = Time.unscaledTime + 5f;

        try
        {
            trainingRoot = new GameObject("Sentinel Training");
            trainingRoot.transform.SetParent(transform, false);

            string  configPath = Path.Combine(Paths.ConfigPath, "com.sentinel.training.cfg");
            Trainer trainer    = trainingRoot.AddComponent<Trainer>();
            trainer.Init(new Settings(new ConfigFile(configPath, true)),
                    Path.Combine(Paths.ConfigPath, "TrainingMod"), log);

            trainingRoot.AddComponent<Tablet>().Init(trainer);
            nextStartAttempt = 0f;
        }
        catch (Exception exception)
        {
            StopTraining();
            log.LogWarning($"Training could not start: {exception.Message}");
        }
    }

    private void OnDisable() => StopTraining();

    private void OnDestroy()
    {
        StopTraining();

        if (log != null)
        {
            Logger.Sources.Remove(log);
            log = null;
        }
    }

    private bool ShortcutAllowed(int button)
    {
        if (!Enabled || RingMenu.IsOpen || Tablet.IsOut || PcMenu.IsOpen)
        {
            return false;
        }

        if (button != 2 && button != 3)
        {
            return true;
        }

        if (button == Cfg.OpenBtn.Value || button == Cfg.CloseBtn.Value)
        {
            return false;
        }

        Trainer trainer = trainingRoot != null ? trainingRoot.GetComponent<Trainer>() : null;

        return trainer == null || button != trainer.S.Button.Value;
    }

    private void StopTraining()
    {
        if (trainingRoot == null)
        {
            return;
        }

        trainingRoot.SetActive(false);
        Destroy(trainingRoot);
        trainingRoot = null;
    }
}