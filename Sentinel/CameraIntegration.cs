using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace Sentinel;

public sealed class CameraIntegration : MonoBehaviour
{
    private GameObject cameraRoot;
    private float      nextStartAttempt;

    internal static bool Enabled => Cfg.CameraEnabled?.Value == true;

    private void Update()
    {
        if (!Enabled)
        {
            StopCamera();

            return;
        }

        if (cameraRoot != null || Time.unscaledTime < nextStartAttempt)
        {
            return;
        }

        nextStartAttempt = Time.unscaledTime + 5f;

        try
        {
            CamHost.Allowed = () => Enabled;
            cameraRoot      = new GameObject("Sentinel Camera");
            cameraRoot.transform.SetParent(transform, false);

            string configPath = Path.Combine(Paths.ConfigPath, "SentinelCamera.cfg");
            CamHost.Attach(cameraRoot, new ConfigFile(configPath, true));
            nextStartAttempt = 0f;
        }
        catch (Exception exception)
        {
            StopCamera();
            Debug.LogWarning($"Sentinel camera could not start: {exception.Message}");
        }
    }

    private void OnDisable() => StopCamera();

    private void OnDestroy() => StopCamera();

    private void StopCamera()
    {
        if (cameraRoot == null)
        {
            return;
        }

        cameraRoot.SetActive(false);
        Destroy(cameraRoot);
        cameraRoot = null;
    }
}