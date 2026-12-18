using BlasII.ModdingAPI;
using HarmonyLib;
using Il2CppTGK.Game.Managers;

namespace BlasII.Randomizer.Multiworld.Features.Deathlink;

[HarmonyPatch(typeof(DeathSequenceManager), nameof(DeathSequenceManager.OnPlayerDead))]
class DeathSequenceManager_OnPlayerDead_Patch
{
    public static void Postfix()
    {
        ModLog.Info("Player has been killed");
        Main.Multiworld.DeathlinkHandler.OnPlayerKilled();
    }
}
