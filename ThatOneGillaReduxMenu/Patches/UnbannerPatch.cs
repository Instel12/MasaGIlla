using System.Collections.Generic;
using System;
using HarmonyLib;
using PlayFab;
using PlayFab.ClientModels;
using System.IO;
using BepInEx;

namespace ThatOneGillaReduxMenu.Patches
{
    [HarmonyPatch(typeof(PlayFabClientAPI), nameof(PlayFabClientAPI.LoginWithCustomID))]
    class UnbannerPatch
    {
        static void Prefix(LoginWithCustomIDRequest request, Action<LoginResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
        {
            string directory = Path.Combine(Paths.GameRootPath, "ThatOneGillaReduxMenu");
            string filePath = Path.Combine(directory, "CustomID.txt");

            Directory.CreateDirectory(directory);

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, Guid.NewGuid().ToString());
            }

            string id = File.ReadAllText(filePath).Trim();
            request.CustomId = id;
        }
    }
}
