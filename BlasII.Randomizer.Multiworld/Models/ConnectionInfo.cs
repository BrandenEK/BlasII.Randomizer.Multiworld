
namespace BlasII.Randomizer.Multiworld.Models;

/// <summary>
/// Data for connecting to the AP server
/// </summary>
public class ConnectionInfo(string server, string name, string password, bool enableDeathlink)
{
    /// <summary>
    /// The server IP address
    /// </summary>
    public string Server { get; } = server;

    /// <summary>
    /// The player name for the slot
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// The optional password for the room
    /// </summary>
    public string Password { get; } = password;

    /// <summary>
    /// Whether deathlink is enabled for this player
    /// </summary>
    public bool EnableDeathlink { get; } = enableDeathlink;

    /// <summary>
    /// Formats the connection info
    /// </summary>
    public override string ToString()
    {
        string password = string.IsNullOrEmpty(Password) ? string.Empty : $" [{Password}]";

        return $"Connection details to {Server} as {Name}{password} deathlink={EnableDeathlink}";
    }
}
