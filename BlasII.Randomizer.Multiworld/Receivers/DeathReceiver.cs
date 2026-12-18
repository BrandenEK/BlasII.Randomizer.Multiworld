using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using BlasII.ModdingAPI;
using Il2CppTGK.Game;
using Il2CppTGK.Game.Components.Health;

namespace BlasII.Randomizer.Multiworld.Receivers;

/// <summary>
/// Handles receiving deathlink packets from the server
/// </summary>
internal class DeathReceiver
{
    /// <summary>
    /// Kills the player
    /// </summary>
    public void OnReceiveDeath(DeathLink deathlink)
    {
        ModLog.Info($"Receiving deathlink from {deathlink.Source}");

        var health = CoreCache.PlayerSpawn.PlayerInstance?.GetComponent<HealthComponent>();

        if (health == null)
        {
            ModLog.Error("Failed to find player health component");
            return;
        }

        health.Kill();
    }
}
