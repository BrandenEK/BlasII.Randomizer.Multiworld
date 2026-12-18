using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using BlasII.Randomizer.Multiworld.Models;

namespace BlasII.Randomizer.Multiworld.Features.Deathlink;

internal class DeathlinkHandler
{
    private readonly ServerConnection _connection;

    private DeathLinkService _service = null;

    public DeathlinkHandler(ServerConnection connection)
    {
        _connection = connection;
        _connection.OnConnect += OnConnect;
        _connection.OnDisconnect += OnDisconnect;
    }

    private void OnConnect(LoginResult login)
    {
        if (login is not LoginSuccessful success)
            return;

        // Also check the setting

        _service = _connection.Session.CreateDeathLinkService();
        _service.OnDeathLinkReceived += 
    }

    private void OnDisconnect()
    {
        _service = null;
    }
}
