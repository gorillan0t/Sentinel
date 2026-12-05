using System;
using BepInEx.Configuration;
using UnityEngine;

namespace Sentinel;

public static class CamHost
{

    public const string Version = "0.5.0";

    public static Func<bool> Allowed = () => false;

    public static string Label = "CAMERA MOD";

    public static CamRig Attach(GameObject host, ConfigFile config)
    {
        CamRig camRig = host.AddComponent<CamRig>();
        camRig.Init(new CamSettings(config));
        host.AddComponent<CamDevice>().Init(camRig);

        return camRig;
    }

    [Serializable]
    private sealed class CamHostCallbackState
    {
        public static readonly CamHostCallbackState instance = new();

        internal bool GetFalse() => false;
    }
}