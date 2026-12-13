using GorillaLocomotion;
using HarmonyLib;
using ThatOneGillaReduxMenu;
using UnityEngine;

namespace MasaGilla.Patches
{
    [HarmonyPatch(typeof(Player), "Update")]
    class SetupPatch
    {
        static void Prefix()
        {
            if (Plugin.MenuInstance == null)
            {
                Plugin.MenuInstance = new GameObject().AddComponent<Menu>();
                GameObject.DontDestroyOnLoad(Plugin.MenuInstance);
            }
        }
    }
}
