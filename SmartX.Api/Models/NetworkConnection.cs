
namespace SmartX.Api.Models;

// Represents a wireless connection between two mesh network nodes.
public class NetworkConnection
{
    // Unique identifier for this connection.
    public string ConnectionId { get; set; } = string.Empty;

    // Identifier of the starting network node.
    public string FromNodeId { get; set; } = string.Empty;

    // Identifier of the connected network node.
    public string ToNodeId { get; set; } = string.Empty;

    // Simulated energy cost of transmitting data across this link.
    // Lower values represent more power-efficient connections.
    public double EnergyCost { get; set; }

    // Indicates whether the wireless connection is currently active.
    public bool IsActive { get; set; } = true;

    // Simulated wireless signal strength, expressed as a percentage.
    public int SignalStrength { get; set; }

    // Records when the connection was last updated.
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
