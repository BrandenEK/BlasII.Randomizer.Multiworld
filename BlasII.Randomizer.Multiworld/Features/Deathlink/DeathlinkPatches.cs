using BlasII.ModdingAPI;
using HarmonyLib;
using Il2CppTGK.Game.Managers;

namespace BlasII.Randomizer.Multiworld.Features.Deathlink;

[HarmonyPatch(typeof(GuiltManager), nameof(GuiltManager.OnPlayerDead))]
class GuiltManager_OnPlayerDead_Patch
{
    public static bool Prefix()
    {
        if (Main.Multiworld.DeathlinkHandler.CurrentStatus == DeathlinkStatus.Killing)
        {
            Main.Multiworld.DeathlinkHandler.ResetStatus();
            return false;
        }

        ModLog.Info("Player has been killed");
        Main.Multiworld.DeathlinkHandler.SendDeathLink();
        return true;
    }
}
