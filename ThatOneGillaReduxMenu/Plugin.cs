using BepInEx;
using MasaGilla;
using UnityEngine;

namespace ThatOneGillaReduxMenu
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class Plugin : BaseUnityPlugin
    {
        public static Menu MenuInstance;
        void Awake()
        {
            GameObject.DontDestroyOnLoad(this);
            new HarmonyLib.Harmony(PluginInfo.GUID).PatchAll();
        }
    }
}
