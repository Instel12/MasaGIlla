using BepInEx;
using MasaGilla;
using UnityEngine;
using ConeLoader;

namespace MasaGilla
{
    [ConeMod(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class Plugin : ConeModBase
    {
        public static Menu MenuInstance;
        public override void OnInitialize()
        {
            new HarmonyLib.Harmony(PluginInfo.GUID).PatchAll();
        }
    }
}
