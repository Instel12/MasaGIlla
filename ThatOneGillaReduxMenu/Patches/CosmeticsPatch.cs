using HarmonyLib;

namespace MasaGilla.Patches
{
    [HarmonyPatch(typeof(Cosmetics), nameof(Cosmetics.TakeOffUnowned))]
    class CosmeticsPatch
    {
    }
}
