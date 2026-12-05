using System;
using Object = UnityEngine.Object;

internal static class PracticeLobbyPolicy
{

    internal static Func<bool> valueProvider = () => false;

    public static bool IsAvailable { get; set; }

    public static bool GetFalse
    {
        get
        {
            if (IsAvailable)
            {
                return false;
            }

            try
            {
                if (!valueProvider())
                {
                    return false;
                }

                NetworkSystem instance = NetworkSystem.Instance;
                if (!AreEqual(instance, null) && GetInRoom(instance))
                {
                    if (GetSessionIsPrivate(instance))
                    {
                        return true;
                    }

                    return GetIndexOf(GetGameModeString(instance) ?? "", "MODDED", StringComparison.OrdinalIgnoreCase) >= 0;
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    public static string DisplayText
    {
        get
        {
            if (IsAvailable)
            {
                return "Public lobby · off";
            }

            try
            {
                NetworkSystem instance = NetworkSystem.Instance;
                if (AreEqual(instance, null) || !GetInRoom(instance))
                {
                    return "Offline";
                }

                if (!GetSessionIsPrivate(instance))
                {
                    if (GetIndexOf(GetGameModeString(instance) ?? "", "MODDED", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        return "Public lobby · off";
                    }

                    return "Modded lobby";
                }

                return "Private room";
            }
            catch (Exception)
            {
                return "Unknown lobby · off";
            }
        }
    }

    private static bool AreEqual(Object inputUnityObject, Object inputUnityObject2) => inputUnityObject == inputUnityObject2;

    private static bool GetInRoom(NetworkSystem inputNetworkSystem) => inputNetworkSystem.InRoom;

    private static bool GetSessionIsPrivate(NetworkSystem inputNetworkSystem) => inputNetworkSystem.SessionIsPrivate;

    private static string GetGameModeString(NetworkSystem inputNetworkSystem) => inputNetworkSystem.GameModeString;

    private static int GetIndexOf(string inputText, string inputText2, StringComparison inputStringComparison) => inputText.IndexOf(inputText2, inputStringComparison);

    [Serializable]
    private sealed class PracticeLobbyPolicyCallbackState
    {
        public static readonly PracticeLobbyPolicyCallbackState instance = new();

        internal bool GetFalse() => false;
    }
}