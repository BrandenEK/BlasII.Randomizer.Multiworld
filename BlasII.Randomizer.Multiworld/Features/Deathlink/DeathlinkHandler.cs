using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Helpers;
using BlasII.Randomizer.Multiworld.Models;
using Il2CppTGK.Game;
using Il2CppTGK.Game.Components.Health;

namespace BlasII.Randomizer.Multiworld.Features.Deathlink;

internal class DeathlinkHandler
{
    private readonly ServerConnection _connection;

    private DeathLinkService _service = null;

    public DeathlinkStatus CurrentStatus { get; private set; } = DeathlinkStatus.Alive;

    public DeathlinkHandler(ServerConnection connection)
    {
        _connection = connection;
        _connection.OnConnect += OnConnect;
    }

    public void OnUpdate()
    {
        var window = CoreCache.UIManager.ObtainForemostWindow();

        if (!SceneHelper.GameSceneLoaded || Main.Multiworld.InputHandler.InputBlocked || window?.name != "InGameWindow_prefab(Clone)")
            return;

        if (CurrentStatus == DeathlinkStatus.Queued)
        {
            CurrentStatus = DeathlinkStatus.Killing;
            KillPlayer();
        }
    }

    private void OnConnect(LoginResult login)
    {
        _service?.OnDeathLinkReceived -= OnReceiveDeath;
        _service = null;

        if (login is not LoginSuccessful success)
            return;

        if (!ENABLE_DL)
            return;

        _service = _connection.Session.CreateDeathLinkService();
        _service.OnDeathLinkReceived += OnReceiveDeath;
        _service.EnableDeathLink();
    }

    public void OnPlayerKilled()
    {
        if (CurrentStatus == DeathlinkStatus.Alive)
        {
            SendDeathLink();
            return;
        }

        if (CurrentStatus == DeathlinkStatus.Killing)
        {
            CurrentStatus = DeathlinkStatus.Alive;
            return;
        }
    }

    public void SendDeathLink()
    {
        if (!ENABLE_DL)
            return;

        if (!_connection.Connected || _service == null)
            return;

        ModLog.Info("Sending deathlink packet");
        _service.SendDeathLink(new DeathLink(_connection.ConnectionInfo.Name));
    }

    private void OnReceiveDeath(DeathLink deathlink)
    {
        ModLog.Info($"Receiving deathlink from {deathlink.Source}");
        CurrentStatus = DeathlinkStatus.Queued;
    }

    private void KillPlayer()
    {
        ModLog.Info("Killing player");
        var health = CoreCache.PlayerSpawn.PlayerInstance?.GetComponent<HealthComponent>();

        if (health == null)
        {
            ModLog.Error("Failed to find player health component");
            return;
        }

        health.Kill();
    }

    private const bool ENABLE_DL = true;
}
