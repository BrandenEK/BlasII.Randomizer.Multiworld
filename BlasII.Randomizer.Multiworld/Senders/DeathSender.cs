using BlasII.Randomizer.Multiworld.Models;

namespace BlasII.Randomizer.Multiworld.Senders;

/// <summary>
/// Handles sending deathlink packets to the server
/// </summary>
public class DeathSender
{
    private readonly ServerConnection _connection;

    /// <summary>
    /// Initializes a new DeathSender
    /// </summary>
    public DeathSender(ServerConnection connection)
    {
        _connection = connection;
    }

    /// <summary>
    /// Sends a deathlink packet to the server
    /// </summary>
    public void Send()
    {
        if (!_connection.Connected)
            return;

        // Get service and call SendDeathLink();
    }
}
